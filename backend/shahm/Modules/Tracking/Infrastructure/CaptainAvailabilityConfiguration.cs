using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shahm.Modules.Accounts.Domain;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Tracking.Domain;

namespace Shahm.Modules.Tracking.Infrastructure;

internal sealed class CaptainAvailabilityConfiguration : IEntityTypeConfiguration<CaptainAvailability>
{
    public void Configure(EntityTypeBuilder<CaptainAvailability> b)
    {
        b.ToTable("captain_availability", "tracking");
        b.HasKey(a => a.CaptainUserId);
        b.Property(a => a.IsAvailable).HasDefaultValue(false);
        b.HasOne<Captain>().WithOne().HasForeignKey<CaptainAvailability>(a => a.CaptainUserId)
            .HasConstraintName("fk_captain_availability_captain").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ShahmUser>().WithMany().HasForeignKey(a => a.ChangedByUserId)
            .HasConstraintName("fk_captain_availability_changed_by").OnDelete(DeleteBehavior.Restrict);
    }
}
