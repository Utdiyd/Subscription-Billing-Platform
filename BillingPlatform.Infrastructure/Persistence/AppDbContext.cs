using BillingPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    // Constructor — receives options (connection string etc.) from Program.cs
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // One DbSet per entity = one table per entity in the database
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<PlanAudit> PlanAudits { get; set; }
    public DbSet<CustomerPlanAudit> CustomerPlanAudits { get; set; }
    public DbSet<InvoiceAudit> InvoiceAudits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);    

        base.OnModelCreating(modelBuilder);
    }
}