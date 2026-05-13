using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;
using Microsoft.VisualBasic;

namespace BillingPlatform.Application.Interfaces;

public interface IPlanService
{
    Task<PlanResponse> CreatePlanAsync(CreatePlanRequest request , Guid TenantId , Guid AdminId);
    Task<PlanResponse?> GetPlanByIdAsync(Guid planId);
    Task<IEnumerable<PlanResponse>> GetPlansByTenantAsync(Guid tenantId);
    Task<IEnumerable<PlanResponse>> GetActivePlansByTenantAsync(Guid tenantId);

    // Update must NOT affect existing subscriptions
    // Snapshot fields on subscriptions remain unchanged
    Task<PlanResponse> UpdatePlanAsync(
        Guid planId, UpdatePlanRequest request, Guid adminId);

    // Retire = soft deactivate — existing subscriptions unaffected
    Task<bool> RetirePlanAsync(Guid planId, Guid adminId );
    Task<bool> ReActivePlanAsync(Guid planId, Guid adminId);
}