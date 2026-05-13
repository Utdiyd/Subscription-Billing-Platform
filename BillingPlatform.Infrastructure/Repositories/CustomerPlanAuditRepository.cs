using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class CustomerPlanAuditRepository
    : GenericRepository<CustomerPlanAudit>, ICustomerPlanAuditRepository
{
    public CustomerPlanAuditRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CustomerPlanAudit>> GetByCustomerAsync(Guid customerId)
    {
        return await _context.CustomerPlanAudits
            .Include(c => c.ChangedByAdmin)  // Join
            .Include(c => c.Subscription)
            .Where(c => c.CustomerId == customerId)
            .OrderByDescending(c => c.ChangedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<CustomerPlanAudit>> GetBySubscriptionAsync(
        Guid subscriptionId)
    {
        return await _context.CustomerPlanAudits
            .Where(c => c.SubscriptionId == subscriptionId)
            .OrderByDescending(c => c.ChangedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<CustomerPlanAudit>> GetByDateAsync(DateTime date)
    {
        return await _context.CustomerPlanAudits
            .Where(c => c.ChangedAt.Date == date.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<CustomerPlanAudit>> GetByDateRangeAsync(
        DateTime fromDate, DateTime toDate)
    {
        return await _context.CustomerPlanAudits
            .Where(c => c.ChangedAt >= fromDate && c.ChangedAt <= toDate)
            .OrderByDescending(c => c.ChangedAt)
            .ToListAsync();
    }
}