using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class SubscriptionRepository : GenericRepository<Subscription>, ISubscriptionRepository
{
    public SubscriptionRepository(AppDbContext context) : base(context)
    {
    }

    // Get all subscriptions for a customer
    // Include Plan so snapshot fields can be verified
    public async Task<IEnumerable<Subscription>> GetByCustomerAsync(Guid customerId)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Include(s => s.Customer)
            .Where(s => s.CustomerId == customerId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    // Get all subscriptions under a tenant — used for billing reports
    public async Task<IEnumerable<Subscription>> GetByTenantAsync(Guid tenantId)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Include(s => s.Customer)
            .Where(s => s.TenantId == tenantId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    // Get only Active subscriptions — used by invoice generation job
    // to know which subscriptions need billing
    public async Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync(Guid tenantId)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Include(s => s.Customer)
            .Where(s => s.TenantId == tenantId &&
                        s.Status == SubscriptionStatus.Active &&
                        s.IsActive == true)
            .ToListAsync();
    }

    public async Task<IEnumerable<Subscription>> GetSubscriptionsDueForAutoRenewAsync(DateTime asOfUtc)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Include(s => s.Customer)
            .Where(s => s.Status == SubscriptionStatus.Active &&
                        s.IsActive == true &&
                        s.PlanEndDate <= asOfUtc)
            .ToListAsync();
    }

        public async Task<IEnumerable<Subscription>> GetByPlanAsync(Guid planId)
    {
        return await _context.Subscriptions
            .Include(s => s.Plan)
            .Include(s => s.Customer)
            .Where(s => s.PlanId == planId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }
}