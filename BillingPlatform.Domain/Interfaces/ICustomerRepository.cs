using BillingPlatform.Domain.Entities;

namespace BillingPlatform.Domain.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<IEnumerable<Customer>> GetByTenantAsync(Guid tenantId);
    Task<Customer?> GetByEmailAsync(Guid tenantId, string email);
    Task<Customer?> GetByEmailonlyAsync(string email);
}