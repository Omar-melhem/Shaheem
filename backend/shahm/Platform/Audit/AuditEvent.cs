namespace Shahm.Platform.Audit;

/// <summary>
/// Append-only audit evidence (<c>system.audit_events</c>). Never holds passwords, password hashes,
/// tokens, digests, cookies or submitted usernames of unknown accounts.
/// </summary>
public sealed class AuditEvent
{
    public Guid Id { get; set; }
    public Guid? ActorUserId { get; set; }
    public Guid? SubjectUserId { get; set; }
    public Guid? SessionId { get; set; }
    public string EventType { get; set; } = "";
    public string? ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public string Outcome { get; set; } = "";
    public DateTimeOffset OccurredAt { get; set; }
    public string? Reason { get; set; }

    /// <summary>JSON of allowed, non-secret before/after values.</summary>
    public string? Changes { get; set; }
}
