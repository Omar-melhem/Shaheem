namespace Shahm.Modules.Orders.Contracts;

/// <summary>
/// Orders-owned fact used by the account-status guard: a Captain with an active delivery cannot be
/// suspended (D-A101, D-P54 keeps the refusal). Never reassigns or cancels anything.
/// </summary>
public interface ICaptainActiveDeliveryReader
{
    Task<bool> HasActiveDeliveryAsync(Guid captainUserId, CancellationToken ct);
}
