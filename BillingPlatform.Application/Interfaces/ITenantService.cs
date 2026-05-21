using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;

namespace BillingPlatform.Application.Interfaces;

public interface ITenantService
{
    Task<TenantResponse> CreateTenantAsync(CreateTenantRequest request);
    Task<TenantResponse?> GetTenantByIdAsync(Guid tenantId);
    Task<IEnumerable<TenantResponse>> GetAllTenantsAsync();
    Task<IEnumerable<GetTenantIdNameDTO>> GetTenantIdNames();
    
    Task<TenantResponse> UpdateTenantAsync(Guid tenantId, UpdateTenantRequest request);
    Task<bool> DeactivateTenantAsync(Guid tenantId);
    Task<bool> ReactivateTenantAsync(Guid tenantId);
}