using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(s => s.Subscription_Id);

        // Enum stored as string - nullable, null is sentinel for DB default
        builder.Property(s => s.Status)
            .HasConversion<string>();

        builder.Property(s => s.IsAutoRenew)
            .HasDefaultValue(false);

        builder.Property(s => s.IsActive)
            .HasDefaultValue(true);

        builder.Property(s => s.AutoRenewCycleCount)
            .HasDefaultValue(0);

        // Snapshot fields — store plan name and price at time of subscription
        builder.Property(s => s.PlanName)
            .HasMaxLength(100);

        builder.Property(s => s.PlanPrice)
            .HasColumnType("decimal(18,2)");

        builder.Property(s => s.Currency)
            .HasMaxLength(10)
            .HasDefaultValue("INR");

        builder.Property(s => s.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Subscription belongs to Plan
        // Restrict delete — cannot delete a plan that has active subscriptions
        builder.HasOne(s => s.Plan)
            .WithMany(p => p.Subscriptions)
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Subscription belongs to Customer
        builder.HasOne(s => s.Customer)
            .WithMany(c => c.Subscriptions)
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Subscription belongs to Tenant
        builder.HasOne(s => s.Tenant)
            .WithMany(t => t.Subscriptions)
            .HasForeignKey(s => s.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
        
    }
}