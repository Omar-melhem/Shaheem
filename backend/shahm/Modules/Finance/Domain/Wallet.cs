namespace Shahm.Modules.Finance.Domain;

/// <summary>A Captain wallet (<c>finance.wallets</c>). Integer fils; may be negative for legacy state.</summary>
public sealed class Wallet
{
    public Guid Id { get; set; }
    public Guid CaptainUserId { get; set; }
    public long BalanceFils { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
