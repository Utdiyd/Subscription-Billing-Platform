using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class PlanAuditRepository : GenericRepository<PlanAudit>, IPlanAuditRepository
{
    public PlanAuditRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<PlanAudit>> GetByPlanAsync(Guid planId)
    {
        return await _context.PlanAudits
            .Include(pa => pa.ChangedByAdmin)
            .Where(pa => pa.PlanId == planId)
            .OrderByDescending(pa => pa.ChangedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PlanAudit>> GetByDateAsync(DateTime date)
    {
        return await _context.PlanAudits
            .Where(pa => pa.ChangedAt.Date == date.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<PlanAudit>> GetByDateRangeAsync(
        DateTime fromDate, DateTime toDate)
    {
        return await _context.PlanAudits
            .Where(pa => pa.ChangedAt >= fromDate && pa.ChangedAt <= toDate)
            .OrderByDescending(pa => pa.ChangedAt)
            .ToListAsync();
    }
}