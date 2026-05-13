using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(AppDbContext context) : base(context)
    {
    }

    // Get all customers under a specific tenant
    // Include Tenant so service can read Tenant.Name for Company field
    public async Task<IEnumerable<Customer>> GetByTenantAsync(Guid tenantId)
    {
        return await _context.Customers
            .Include(c => c.Tenant)
            .Where(c => c.TenantId == tenantId)
            .ToListAsync();
    }

    // Check if email is already registered under this tenant
    // Prevents duplicate customers within same tenant
    public async Task<Customer?> GetByEmailAsync(Guid tenantId, string email)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(c =>
                c.TenantId == tenantId &&
                c.Email.ToLower() == email.ToLower());
    }
    public async Task<Customer?> GetByEmailonlyAsync(string email)
    {
        return await _context.Customers
            .Include(c => c.Tenant) // also load Tenant data with the Admin
            .FirstOrDefaultAsync(a => a.Email.ToLower() == email.ToLower());
    }
}