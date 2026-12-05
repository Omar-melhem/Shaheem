using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Shahm.Modules.Identity.Security;

/// <summary>Claim names carried in SHAHM access tokens. Kept minimal on purpose.</summary>
public static class ShahmClaims
{
    public const string Subject = JwtRegisteredClaimNames.Sub;
    public const string SessionId = JwtRegisteredClaimNames.Sid;
    public const string Role = "role";
    public const string TokenId = JwtRegisteredClaimNames.Jti;
}

/// <summary>
/// Issues signed HS256 access JWTs: <c>sub</c>, <c>sid</c>, <c>role</c>, <c>jti</c>, <c>iss</c>,
/// <c>aud</c>, <c>iat</c>, <c>nbf</c>, <c>exp</c>. Possession alone is not enough: every protected call
/// re-checks the session and account in PostgreSQL.
/// </summary>
public sealed class AccessTokenIssuer(IOptions<AuthOptions> options, TimeProvider clock)
{
    private readonly JsonWebTokenHandler _handler = new();

    public (string Token, DateTimeOffset ExpiresAt) Issue(Guid userId, Guid sessionId, string role)
    {
        var jwt = options.Value.Jwt;
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(jwt.AccessTokenMinutes);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(ShahmClaims.Subject, userId.ToString("D")),
                new Claim(ShahmClaims.SessionId, sessionId.ToString("D")),
                new Claim(ShahmClaims.Role, role),
                new Claim(ShahmClaims.TokenId, Guid.NewGuid().ToString("N")),
            ]),
            SigningCredentials = new SigningCredentials(SigningKey(options.Value), SecurityAlgorithms.HmacSha256),
        };
        return (_handler.CreateToken(descriptor), expires);
    }

    public static SymmetricSecurityKey SigningKey(AuthOptions o) => new(Convert.FromBase64String(o.Jwt.SigningKey));
}
