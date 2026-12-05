namespace Shahm.Modules.Tracking.Contracts;

/// <summary>
/// Tracking-owned step of Captain provisioning: a new Captain starts unavailable (D-A87). Runs in the
/// caller's write context and transaction; never saves on its own.
/// </summary>
public interface ICaptainAvailabilityProvisioner
{
    Task ProvisionAsync(Guid captainUserId, Guid actorUserId, DateTimeOffset now, CancellationToken ct);
}
