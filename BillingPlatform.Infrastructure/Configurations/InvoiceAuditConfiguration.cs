using BillingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class InvoiceAuditConfiguration : IEntityTypeConfiguration<InvoiceAudit>
{
    public void Configure(EntityTypeBuilder<InvoiceAudit> builder)
    {
        builder.HasKey(ia => ia.InvoiceAuditId);

        builder.Property(ia => ia.Action)
            .HasConversion<string>();

        builder.Property(ia => ia.InvoiceNumber)
            .HasMaxLength(50);

        builder.Property(ia => ia.ChangedColumn)
            .HasMaxLength(100);

        builder.Property(ia => ia.OldStatus)
            .HasMaxLength(50);

        builder.Property(ia => ia.NewStatus)
            .HasMaxLength(50);

        builder.Property(ia => ia.AuditAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Linked to Invoice
        builder.HasOne(ia => ia.Invoice)
            .WithMany(i => i.InvoiceAudits)
            .HasForeignKey(ia => ia.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Linked to Admin who triggered the change
        builder.HasOne(ia => ia.ChangedByAdmin)
            .WithMany(a => a.InvoiceAudits)
            .HasForeignKey(ia => ia.ChangedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        // Linked to Tenant
        builder.HasOne(ia => ia.Tenant)
            .WithMany(t => t.InvoiceAudits)
            .HasForeignKey(ia => ia.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Linked to Customer
        builder.HasOne(ia => ia.Customer)
            .WithMany(c => c.InvoiceAudits)
            .HasForeignKey(ia => ia.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}