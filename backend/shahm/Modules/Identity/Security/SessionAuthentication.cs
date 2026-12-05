using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shahm.Modules.Identity.Domain;
using Shahm.Platform.Persistence;
using Shahm.Platform.Problems;

namespace Shahm.Modules.Identity.Security;

/// <summary>The authenticated caller, resolved from verified token claims and the live session row.</summary>
public sealed record CurrentSession(Guid UserId, Guid SessionId, string Role, string ClientType, DateTimeOffset ExpiresAt);

/// <summary>
/// JWT Bearer wiring. Signature, issuer, audience, algorithm and expiry are validated first; then
/// every protected request re-reads the session, account activity and role from PostgreSQL, so
/// logout, reset and suspension take effect as soon as they commit. If the store cannot be read the
/// request fails closed with <c>503 service_unavailable</c>.
/// </summary>
public static class SessionAuthentication
{
    private const string UnavailableKey = "shahm.auth.store_unavailable";
    private const string SessionKey = "shahm.auth.session";

    public static CurrentSession Current(this HttpContext http) =>
        http.Items[SessionKey] as CurrentSession ?? throw new InvalidOperationException("No authenticated SHAHM session.");

    public static void Configure(JwtBearerOptions options, AuthOptions auth, TimeProvider clock)
    {
        options.TimeProvider = clock;
        options.MapInboundClaims = false;
        options.RequireHttpsMetadata = false; // No metadata endpoint is used; TLS is enforced at the edge.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = auth.Jwt.Issuer,
            ValidAudience = auth.Jwt.Audience,
            IssuerSigningKey = AccessTokenIssuer.SigningKey(auth),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ClockSkew = TimeSpan.FromSeconds(auth.Jwt.ClockSkewSeconds),
            NameClaimType = ShahmClaims.Subject,
            RoleClaimType = ShahmClaims.Role,
            // Lifetime is checked against the injected clock (system clock in production).
            LifetimeValidator = (notBefore, expires, _, parameters) =>
            {
                var now = clock.GetUtcNow().UtcDateTime;
                var skew = parameters.ClockSkew;
                return expires is { } exp && exp.ToUniversalTime() > now - skew
                       && (notBefore is null || notBefore.Value.ToUniversalTime() <= now + skew);
            },
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = ValidateSessionAsync,
            OnChallenge = WriteChallengeAsync,
            OnForbidden = ctx => ApiProblems.WriteAsync(ctx.HttpContext, ApiProblems.Forbidden),
        };
    }

    private static async Task ValidateSessionAsync(TokenValidatedContext ctx)
    {
        var principal = ctx.Principal!;
        if (!Guid.TryParse(principal.FindFirstValue(ShahmClaims.Subject), out var userId) ||
            !Guid.TryParse(principal.FindFirstValue(ShahmClaims.SessionId), out var sessionId) ||
            principal.FindFirstValue(ShahmClaims.Role) is not { } role || !ShahmRoles.All.Contains(role))
        {
            ctx.Fail("invalid_claims");
            return;
        }

        var db = ctx.HttpContext.RequestServices.GetRequiredService<ShahmDbContext>();
        var now = ctx.HttpContext.RequestServices.GetRequiredService<TimeProvider>().GetUtcNow();
        try
        {
            var session = await db.Set<UserSession>().AsNoTracking()
                .Where(s => s.Id == sessionId && s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > now)
                .Where(s => db.Users.Any(u => u.Id == s.UserId && u.IsActive))
                .Where(s => db.UserRoles.Any(ur => ur.UserId == s.UserId && db.Roles.Any(r => r.Id == ur.RoleId && r.Name == role)))
                .Select(s => new { s.ClientType, s.ExpiresAt })
                .SingleOrDefaultAsync(ctx.HttpContext.RequestAborted);

            if (session is null || session.ClientType != ClientTypes.ForRole(role))
            {
                ctx.Fail("invalid_session");
                return;
            }
            ctx.HttpContext.Items[SessionKey] = new CurrentSession(userId, sessionId, role, session.ClientType, session.ExpiresAt);
        }
        catch (Exception ex) when (ShahmExceptionHandler.IsUnavailable(ex))
        {
            ctx.HttpContext.Items[UnavailableKey] = true;
            ctx.Fail("store_unavailable");
        }
    }

    private static Task WriteChallengeAsync(JwtBearerChallengeContext ctx)
    {
        ctx.HandleResponse();
        var http = ctx.HttpContext;
        if (http.Items.ContainsKey(UnavailableKey))
            return ApiProblems.WriteAsync(http, ApiProblems.ServiceUnavailable);

        var presented = http.Request.Headers.Authorization.Count > 0;
        // RFC 6750 challenge; no private reason is advertised.
        http.Response.Headers.WWWAuthenticate = presented ? "Bearer error=\"invalid_token\"" : "Bearer";
        return ApiProblems.WriteAsync(http, presented ? ApiProblems.InvalidSession : ApiProblems.AuthenticationRequired);
    }

    /// <summary>Options binder that reads <see cref="AuthOptions"/> after validation.</summary>
    public sealed class ConfigureJwt(IOptions<AuthOptions> auth, TimeProvider clock) : IConfigureNamedOptions<JwtBearerOptions>
    {
        public void Configure(string? name, JwtBearerOptions options) => SessionAuthentication.Configure(options, auth.Value, clock);
        public void Configure(JwtBearerOptions options) => Configure(JwtBearerDefaults.AuthenticationScheme, options);
    }
}
