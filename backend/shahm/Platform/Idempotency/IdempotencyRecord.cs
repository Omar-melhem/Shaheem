namespace Shahm.Platform.Idempotency;

/// <summary>
/// Replay record for a business command (<c>system.idempotency_records</c>, D-A56). The fingerprint
/// is a keyed HMAC, so secret-bearing payloads (passwords) are never stored or derivable.
/// </summary>
public sealed class IdempotencyRecord
{
    public Guid Id { get; set; }
    public Guid ActorUserId { get; set; }
    public string OperationKey { get; set; } = "";
    public string CommandType { get; set; } = "";
    public string RequestFingerprint { get; set; } = "";
    public string ProcessingState { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public short? ResponseCode { get; set; }

    /// <summary>Safe business result only: never passwords, tokens or digests.</summary>
    public string? ResponsePayload { get; set; }
}
