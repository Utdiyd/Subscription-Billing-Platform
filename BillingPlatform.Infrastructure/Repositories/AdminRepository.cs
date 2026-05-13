using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class AdminRepository : GenericRepository<Admin>, IAdminRepository
{
    public AdminRepository(AppDbContext context) : base(context)
    {
    }

    // Used for login — find admin by email then verify password hash
    public async Task<Admin?> GetByEmailAsync(string email)
    {
        return await _context.Admins
            .Include(a => a.Tenant)  // also load Tenant data with the Admin
            .FirstOrDefaultAsync(a => a.Email.ToLower() == email.ToLower());
    }

    // Get all admins that belong to a specific tenant
    public async Task<IEnumerable<Admin>> GetByTenantAsync(Guid tenantId)
    {
        return await _context.Admins
            .Where(a => a.TenantId == tenantId)
            .ToListAsync();
    }
}