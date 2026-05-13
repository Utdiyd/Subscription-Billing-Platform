using BillingPlatform.Domain.Entities;

namespace BillingPlatform.Domain.Interfaces;

public interface IAdminRepository : IGenericRepository<Admin>
{
    Task<Admin?> GetByEmailAsync(string email);
    Task<IEnumerable<Admin>> GetByTenantAsync(Guid tenantId);
}