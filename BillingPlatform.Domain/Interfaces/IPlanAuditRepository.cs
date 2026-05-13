using BillingPlatform.Domain.Entities;
 
namespace BillingPlatform.Domain.Interfaces;
 
public interface IPlanAuditRepository : IGenericRepository<PlanAudit>
{
    Task<IEnumerable<PlanAudit>> GetByPlanAsync(Guid planId);
    Task<IEnumerable<PlanAudit>> GetByDateAsync(DateTime date); 
    Task<IEnumerable<PlanAudit>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
}