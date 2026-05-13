using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class PlanRepository : GenericRepository<Plan>, IPlanRepository
{
    public PlanRepository(AppDbContext context) : base(context)
    {
    }

    // Get all plans (active + retired) for a tenant
    public async Task<IEnumerable<Plan>> GetByTenantAsync(Guid tenantId)
    {
        return await _context.Plans
            .Where(p => p.TenantId == tenantId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    // Get only Active plans — used when customer is subscribing
    // A customer cannot subscribe to a Retired plan
    public async Task<IEnumerable<Plan>> GetActivePlansByTenantAsync(Guid tenantId)
    {
        return await _context.Plans
            .Where(p => p.TenantId == tenantId &&
                        p.Is_Active == Active_Status.Active)
            .OrderBy(p => p.Price)
            .ToListAsync();
    }
}