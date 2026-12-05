using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shahm.Modules.Accounts.Domain;
using Shahm.Modules.Finance.Domain;

namespace Shahm.Modules.Finance.Infrastructure;

internal sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> b)
    {
        b.ToTable("wallets", "finance");
        b.HasIndex(w => w.CaptainUserId).IsUnique().HasDatabaseName("uq_wallets_captain");
        b.HasOne<Captain>().WithOne().HasForeignKey<Wallet>(w => w.CaptainUserId)
            .HasConstraintName("fk_wallets_captain").OnDelete(DeleteBehavior.Restrict);
    }
}
