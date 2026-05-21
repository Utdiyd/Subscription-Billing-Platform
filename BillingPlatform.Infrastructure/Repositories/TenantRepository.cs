using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using BillingPlatform.Domain.DTOs;

namespace BillingPlatform.Infrastructure.Repositories;

public class TenantRepository : GenericRepository<Tenant>, ITenantRepository
{
    public TenantRepository(AppDbContext context) : base(context)
    {
    }

    // Find tenant by email — used during login and duplicate check
    public async Task<Tenant?> GetByEmailAsync(string email)
    {
        return await _context.Tenants
            .FirstOrDefaultAsync(t => t.Email.ToLower() == email.ToLower());
    }

    // Quick check if a tenant exists — used for FK validation in other services
    public async Task<bool> ExistsAsync(Guid tenantId)
    {
        return await _context.Tenants
            .AnyAsync(t => t.Tenant_Id == tenantId);
    }

    // Function for getting the name and then the ID only for the tenant . 

    
    public async Task<IEnumerable<GetTenantIdName>> GetNameIdFromTenant()
{
    return await _context.Tenants
        .Select(t => new GetTenantIdName
        {
            Tenant_Id = t.Tenant_Id,
            Name = t.Name
        })
        .ToListAsync();
}

}