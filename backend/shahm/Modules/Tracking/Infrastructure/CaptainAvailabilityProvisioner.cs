using Shahm.Modules.Tracking.Contracts;
using Shahm.Modules.Tracking.Domain;
using Shahm.Platform.Persistence;

namespace Shahm.Modules.Tracking.Infrastructure;

/// <inheritdoc />
internal sealed class CaptainAvailabilityProvisioner(ShahmDbContext db) : ICaptainAvailabilityProvisioner
{
    public Task ProvisionAsync(Guid captainUserId, Guid actorUserId, DateTimeOffset now, CancellationToken ct)
    {
        db.Set<CaptainAvailability>().Add(new CaptainAvailability { CaptainUserId = captainUserId, IsAvailable = false, ChangedAt = now, ChangedByUserId = actorUserId });
        return Task.CompletedTask;
    }
}
