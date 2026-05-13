using BillingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Customer_Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Contact)
            .HasMaxLength(20);
            
        builder.Property(a => a.PasswordHash)
        .IsRequired();

        // Company is optional — auto-populated from Tenant.Name in service layer
        builder.Property(c => c.Company)
            .HasMaxLength(150);

        builder.Property(c => c.JoinedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Customer belongs to one Tenant
        builder.HasOne(c => c.Tenant)
            .WithMany(t => t.Customers)
            .HasForeignKey(c => c.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}