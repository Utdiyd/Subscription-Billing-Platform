using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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
}