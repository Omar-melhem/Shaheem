namespace Shahm.Modules.Tracking.Domain;

/// <summary>Captain availability (<c>tracking.captain_availability</c>); separate from account activity (D-A87).</summary>
public sealed class CaptainAvailability
{
    public Guid CaptainUserId { get; set; }
    public bool IsAvailable { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
    public Guid? ChangedByUserId { get; set; }
}
