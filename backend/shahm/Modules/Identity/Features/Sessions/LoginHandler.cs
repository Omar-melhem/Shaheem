using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Identity.Infrastructure;
using Shahm.Modules.Identity.Security;
using Shahm.Platform.Audit;
using Shahm.Platform.Persistence;
using Shahm.Platform.Problems;

namespace Shahm.Modules.Identity.Features.Sessions;

/// <summary>
/// <c>POST /api/v1/auth/login</c>. Unknown user, wrong password, locked, inactive and wrong-portal
/// attempts all return the same <c>401 invalid_credentials</c>; the reason is audited internally.
/// Unknown and locked accounts run a dummy hash verification so their cost matches a real check.
/// </summary>
public sealed class LoginHandler(
    UserManager<ShahmUser> users,
    ShahmDbContext db,
    SessionStore sessions,
    AccessTokenIssuer tokens,
    AuditWriter audit,
    LoginThrottle throttle,
    DummyPasswordHash dummy,
    BrowserRequestGuard browser,
    ProfileReader profiles,
    IOptions<AuthOptions> options)
{
    public async Task<IResult> HandleAsync(LoginRequest? body, HttpContext http)
    {
        var ct = http.RequestAborted;
        if (body is null) return ApiProblems.Result(ApiProblems.InvalidRequest, http);

        var canonical = UsernameRules.Canonicalize(body.Username);
        var errors = new Dictionary<string, string[]>();
        if (UsernameRules.Validate(canonical) is { } usernameError) errors["username"] = [usernameError];
        if (string.IsNullOrEmpty(body.Password)) errors["password"] = ["password_required"];
        else if (body.Password.EnumerateRunes().Count() > options.Value.Password.MaxCodePoints) errors["password"] = ["password_too_long"];
        if (body.ClientType is null || !ClientTypes.All.Contains(body.ClientType)) errors["clientType"] = ["client_type_invalid"];
        if (errors.Count > 0) return ApiProblems.Result(ApiProblems.ValidationFailed, http, errors);

        var clientType = body.ClientType!;
        var password = body.Password!;

        // Transport pairing: browser portals only from an allow-listed Origin; the native client never sends one.
        if (ClientTypes.IsBrowser(clientType))
        {
            if (!browser.IsAllowedOrigin(http)) return ApiProblems.Result(ApiProblems.CsrfFailed, http);
        }
        else if (browser.HasOrigin(http))
        {
            return ApiProblems.Result(ApiProblems.InvalidRequest, http);
        }

        if (!throttle.TryAcquire(UsernameRules.Normalize(canonical), out var retryAfter))
        {
            if (retryAfter is { } wait) http.Response.Headers.RetryAfter = ((int)Math.Ceiling(wait.TotalSeconds)).ToString();
            return ApiProblems.Result(ApiProblems.RateLimited, http);
        }

        var user = await users.FindByNameAsync(canonical);
        if (user is null)
        {
            dummy.Verify(password);
            return await DenyAsync(http, null, "unknown_account");
        }
        if (await users.IsLockedOutAsync(user))
        {
            dummy.Verify(password);
            return await DenyAsync(http, user.Id, "locked_out");
        }
        if (!await users.CheckPasswordAsync(user, password))
        {
            await users.AccessFailedAsync(user);
            return await DenyAsync(http, user.Id, "wrong_password");
        }
        if (!user.IsActive) return await DenyAsync(http, user.Id, "inactive_account");

        var roles = await users.GetRolesAsync(user);
        if (roles.Count != 1) return await DenyAsync(http, user.Id, "role_misconfigured");
        var role = roles[0];
        if (ClientTypes.ForRole(role) != clientType) return await DenyAsync(http, user.Id, "wrong_portal");
        if (user.AccessFailedCount > 0) await users.ResetAccessFailedCountAsync(user);

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        // Re-check under the account lock: a reset or suspension that committed meanwhile wins.
        var locked = await sessions.LockUserAsync(user.Id, ct);
        if (locked is null || !locked.IsActive || locked.SecurityStamp != user.SecurityStamp)
        {
            await tx.RollbackAsync(ct);
            return await DenyAsync(http, user.Id, "changed_during_sign_in");
        }

        if (clientType == ClientTypes.CaptainMobile)
        {
            var replaced = await sessions.RevokeCaptainDeviceSessionsAsync(user.Id, ct);
            if (replaced > 0) audit.Add(AuditTypes.SessionReplaced, AuditTypes.Success, actor: user.Id, subject: user.Id, reason: RevocationReasons.ReplacedBySignIn);
        }
        var (session, refreshValue) = sessions.CreateSession(user.Id, clientType, TimeSpan.FromDays(options.Value.Session.LifetimeDays));
        audit.Add(AuditTypes.LoginSucceeded, AuditTypes.Success, actor: user.Id, subject: user.Id, session: session.Id, reason: clientType);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        var (access, accessExpires) = tokens.Issue(user.Id, session.Id, role);
        var me = new MeDto(user.Id, user.UserName!, role, await profiles.FullNameAsync(user.Id, ct), clientType, session.ExpiresAt);
        http.Response.Headers.CacheControl = "no-store";
        if (ClientTypes.IsBrowser(clientType))
        {
            browser.SetRefreshCookie(http, refreshValue, session.ExpiresAt);
            return TypedResults.Ok(new TokenResponse("Bearer", access, accessExpires, session.ExpiresAt, null, me));
        }
        return TypedResults.Ok(new TokenResponse("Bearer", access, accessExpires, session.ExpiresAt, refreshValue, me));
    }

    private async Task<IResult> DenyAsync(HttpContext http, Guid? subject, string reason)
    {
        db.ChangeTracker.Clear();
        await audit.WriteNowAsync(AuditTypes.LoginFailed, AuditTypes.Denied, subject: subject, reason: reason, ct: http.RequestAborted);
        http.Response.Headers.CacheControl = "no-store";
        return ApiProblems.Result(ApiProblems.InvalidCredentials, http);
    }
}
