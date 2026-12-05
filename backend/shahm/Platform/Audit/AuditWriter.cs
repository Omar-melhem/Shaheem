using System.Text.Json;
using Shahm.Platform.Persistence;

namespace Shahm.Platform.Audit;

/// <summary>Stable audit event types and outcomes used by the authentication slice.</summary>
public static class AuditTypes
{
    public const string LoginSucceeded = "auth.login_succeeded";
    public const string LoginFailed = "auth.login_failed";
    public const string RefreshSucceeded = "auth.refresh_succeeded";
    public const string RefreshRejected = "auth.refresh_rejected";
    public const string RefreshReuseDetected = "auth.refresh_reuse_detected";
    public const string Logout = "auth.logout";
    public const string SessionReplaced = "auth.session_replaced";
    public const string AccountCreated = "account.created";
    public const string PasswordReset = "account.password_reset";
    public const string StatusChanged = "account.status_changed";
    public const string StatusChangeRefused = "account.status_change_refused";
    public const string AdminBootstrapped = "account.admin_bootstrapped";

    public const string Success = "success";
    public const string Denied = "denied";
}

/// <summary>
/// Adds audit rows to the current write context, so they commit or roll back with the command.
/// Callers pass only identifiers and allowed, non-secret values.
/// </summary>
public sealed class AuditWriter(ShahmDbContext db, TimeProvider clock)
{
    public void Add(string eventType, string outcome, Guid? actor = null, Guid? subject = null, Guid? session = null,
        string? reason = null, object? changes = null, string? resourceType = null, string? resourceId = null)
    {
        db.Set<AuditEvent>().Add(new AuditEvent
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            Outcome = outcome,
            ActorUserId = actor,
            SubjectUserId = subject,
            SessionId = session,
            Reason = reason is { Length: > 200 } ? reason[..200] : reason,
            Changes = changes is null ? null : JsonSerializer.Serialize(changes),
            ResourceType = resourceType,
            ResourceId = resourceId,
            OccurredAt = clock.GetUtcNow(),
        });
    }

    /// <summary>Adds and saves immediately, for denials that have no command transaction.</summary>
    public async Task WriteNowAsync(string eventType, string outcome, Guid? actor = null, Guid? subject = null,
        Guid? session = null, string? reason = null, CancellationToken ct = default)
    {
        Add(eventType, outcome, actor, subject, session, reason);
        await db.SaveChangesAsync(ct);
    }
}
