using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace BillingPlatform.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Only seed if tables are empty 
        if (await context.Tenants.AnyAsync()) return;

        // =============================================
        // SEED TENANTS
        // =============================================
        var tenant1 = new Tenant
        {
            Tenant_Id = Guid.NewGuid(),
            Name = "TechCorp Solutions",
            Email = "admin@techcorp.com",
            Description = "A leading SaaS company",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var tenant2 = new Tenant
        {
            Tenant_Id = Guid.NewGuid(),
            Name = "RetailPro Inc",
            Email = "admin@retailpro.com",
            Description = "Retail management platform",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Tenants.AddRangeAsync(tenant1, tenant2);
        await context.SaveChangesAsync();

        // =============================================
        // SEED ADMINS (one per tenant)
        // =============================================
        var admin1 = new Admin
        {
            Admin_Id = Guid.NewGuid(),
            Name = "Velan Kumar",
            Email = "velan@techcorp.com",
            Contact = "9876543210",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            TenantId = tenant1.Tenant_Id,
            CreatedAt = DateTime.UtcNow
        };

        var admin2 = new Admin
        {
            Admin_Id = Guid.NewGuid(),
            Name = "Priya Rajan",
            Email = "priya@retailpro.com",
            Contact = "9876543211",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            TenantId = tenant2.Tenant_Id,
            CreatedAt = DateTime.UtcNow
        };

        await context.Admins.AddRangeAsync(admin1, admin2);
        await context.SaveChangesAsync();

        // =============================================
        // SEED PLANS (3 plans for tenant1)
        // Plan_Duration = number of months
        // =============================================
        var plan1 = new Plan
        {
            Plan_Id = Guid.NewGuid(),
            Name = "Basic Monthly",
            Price = 999,
            Currency = "INR",
            Plan_Duration = 1,      // 1 month
            IsTrial = false,
            TrialDays = 0,
            Is_Active = Active_Status.Active,
            Description = "Basic plan billed every month",
            TenantId = tenant1.Tenant_Id,
            Admin_Id = admin1.Admin_Id,
            CreatedAt = DateTime.UtcNow
        };

        var plan2 = new Plan
        {
            Plan_Id = Guid.NewGuid(),
            Name = "Pro Quarterly",
            Price = 2499,
            Currency = "INR",
            Plan_Duration = 3,      // 3 months
            IsTrial = false,
            TrialDays = 0,
            Is_Active = Active_Status.Active,
            Description = "Pro plan billed every 3 months",
            TenantId = tenant1.Tenant_Id,
            Admin_Id = admin1.Admin_Id,
            CreatedAt = DateTime.UtcNow
        };

        var plan3 = new Plan
        {
            Plan_Id = Guid.NewGuid(),
            Name = "Enterprise Annual",
            Price = 8999,
            Currency = "INR",
            Plan_Duration = 12,     // 12 months
            IsTrial = false,
            TrialDays = 0,
            Is_Active = Active_Status.Active,
            Description = "Enterprise plan billed annually",
            TenantId = tenant1.Tenant_Id,
            Admin_Id = admin1.Admin_Id,
            CreatedAt = DateTime.UtcNow
        };

        var plan4 = new Plan
        {
            Plan_Id = Guid.NewGuid(),
            Name = "Trial Plan",
            Price = 0,
            Currency = "INR",
            Plan_Duration = 1,
            IsTrial = true,
            TrialDays = 14,         // 14 day free trial
            Is_Active = Active_Status.Active,
            Description = "14 day free trial",
            TenantId = tenant1.Tenant_Id,
            Admin_Id = admin1.Admin_Id,
            CreatedAt = DateTime.UtcNow
        };

        await context.Plans.AddRangeAsync(plan1, plan2, plan3, plan4);
        await context.SaveChangesAsync();

        // =============================================
        // SEED CUSTOMERS (3 customers for tenant1)
        // Company is auto-fetched from Tenant.Name
        // =============================================
        var customer1 = new Customer
        {
            Customer_Id = Guid.NewGuid(),
            Name = "Arjun Sharma",
            Email = "arjun@gmail.com",
            Contact = "9000000001",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123") , 
            Company = tenant1.Name,   // auto-fetched from Tenant
            TenantId = tenant1.Tenant_Id,
            JoinedAt = DateTime.UtcNow
        };

        var customer2 = new Customer
        {
            Customer_Id = Guid.NewGuid(),
            Name = "Meena Devi",
            Email = "meena@gmail.com",
            Contact = "9000000002",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
            Company = tenant1.Name,
            TenantId = tenant1.Tenant_Id,
            JoinedAt = DateTime.UtcNow
        };

        var customer3 = new Customer
        {
            Customer_Id = Guid.NewGuid(),
            Name = "Karthik Raja",
            Email = "karthik@gmail.com",
            Contact = "9000000003",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
            Company = tenant1.Name,
            TenantId = tenant1.Tenant_Id,
            JoinedAt = DateTime.UtcNow
        };

        await context.Customers.AddRangeAsync(customer1, customer2, customer3);
        await context.SaveChangesAsync();

        // =============================================
        // SEED SUBSCRIPTIONS
        // PlanName, PlanPrice, Currency snapshot from Plan
        // =============================================
        var subscription1 = new Subscription
        {
            Subscription_Id = Guid.NewGuid(),
            PlanStartDate = DateTime.UtcNow,
            PlanEndDate = DateTime.UtcNow.AddMonths(plan1.Plan_Duration),
            Status = SubscriptionStatus.Active,
            IsAutoRenew = true,
            NextBillingDate = DateTime.UtcNow.AddMonths(plan1.Plan_Duration),
            AutoRenewCycleCount = 0,
            IsActive = true,
            // Snapshot fields — fetched from Plan at subscription time
            PlanName = plan1.Name,
            PlanPrice = plan1.Price,
            Currency = plan1.Currency,
            TrailStartDate = DateTime.UtcNow,
            TrailEndDate = DateTime.UtcNow,
            PlanId = plan1.Plan_Id,
            CustomerId = customer1.Customer_Id,
            TenantId = tenant1.Tenant_Id,
            CreatedAt = DateTime.UtcNow
        };

        var subscription2 = new Subscription
        {
            Subscription_Id = Guid.NewGuid(),
            PlanStartDate = DateTime.UtcNow,
            PlanEndDate = DateTime.UtcNow.AddMonths(plan2.Plan_Duration),
            Status = SubscriptionStatus.Active,
            IsAutoRenew = false,
            NextBillingDate = DateTime.UtcNow.AddMonths(plan2.Plan_Duration),
            AutoRenewCycleCount = 0,
            IsActive = true,
            PlanName = plan2.Name,
            PlanPrice = plan2.Price,
            Currency = plan2.Currency,
            TrailStartDate = DateTime.UtcNow,
            TrailEndDate = DateTime.UtcNow,
            PlanId = plan2.Plan_Id,
            CustomerId = customer2.Customer_Id,
            TenantId = tenant1.Tenant_Id,
            CreatedAt = DateTime.UtcNow
        };

        await context.Subscriptions.AddRangeAsync(subscription1, subscription2);
        await context.SaveChangesAsync();

        // =============================================
        // SEED INVOICE for subscription1
        // =============================================
        var invoice1 = new Invoice
        {
            Invoice_Id = Guid.NewGuid(),
            InvoiceNumber = "INV-2025-0001",
            BillingStartDate = subscription1.PlanStartDate,
            BillingEndDate = subscription1.PlanEndDate,
            TotalAmount = subscription1.PlanPrice,
            Currency = subscription1.Currency,
            Status = InvoiceStatus.Generated,
            GeneratedDate = DateTime.UtcNow,
            Description = $"Invoice for {subscription1.PlanName}",
            SubscriptionId = subscription1.Subscription_Id,
            PlanId = subscription1.PlanId,
            CustomerId = subscription1.CustomerId,
            TenantId = subscription1.TenantId,
            CreatedAt = DateTime.UtcNow
        };

        await context.Invoices.AddAsync(invoice1);
        await context.SaveChangesAsync();

        // =============================================
        // SEED PAYMENT for invoice1
        // =============================================
        var payment1 = new Payment
        {
            PaymentId = Guid.NewGuid(),
            Amount = invoice1.TotalAmount,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = "UPI",
            InvoiceId = invoice1.Invoice_Id,
            CreatedAt = DateTime.UtcNow
        };

        await context.Payments.AddAsync(payment1);

        // Update invoice status to Paid
        invoice1.Status = InvoiceStatus.Paid;
        invoice1.PaidDate = DateTime.UtcNow;
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Seed data loaded successfully.");
    }

    // Simple hash helper — replace with proper BCrypt in production
    private static string BCryptHash(string password)
    {
        // For now return a placeholder hash
        // In Step 6 we will install BCrypt.Net package and use real hashing
        return $"HASH_{password}_PLACEHOLDER";
    }
}