using BillingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasKey(a => a.Admin_Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(a => a.Contact)
            .HasMaxLength(20);

        builder.Property(a => a.PasswordHash)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Unique email per admin
        builder.HasIndex(a => a.Email).IsUnique();

        // Admin belongs to one Tenant
        // If Tenant is deleted — restrict (don't cascade delete all admins)
        builder.HasOne(a => a.Tenant)
            .WithMany(t => t.Admins)
            .HasForeignKey(a => a.TenantId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}