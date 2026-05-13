using BillingPlatform.Domain.Entities;

namespace BillingPlatform.Domain.Interfaces;

public interface ITenantRepository : IGenericRepository<Tenant>
{
    Task<Tenant?> GetByEmailAsync(string email);
    Task<bool> ExistsAsync(Guid tenantId);
    
}