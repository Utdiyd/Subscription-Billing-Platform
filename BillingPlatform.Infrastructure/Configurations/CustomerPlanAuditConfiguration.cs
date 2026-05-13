using BillingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class CustomerPlanAuditConfiguration : IEntityTypeConfiguration<CustomerPlanAudit>
{
    public void Configure(EntityTypeBuilder<CustomerPlanAudit> builder)
    {
        builder.HasKey(cpa => cpa.CustomerPlanId);

        builder.Property(cpa => cpa.ChangedColumn)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(cpa => cpa.OldValue)
            .HasMaxLength(500);

        builder.Property(cpa => cpa.NewValue)
            .HasMaxLength(500);

        builder.Property(cpa => cpa.Action)
            .HasConversion<string>();

        builder.Property(cpa => cpa.ChangedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Linked to Customer
        builder.HasOne(cpa => cpa.Customer)
            .WithMany(c => c.CustomerPlanAudits)
            .HasForeignKey(cpa => cpa.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Linked to Admin who made the change
        builder.HasOne(cpa => cpa.ChangedByAdmin)
            .WithMany(a => a.CustomerPlanAudits)
            .HasForeignKey(cpa => cpa.ChangedByAdminId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Linked to Subscription that was changed
        builder.HasOne(cpa => cpa.Subscription)
            .WithMany(s => s.CustomerPlanAudits)
            .HasForeignKey(cpa => cpa.SubscriptionId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Linked to Tenant
        builder.HasOne(cpa => cpa.Tenant)
            .WithMany(t => t.CustomerPlanAudits)
            .HasForeignKey(cpa => cpa.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}