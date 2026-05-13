using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(i => i.Invoice_Id);

        builder.Property(i => i.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.TotalAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(i => i.Currency)
            .HasMaxLength(10)
            .HasDefaultValue("INR");

        // Enum stored as string - nullable, null is sentinel for DB default
        builder.Property(i => i.Status)
            .HasConversion<string>();

        builder.Property(i => i.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Unique invoice number — no duplicates
        builder.HasIndex(i => i.InvoiceNumber).IsUnique();

        // Invoice belongs to Subscription
        builder.HasOne(i => i.Subscription)
            .WithMany(s => s.Invoices)
            .HasForeignKey(i => i.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice belongs to Plan — snapshot reference
        builder.HasOne(i => i.Plan)
            .WithMany(p => p.Invoices)
            .HasForeignKey(i => i.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice belongs to Customer
        builder.HasOne(i => i.Customer)
            .WithMany(c => c.Invoices)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice belongs to Tenant
        builder.HasOne(i => i.Tenant)
            .WithMany(t => t.Invoices)
            .HasForeignKey(i => i.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}