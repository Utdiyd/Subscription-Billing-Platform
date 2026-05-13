using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;

namespace BillingPlatform.Application.Interfaces;

public interface ICustomerService
{
    // Company auto-fetched from Tenant.Name in implementation
    Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request , Guid TenantId);
    Task<CustomerResponse?> GetCustomerByIdAsync(Guid customerId);
    Task<AuthResponse> LoginAsync(CustomerLoginRequest request);
    Task<CustomerResponse> RegisterAsync(CustomerRegistrationRequest request);
    Task<IEnumerable<CustomerResponse>> GetCustomersByTenantAsync(Guid tenantId);
    Task<CustomerResponse> UpdateCustomerAsync(
        Guid customerId, UpdateCustomerRequest request, Guid adminId);
    Task<CustomerResponse> DeactivateCustomerAsync(
        Guid customerId, Guid adminId, Guid tenantId);
    Task<CustomerResponse> ReactivateCustomerAsync(
        Guid customerId, Guid adminId, Guid tenantId);
}