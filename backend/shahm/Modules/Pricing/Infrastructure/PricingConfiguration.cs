using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shahm.Modules.Accounts.Domain;
using Shahm.Modules.Catalogue.Domain;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Pricing.Domain;

namespace Shahm.Modules.Pricing.Infrastructure;

/// <summary>Maps <c>pricing.merchant_area_prices</c>.</summary>
internal sealed class MerchantAreaPriceConfiguration : IEntityTypeConfiguration<MerchantAreaPrice>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<MerchantAreaPrice> b)
    {
        b.ToTable("merchant_area_prices", "pricing", t =>
        {
            t.HasCheckConstraint("ck_merchant_area_prices_fee_positive", "delivery_fee_fils > 0");
            t.HasCheckConstraint("ck_merchant_area_prices_fee_step", "delivery_fee_fils % 500 = 0");
        });
        b.HasKey(p => new { p.MerchantId, p.AreaId });
        b.HasIndex(p => p.AreaId).HasDatabaseName("ix_merchant_area_prices_area_id");
        b.HasOne<Merchant>().WithMany().HasForeignKey(p => p.MerchantId)
            .HasConstraintName("fk_merchant_area_prices_merchant").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Area>().WithMany().HasForeignKey(p => p.AreaId)
            .HasConstraintName("fk_merchant_area_prices_area").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ShahmUser>().WithMany().HasForeignKey(p => p.UpdatedByUserId)
            .HasConstraintName("fk_merchant_area_prices_updated_by").OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>Maps <c>pricing.merchant_area_coverage</c>. No FK to prices: coverage and price are independent.</summary>
internal sealed class MerchantAreaCoverageConfiguration : IEntityTypeConfiguration<MerchantAreaCoverage>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<MerchantAreaCoverage> b)
    {
        b.ToTable("merchant_area_coverage", "pricing");
        b.HasKey(c => new { c.MerchantId, c.AreaId });
        b.HasIndex(c => c.AreaId).HasDatabaseName("ix_merchant_area_coverage_area_id");
        b.HasOne<Merchant>().WithMany().HasForeignKey(c => c.MerchantId)
            .HasConstraintName("fk_merchant_area_coverage_merchant").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Area>().WithMany().HasForeignKey(c => c.AreaId)
            .HasConstraintName("fk_merchant_area_coverage_area").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ShahmUser>().WithMany().HasForeignKey(c => c.EnabledByUserId)
            .HasConstraintName("fk_merchant_area_coverage_enabled_by").OnDelete(DeleteBehavior.Restrict);
    }
}
