using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;
using BillingPlatform.Application.Interfaces;
using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Domain.DTOs;

namespace BillingPlatform.Application.Services;

public class TenantService : ITenantService
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IAdminRepository _adminRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IPlanRepository _planRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;

    public TenantService(
        ITenantRepository tenantRepository,
        IAdminRepository adminRepository,
        ICustomerRepository customerRepository,
        IPlanRepository planRepository,
        ISubscriptionRepository subscriptionRepository)
    {
        _tenantRepository = tenantRepository;
        _adminRepository = adminRepository;
        _customerRepository = customerRepository;
        _planRepository = planRepository;
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<TenantResponse> CreateTenantAsync(CreateTenantRequest request)
    {
        var existing = await _tenantRepository.GetByEmailAsync(request.Email);
        if (existing != null)
            throw new Exception($"Tenant with email {request.Email} already exists.");

        var tenant = new Tenant
        {
            Tenant_Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Description = request.Description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _tenantRepository.AddAsync(tenant);
        return MapToResponse(tenant);
    }

    public async Task<TenantResponse?> GetTenantByIdAsync(Guid tenantId)
    {
        var tenant = await _tenantRepository.GetByIdAsync(tenantId);
        if (tenant == null) return null;
        return MapToResponse(tenant);
    }

    public async Task<IEnumerable<TenantResponse>> GetAllTenantsAsync()
    {
        var tenants = await _tenantRepository.GetAllAsync();
        return tenants.Select(MapToResponse);
    }


    public async Task<IEnumerable<GetTenantIdNameDTO>> GetTenantIdNames()
    {
        var tenants = await _tenantRepository.GetNameIdFromTenant();
        return tenants.Select(MapToResponseNameId);
    }




    public async Task<TenantResponse> UpdateTenantAsync(
        Guid tenantId, UpdateTenantRequest request)
    {
        var tenant = await _tenantRepository.GetByIdAsync(tenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        tenant.Name = string.IsNullOrWhiteSpace(request.Name)
            ? tenant.Name
            : request.Name!;
        tenant.Email = string.IsNullOrWhiteSpace(request.Email)
            ? tenant.Email
            : request.Email!;
        tenant.Description = string.IsNullOrWhiteSpace(request.Description)
            ? tenant.Description
            : request.Description!;

        await _tenantRepository.UpdateAsync(tenant);
        return MapToResponse(tenant);
    }

    public async Task<bool> DeactivateTenantAsync(Guid tenantId)
    {
        var tenant = await _tenantRepository.GetByIdAsync(tenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        tenant.IsActive = false;
        await _tenantRepository.UpdateAsync(tenant);

        var admins = await _adminRepository.GetByTenantAsync(tenantId);
        foreach (var admin in admins)
        {
            admin.IsActive = false;
            await _adminRepository.UpdateAsync(admin);
        }

        var customers = await _customerRepository.GetByTenantAsync(tenantId);
        foreach (var customer in customers)
        {
            customer.IsActive = false;
            await _customerRepository.UpdateAsync(customer);
        }

        var plans = await _planRepository.GetByTenantAsync(tenantId);
        foreach (var plan in plans)
        {
            plan.Is_Active = Active_Status.Not_Active;
            await _planRepository.UpdateAsync(plan);
        }

        var subscriptions = await _subscriptionRepository.GetByTenantAsync(tenantId);
        foreach (var subscription in subscriptions)
        {
            if (subscription.Status != SubscriptionStatus.Cancelled &&
                subscription.Status != SubscriptionStatus.Expired)
            {
                subscription.Status = SubscriptionStatus.Suspended;
            }
            subscription.IsActive = false;
            subscription.NextBillingDate = null;
            await _subscriptionRepository.UpdateAsync(subscription);
        }

        return true;
    }

    public async Task<bool> ReactivateTenantAsync(Guid tenantId)
    {
        var tenant = await _tenantRepository.GetByIdAsync(tenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        if (tenant.IsActive)
            return true;

        tenant.IsActive = true;
        await _tenantRepository.UpdateAsync(tenant);

        var admins = await _adminRepository.GetByTenantAsync(tenantId);
        foreach (var admin in admins)
        {
            admin.IsActive = true;
            await _adminRepository.UpdateAsync(admin);
        }

        var customers = await _customerRepository.GetByTenantAsync(tenantId);
        foreach (var customer in customers)
        {
            customer.IsActive = true;
            await _customerRepository.UpdateAsync(customer);
        }

        var plans = await _planRepository.GetByTenantAsync(tenantId);
        foreach (var plan in plans)
        {
            plan.Is_Active = Active_Status.Active;
            await _planRepository.UpdateAsync(plan);
        }

        var subscriptions = await _subscriptionRepository.GetByTenantAsync(tenantId);
        foreach (var subscription in subscriptions)
        {
            if (subscription.Status == SubscriptionStatus.Suspended)
            {
                subscription.Status = SubscriptionStatus.Active;
            }
            subscription.IsActive = true;
            await _subscriptionRepository.UpdateAsync(subscription);
        }

        return true;
    }

    private TenantResponse MapToResponse(Tenant tenant) => new TenantResponse
    {
        Tenant_Id = tenant.Tenant_Id,
        Name = tenant.Name,
        Email = tenant.Email,
        Description = tenant.Description,
        IsActive = tenant.IsActive,
        CreatedAt = tenant.CreatedAt
    };

    private GetTenantIdNameDTO MapToResponseNameId(GetTenantIdName tenant) => new GetTenantIdNameDTO
    {
        Tenant_Id = tenant.Tenant_Id,
        Name = tenant.Name
    };
}
