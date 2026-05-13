using BillingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class PlanAuditConfiguration : IEntityTypeConfiguration<PlanAudit>
{
    public void Configure(EntityTypeBuilder<PlanAudit> builder)
    {
        builder.HasKey(pa => pa.PlanAuditId);

        builder.Property(pa => pa.ChangedColumn)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pa => pa.OldValue)
            .HasMaxLength(500);

        builder.Property(pa => pa.NewValue)
            .HasMaxLength(500);

        // Enum stored as string
        builder.Property(pa => pa.Action)
            .HasConversion<string>();

        builder.Property(pa => pa.ChangedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // PlanAudit logs changes to a Plan
        builder.HasOne(pa => pa.Plan)
            .WithMany(p => p.PlanAudits)
            .HasForeignKey(pa => pa.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Changed by which Admin
        builder.HasOne(pa => pa.ChangedByAdmin)
            .WithMany(a => a.PlanAudits)
            .HasForeignKey(pa => pa.ChangedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}