namespace Shahm.Modules.Finance.Contracts;

/// <summary>
/// Finance-owned step of Captain provisioning: creates the wallet with balance 0 (D-A87) inside the
/// caller's write context and transaction. It never saves or commits on its own.
/// </summary>
public interface ICaptainWalletProvisioner
{
    Task ProvisionAsync(Guid captainUserId, DateTimeOffset now, CancellationToken ct);
}
