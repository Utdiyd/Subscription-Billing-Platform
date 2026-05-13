using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;

namespace BillingPlatform.Application.Interfaces;

public interface ISubscriptionService
{
    // PlanName, PlanPrice, Currency auto-fetched from Plan in implementation
    Task<SubscriptionResponse> CreateSubscriptionAsync(
        CreateSubscriptionRequest request , Guid Admin_Id , Guid Tenant_Id , Guid custom_is);

    Task<SubscriptionResponse?> GetSubscriptionByIdAsync(Guid subscriptionId);
    Task<IEnumerable<SubscriptionResponse>> GetSubscriptionsByCustomerAsync(
        Guid customerId);
    Task<IEnumerable<SubscriptionResponse>> GetSubscriptionsByTenantAsync(
        Guid tenantId);
    Task ProcessDueSubscriptionsAsync();

    // Each of these writes a CustomerPlanAudit row
    Task<SubscriptionResponse> CancelSubscriptionAsync(
        Guid subscriptionId, Guid adminId);
    Task<SubscriptionResponse> SuspendSubscriptionAsync(
        Guid subscriptionId, Guid adminId);
    Task<SubscriptionResponse> ReactivateSubscriptionAsync(
        Guid subscriptionId, Guid adminId);

    // Upgrade/downgrade — changes plan, creates audit log
    Task<SubscriptionResponse> ChangePlanAsync(
        Guid subscriptionId, Guid newPlanId, Guid adminId);
}