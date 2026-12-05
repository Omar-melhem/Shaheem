using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shahm.Modules.Identity.Domain;
using Shahm.Platform.Audit;
using Shahm.Platform.Idempotency;

namespace Shahm.Platform.Persistence;

internal sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> b)
    {
        b.ToTable("idempotency_records", "system", t =>
        {
            t.HasCheckConstraint("ck_idempotency_state", "processing_state IN ('processing', 'completed')");
            t.HasCheckConstraint("ck_idempotency_completion", "(processing_state = 'completed') = (completed_at IS NOT NULL AND response_code IS NOT NULL)");
        });
        b.Property(r => r.OperationKey).HasMaxLength(64);
        b.Property(r => r.CommandType).HasMaxLength(64);
        b.Property(r => r.RequestFingerprint).HasMaxLength(64);
        b.Property(r => r.ProcessingState).HasMaxLength(16);
        b.Property(r => r.ResponsePayload).HasColumnType("jsonb");
        // R3-FIX: the key is scoped to actor and command type.
        b.HasIndex(r => new { r.ActorUserId, r.CommandType, r.OperationKey }).IsUnique()
            .HasDatabaseName("uq_idempotency_actor_command_key");
        b.HasOne<ShahmUser>().WithMany().HasForeignKey(r => r.ActorUserId)
            .HasConstraintName("fk_idempotency_records_actor").OnDelete(DeleteBehavior.Restrict);
        // target_order_id (FK to orders.orders) is added with the Orders slice.
    }
}

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> b)
    {
        b.ToTable("audit_events", "system");
        b.Property(e => e.EventType).HasMaxLength(64);
        b.Property(e => e.ResourceType).HasMaxLength(64);
        b.Property(e => e.ResourceId).HasMaxLength(64);
        b.Property(e => e.Outcome).HasMaxLength(32);
        b.Property(e => e.Reason).HasMaxLength(200);
        b.Property(e => e.Changes).HasColumnType("jsonb");
        b.HasIndex(e => e.OccurredAt).HasDatabaseName("ix_audit_events_occurred_at");
        b.HasIndex(e => e.SubjectUserId).HasDatabaseName("ix_audit_events_subject");
        b.HasOne<ShahmUser>().WithMany().HasForeignKey(e => e.ActorUserId)
            .HasConstraintName("fk_audit_events_actor").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ShahmUser>().WithMany().HasForeignKey(e => e.SubjectUserId)
            .HasConstraintName("fk_audit_events_subject").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserSession>().WithMany().HasForeignKey(e => e.SessionId)
            .HasConstraintName("fk_audit_events_session").OnDelete(DeleteBehavior.Restrict);
    }
}
