using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingPlatform.Infrastructure.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.HasKey(p => p.Plan_Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Decimal precision — 18 digits total, 2 after decimal point
        // This prevents rounding errors in price storage
        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasMaxLength(10)
            .HasDefaultValue("INR");

        // Plan_Duration stores number of months (1, 2, 3, 6, 12 etc.)
        builder.Property(p => p.Plan_Duration)
            .IsRequired();

        // Store enum as string in DB - nullable, null is sentinel for DB default
        builder.Property(p => p.Is_Active)
            .HasConversion<string>();

        builder.Property(p => p.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Plan belongs to Tenant
        builder.HasOne(p => p.Tenant)
            .WithMany(t => t.Plans)
            .HasForeignKey(p => p.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        // Plan created by Admin
        // HasForeignKey Admin_Id — no cascade delete
        builder.HasOne(p => p.CreatedByAdmin)
            .WithMany(a => a.CreatedPlans)
            .HasForeignKey(p => p.Admin_Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}