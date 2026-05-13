using BillingPlatform.Domain.Entities;
 
namespace BillingPlatform.Domain.Interfaces;
 
public interface IPlanRepository : IGenericRepository<Plan>
{
    Task<IEnumerable<Plan>> GetByTenantAsync(Guid tenantId);
    Task<IEnumerable<Plan>> GetActivePlansByTenantAsync(Guid tenantId);
}