using Shahm.Modules.Finance.Contracts;
using Shahm.Modules.Finance.Domain;
using Shahm.Platform.Persistence;

namespace Shahm.Modules.Finance.Infrastructure;

/// <inheritdoc />
internal sealed class CaptainWalletProvisioner(ShahmDbContext db) : ICaptainWalletProvisioner
{
    public Task ProvisionAsync(Guid captainUserId, DateTimeOffset now, CancellationToken ct)
    {
        db.Set<Wallet>().Add(new Wallet { Id = Guid.NewGuid(), CaptainUserId = captainUserId, BalanceFils = 0, CreatedAt = now, UpdatedAt = now });
        return Task.CompletedTask;
    }
}
