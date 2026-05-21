using BillingPlatform.Domain.Entities;
using  BillingPlatform.Domain.DTOs;

namespace BillingPlatform.Domain.Interfaces;

public interface ITenantRepository : IGenericRepository<Tenant>
{
    Task<Tenant?> GetByEmailAsync(string email);
    Task<bool> ExistsAsync(Guid tenantId);
    Task<IEnumerable<GetTenantIdName>> GetNameIdFromTenant();
    
}