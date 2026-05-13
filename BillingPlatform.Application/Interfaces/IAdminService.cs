using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;

namespace BillingPlatform.Application.Interfaces;

public interface IAdminService
{
    Task<AdminResponse> CreateAdminAsync(CreateAdminRequest request);
    Task<AuthResponse> LoginAsync(AdminLoginRequest request);
    Task<IEnumerable<AdminResponse>> GetAdminsByTenantAsync(Guid tenantId);
    Task<AdminResponse?> GetAdminByIdAsync(Guid adminId);
}