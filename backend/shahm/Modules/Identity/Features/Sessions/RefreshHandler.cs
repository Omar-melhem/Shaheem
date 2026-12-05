using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Identity.Infrastructure;
using Shahm.Modules.Identity.Security;
using Shahm.Platform.Audit;
using Shahm.Platform.Persistence;
using Shahm.Platform.Problems;

namespace Shahm.Modules.Identity.Features.Sessions;

/// <summary>
/// <c>POST /api/v1/auth/refresh</c>: atomic consume-and-replace rotation (RFC 9700 §4.14).
/// Browser sessions present the cookie (with Origin + CSRF header); the Captain app presents the
/// body value. Presenting an already consumed token is treated as theft: the whole session family
/// is revoked and committed before the generic denial. Clients must serialize refresh calls; a
/// retry after a lost (but committed) response is indistinguishable from reuse and requires a new
/// sign-in. There is no grace window.
/// </summary>
public sealed class RefreshHandler(
    ShahmDbContext db,
    SessionStore sessions,
    UserManager<ShahmUser> users,
    AccessTokenIssuer tokens,
    AuditWriter audit,
    BrowserRequestGuard browser,
    ProfileReader profiles,
    TimeProvider clock)
{
    public async Task<IResult> HandleAsync(HttpContext http)
    {
        var ct = http.RequestAborted;
        var body = await ReadBodyAsync(http);
        if (body.Malformed) return ApiProblems.Result(ApiProblems.InvalidRequest, http);

        var cookie = browser.ReadRefreshCookie(http);
        var hasCookie = browser.HasRefreshCookie(http);
        var hasBody = body.Value is not null;
        if (hasCookie && hasBody) return ApiProblems.Result(ApiProblems.InvalidRequest, http); // Ambiguous credential.

        var viaCookie = hasCookie;
        if (viaCookie && !browser.PassesCsrf(http)) return ApiProblems.Result(ApiProblems.CsrfFailed, http);
        if (!viaCookie && browser.HasOrigin(http) && hasBody) return ApiProblems.Result(ApiProblems.InvalidRequest, http);

        var presented = viaCookie ? cookie : body.Value;
        if (!RefreshTokenFactory.LooksValid(presented)) return await RejectAsync(http, viaCookie, null, null, "malformed_or_missing");

        var hash = RefreshTokenFactory.Hash(presented!);
        var found = await db.Set<RefreshToken>().AsNoTracking()
            .Where(t => t.TokenHash == hash)
            .Join(db.Set<UserSession>(), t => t.SessionId, s => s.Id, (t, s) => new { TokenId = t.Id, SessionId = s.Id, s.UserId })
            .SingleOrDefaultAsync(ct);
        if (found is null) return await RejectAsync(http, viaCookie, null, null, "unknown_token");

        var now = clock.GetUtcNow();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var account = await sessions.LockUserAsync(found.UserId, ct);
        var session = await sessions.LockSessionAsync(found.SessionId, ct);
        var token = await sessions.LockTokenAsync(found.TokenId, ct);
        if (account is null || session is null || token is null)
        {
            await tx.RollbackAsync(ct);
            return await RejectAsync(http, viaCookie, found.UserId, found.SessionId, "missing_rows");
        }

        if (token.UsedAt is not null)
        {
            // Reuse of a consumed token: revoke the family, persist, then deny generically.
            var revoked = await sessions.RevokeSessionAsync(session.Id, RevocationReasons.RefreshReuse, ct);
            audit.Add(AuditTypes.RefreshReuseDetected, AuditTypes.Denied, subject: session.UserId, session: session.Id,
                reason: revoked > 0 ? "family_revoked" : "family_already_revoked");
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return Deny(http, viaCookie);
        }

        var reason =
            ClientTypes.IsBrowser(session.ClientType) != viaCookie ? "wrong_channel" :
            token.RevokedAt is not null || session.RevokedAt is not null ? "revoked" :
            token.ExpiresAt <= now || session.ExpiresAt <= now ? "expired" :
            !account.IsActive ? "inactive_account" : null;
        if (reason is not null)
        {
            await tx.RollbackAsync(ct);
            return await RejectAsync(http, viaCookie, session.UserId, session.Id, reason);
        }

        var user = await users.FindByIdAsync(session.UserId.ToString());
        var roles = user is null ? [] : await users.GetRolesAsync(user);
        if (user is null || roles.Count != 1 || ClientTypes.ForRole(roles[0]) != session.ClientType)
        {
            await tx.RollbackAsync(ct);
            return await RejectAsync(http, viaCookie, session.UserId, session.Id, "role_mismatch");
        }

        var nextValue = sessions.Rotate(session, token);
        audit.Add(AuditTypes.RefreshSucceeded, AuditTypes.Success, actor: user.Id, subject: user.Id, session: session.Id);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        var (access, accessExpires) = tokens.Issue(user.Id, session.Id, roles[0]);
        var me = new MeDto(user.Id, user.UserName!, roles[0], await profiles.FullNameAsync(user.Id, ct), session.ClientType, session.ExpiresAt);
        http.Response.Headers.CacheControl = "no-store";
        if (viaCookie)
        {
            browser.SetRefreshCookie(http, nextValue, session.ExpiresAt);
            return TypedResults.Ok(new TokenResponse("Bearer", access, accessExpires, session.ExpiresAt, null, me));
        }
        return TypedResults.Ok(new TokenResponse("Bearer", access, accessExpires, session.ExpiresAt, nextValue, me));
    }

    private async Task<IResult> RejectAsync(HttpContext http, bool viaCookie, Guid? subject, Guid? sessionId, string reason)
    {
        db.ChangeTracker.Clear();
        await audit.WriteNowAsync(AuditTypes.RefreshRejected, AuditTypes.Denied, subject: subject, session: sessionId, reason: reason, ct: http.RequestAborted);
        return Deny(http, viaCookie);
    }

    private IResult Deny(HttpContext http, bool viaCookie)
    {
        if (viaCookie) browser.ClearRefreshCookie(http);
        http.Response.Headers.CacheControl = "no-store";
        return ApiProblems.Result(ApiProblems.InvalidRefreshToken, http);
    }

    /// <summary>The body is optional (browsers send none). Malformed JSON is a 400, not a 401.</summary>
    private static async Task<(bool Malformed, string? Value)> ReadBodyAsync(HttpContext http)
    {
        if (http.Request.ContentLength is 0 || (http.Request.ContentLength is null && !http.Request.Headers.ContainsKey("Transfer-Encoding")))
            return (false, null);
        if (!http.Request.HasJsonContentType())
            throw new BadHttpRequestException("Unsupported media type.", StatusCodes.Status415UnsupportedMediaType);
        try
        {
            var request = await http.Request.ReadFromJsonAsync<RefreshRequest>(http.RequestAborted);
            return (false, request?.RefreshToken);
        }
        catch (System.Text.Json.JsonException)
        {
            return (true, null);
        }
    }
}
