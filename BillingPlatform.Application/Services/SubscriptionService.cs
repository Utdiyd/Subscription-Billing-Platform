using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;
using BillingPlatform.Application.Interfaces;
using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;

namespace BillingPlatform.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPlanRepository _planRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ICustomerPlanAuditRepository _auditRepository;
    private readonly IInvoiceService _invoiceService;

    public SubscriptionService(
        ISubscriptionRepository subscriptionRepository,
        IPlanRepository planRepository,
        ICustomerRepository customerRepository,
        ICustomerPlanAuditRepository auditRepository,
        IInvoiceService invoiceService)
    {
        _subscriptionRepository = subscriptionRepository;
        _planRepository = planRepository;
        _customerRepository = customerRepository;
        _auditRepository = auditRepository;
        _invoiceService = invoiceService;
    }

    public async Task<SubscriptionResponse> CreateSubscriptionAsync(
        CreateSubscriptionRequest request , Guid Admin_Id , Guid Tenant_Id , Guid custom_is)
    {
        // Validate plan exists and is active
        var plan = await _planRepository.GetByIdAsync(request.PlanId);
        if (plan == null)
            throw new Exception("Plan not found.");
        if (plan.Is_Active == Active_Status.Not_Active)
            throw new Exception("Cannot subscribe to a retired plan.");

        // Validate customer exists
        var customer = await _customerRepository.GetByIdAsync(custom_is);
        if (customer == null)
            throw new Exception("Customer not found.");

        // Validate AutoRenewCycleCount if AutoRenew is enabled
        if (request.IsAutoRenew && (!request.AutoRenewCycleCount.HasValue || request.AutoRenewCycleCount.Value <= 0))
            throw new Exception("AutoRenewCycleCount must be greater than 0 when IsAutoRenew is true.");

        var startDate = DateTime.UtcNow;
        
        // Calculate trial and plan dates based on plan's trial configuration
        DateTime? trialStartDate = null;
        DateTime? trialEndDate = null;
        DateTime planStartDate;
        DateTime planEndDate;
        DateTime? nextBillingDate = null;

        if (plan.IsTrial && plan.TrialDays > 0)
        {
            // Plan has trial period
            trialStartDate = startDate;
            trialEndDate = startDate.AddDays(plan.TrialDays);
            planStartDate = trialEndDate.Value.AddDays(1); // Start plan after trial ends
            planEndDate = planStartDate.AddMonths(plan.Plan_Duration);
        }
        else
        {
            // No trial period - plan starts immediately
            planStartDate = startDate;
            planEndDate = startDate.AddMonths(plan.Plan_Duration);
            // Trial dates remain null
        }

        // Set next billing date only if auto-renew is enabled
        if (request.IsAutoRenew)
        {
            nextBillingDate = planEndDate;
        }

        var subscription = new Subscription
        {
            Subscription_Id = Guid.NewGuid(),
            PlanStartDate = planStartDate,
            PlanEndDate = planEndDate,
            Status = SubscriptionStatus.Active,
            IsAutoRenew = request.IsAutoRenew,
            NextBillingDate = nextBillingDate, // Null if not auto-renewing
            // Use provided AutoRenewCycleCount if IsAutoRenew is true, otherwise 0
            AutoRenewCycleCount = request.IsAutoRenew ? (request.AutoRenewCycleCount ?? 0) : 0,
            IsActive = true,

            // SERVICE LOGIC: Snapshot plan details at subscription time
            // If plan price changes later, these values stay unchanged
            // so invoices remain accurate
            PlanName = plan.Name,
            PlanPrice = plan.Price,
            Currency = plan.Currency,

            // Trial dates - null if no trial
            TrailStartDate = trialStartDate,
            TrailEndDate = trialEndDate,

            PlanId = request.PlanId,
            CustomerId = custom_is,
            TenantId = Tenant_Id,
            CreatedAt = DateTime.UtcNow
        };

        await _subscriptionRepository.AddAsync(subscription);

        // Write audit for new subscription creation
        await WriteSubscriptionAudit(
            subscription.Subscription_Id,
            Tenant_Id,
            Admin_Id,     
            Customer_Plan_Audit_Action.Create,
            "Status", "None", SubscriptionStatus.Active.ToString(),
            custom_is);

        // AUTO-GENERATE INVOICE on subscription creation
        try
        {
            await _invoiceService.GenerateInvoiceAsync(new GenerateInvoiceRequest
            {
                SubscriptionId = subscription.Subscription_Id,
                TenantId = Tenant_Id,
                GeneratedByAdminId = Admin_Id
            });
        }
        catch (Exception ex)
        {
            // Log but don't throw — invoice generation failure shouldn't prevent subscription creation
            // In production, implement proper logging here
            System.Diagnostics.Debug.WriteLine($"Invoice auto-generation failed: {ex.Message}");
        }

        return MapToResponse(subscription, customer.Name);
    }

    public async Task<SubscriptionResponse?> GetSubscriptionByIdAsync(
        Guid subscriptionId)
    {
        var sub = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (sub == null) return null;

        var customer = await _customerRepository.GetByIdAsync(sub.CustomerId);
        return MapToResponse(sub, customer?.Name ?? string.Empty);
    }

    public async Task<IEnumerable<SubscriptionResponse>> GetSubscriptionsByCustomerAsync(
        Guid customerId)
    {
        var subs = await _subscriptionRepository.GetByCustomerAsync(customerId);
        var customer = await _customerRepository.GetByIdAsync(customerId);
        return subs.Select(s => MapToResponse(s, customer?.Name ?? string.Empty));
    }

    public async Task<IEnumerable<SubscriptionResponse>> GetSubscriptionsByTenantAsync(
        Guid tenantId)
    {
        var subs = await _subscriptionRepository.GetByTenantAsync(tenantId);
        return subs.Select(s => MapToResponse(s, s.Customer?.Name ?? string.Empty));
    }

    public async Task ProcessDueSubscriptionsAsync()
    {
        var now = DateTime.UtcNow;
        var dueSubscriptions = await _subscriptionRepository
            .GetSubscriptionsDueForAutoRenewAsync(now);

        foreach (var subscription in dueSubscriptions)
        {
            try
            {
                await ProcessDueSubscriptionAsync(subscription);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to process due subscription {subscription.Subscription_Id}: {ex.Message}");
            }
        }
    }

    private async Task ProcessDueSubscriptionAsync(Subscription subscription)
    {
        if (subscription == null) return;
        if (!subscription.IsActive || subscription.Status != SubscriptionStatus.Active)
            return;

        var oldStatus = subscription.Status?.ToString() ?? "Unknown";

        if (subscription.IsAutoRenew)
        {
            if (subscription.AutoRenewCycleCount > 0)
            {
                var plan = await _planRepository.GetByIdAsync(subscription.PlanId);
                if (plan == null)
                    throw new Exception("Plan not found for auto-renew subscription.");

                var nextStartDate = subscription.PlanEndDate.AddDays(1);
                var nextEndDate = nextStartDate.AddMonths(plan.Plan_Duration);

                subscription.PlanStartDate = nextStartDate;
                subscription.PlanEndDate = nextEndDate;
                subscription.NextBillingDate = nextEndDate;
                subscription.AutoRenewCycleCount -= 1;

                if (subscription.AutoRenewCycleCount == 0)
                {
                    subscription.IsAutoRenew = false;
                }

                await _subscriptionRepository.UpdateAsync(subscription);

                await _invoiceService.GenerateInvoiceAsync(new GenerateInvoiceRequest
                {
                    SubscriptionId = subscription.Subscription_Id,
                    TenantId = subscription.TenantId,
                    GeneratedByAdminId = Guid.Empty
                });

                await WriteSubscriptionAudit(
                    subscription.Subscription_Id,
                    subscription.TenantId,
                    null,
                    Customer_Plan_Audit_Action.Extend,
                    "BillingPeriod",
                    "",
                    $"{subscription.PlanStartDate:yyyy-MM-dd} to {subscription.PlanEndDate:yyyy-MM-dd}",
                    subscription.CustomerId);

                if (!subscription.IsAutoRenew && subscription.AutoRenewCycleCount == 0)
                {
                    // Subscription remains active for this final renewed period,
                    // then will be deactivated once the next billing date arrives.
                    return;
                }

                return;
            }

            subscription.IsAutoRenew = false;
            subscription.IsActive = false;
            subscription.Status = SubscriptionStatus.Expired;
            subscription.NextBillingDate = null;

            await _subscriptionRepository.UpdateAsync(subscription);
            await WriteSubscriptionAudit(
                subscription.Subscription_Id,
                subscription.TenantId,
                null,
                Customer_Plan_Audit_Action.Cancel,
                "Status",
                oldStatus,
                subscription.Status?.ToString() ?? "Expired",
                subscription.CustomerId);
            return;
        }

        subscription.IsActive = false;
        subscription.Status = SubscriptionStatus.Expired;
        subscription.NextBillingDate = null;

        await _subscriptionRepository.UpdateAsync(subscription);
        await WriteSubscriptionAudit(
            subscription.Subscription_Id,
            subscription.TenantId,
            null,
            Customer_Plan_Audit_Action.Cancel,
            "Status",
            oldStatus,
            subscription.Status?.ToString() ?? "Expired",
            subscription.CustomerId);
    }

    public async Task<SubscriptionResponse> CancelSubscriptionAsync(
        Guid subscriptionId, Guid adminId)
    {
        var sub = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (sub == null)
            throw new Exception("Subscription not found.");

        if (sub.Status == SubscriptionStatus.Cancelled)
            throw new Exception("Subscription is already cancelled.");

        var oldStatus = sub.Status?.ToString() ?? "Unknown";

        sub.Status = SubscriptionStatus.Cancelled;
        sub.IsActive = false;

        await _subscriptionRepository.UpdateAsync(sub);

        // Write audit — every status change must be logged
        await WriteSubscriptionAudit(
            subscriptionId, sub.TenantId, adminId,
            Customer_Plan_Audit_Action.Cancel,
            "Status", oldStatus, SubscriptionStatus.Cancelled.ToString(),
            sub.CustomerId);

        var customer = await _customerRepository.GetByIdAsync(sub.CustomerId);
        return MapToResponse(sub, customer?.Name ?? string.Empty);
    }

    public async Task<SubscriptionResponse> SuspendSubscriptionAsync(
        Guid subscriptionId, Guid adminId)
    {
        var sub = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (sub == null)
            throw new Exception("Subscription not found.");

        if (sub.Status != SubscriptionStatus.Active)
            throw new Exception("Only active subscriptions can be suspended.");

        var oldStatus = sub.Status?.ToString() ?? "Unknown";
        sub.Status = SubscriptionStatus.Suspended;

        await _subscriptionRepository.UpdateAsync(sub);
        // For Audit
        await WriteSubscriptionAudit(
            subscriptionId, sub.TenantId, adminId,
            Customer_Plan_Audit_Action.Add,
            "Status", oldStatus, SubscriptionStatus.Suspended.ToString(),
            sub.CustomerId);

        var customer = await _customerRepository.GetByIdAsync(sub.CustomerId);
        return MapToResponse(sub, customer?.Name ?? string.Empty);
    }

    public async Task<SubscriptionResponse> ReactivateSubscriptionAsync(
        Guid subscriptionId, Guid adminId)
    {
        var sub = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (sub == null)
            throw new Exception("Subscription not found.");

        if (sub.Status == SubscriptionStatus.Cancelled)
            throw new Exception("Cancelled subscriptions cannot be reactivated.");

        if (sub.Status == SubscriptionStatus.Expired)
            throw new Exception(
                "Expired subscriptions cannot be reactivated. Create a new subscription.");

        var oldStatus = sub.Status?.ToString() ?? "Unknown";
        sub.Status = SubscriptionStatus.Active;
        sub.IsActive = true;

        await _subscriptionRepository.UpdateAsync(sub);
        // For Audit
        await WriteSubscriptionAudit(
            subscriptionId, sub.TenantId, adminId,
            Customer_Plan_Audit_Action.Add,
            "Status", oldStatus, SubscriptionStatus.Active.ToString(),
            sub.CustomerId);

        var customer = await _customerRepository.GetByIdAsync(sub.CustomerId);
        return MapToResponse(sub, customer?.Name ?? string.Empty);
    }

    public async Task<SubscriptionResponse> ChangePlanAsync(
        Guid subscriptionId, Guid newPlanId, Guid adminId)
    {
        var sub = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (sub == null)
            throw new Exception("Subscription not found.");

        if (sub.Status != SubscriptionStatus.Active)
            throw new Exception("Only active subscriptions can change plan.");

        var newPlan = await _planRepository.GetByIdAsync(newPlanId);
        if (newPlan == null)
            throw new Exception("New plan not found.");
        if (newPlan.Is_Active == Active_Status.Not_Active)
            throw new Exception("Cannot switch to a retired plan.");

        var oldPlanName = sub.PlanName;

        // Update subscription with new plan snapshot
        sub.PlanId = newPlanId;
        sub.PlanName = newPlan.Name;
        sub.PlanPrice = newPlan.Price;
        sub.Currency = newPlan.Currency;
        sub.PlanStartDate = DateTime.UtcNow;
        sub.PlanEndDate = sub.PlanStartDate.AddMonths(newPlan.Plan_Duration);
        sub.NextBillingDate = sub.IsAutoRenew ? sub.PlanEndDate : null;

        await _subscriptionRepository.UpdateAsync(sub);

        // AUTO-GENERATE INVOICE when plan is changed
        try
        {
            await _invoiceService.GenerateInvoiceAsync(new GenerateInvoiceRequest
            {
                SubscriptionId = sub.Subscription_Id,
                TenantId = sub.TenantId,
                GeneratedByAdminId = adminId
            });
        }
        catch (Exception ex)
        {
            // preserve successful plan change even if invoice generation fails
            System.Diagnostics.Debug.WriteLine($"Invoice auto-generation on plan change failed: {ex.Message}");
        }

        // Write audit for plan change — upgrade or downgrade
        await WriteSubscriptionAudit(
            subscriptionId, sub.TenantId, adminId,
            Customer_Plan_Audit_Action.Extend,
            "PlanName", oldPlanName ?? string.Empty, newPlan.Name,
            sub.CustomerId);

        var customer = await _customerRepository.GetByIdAsync(sub.CustomerId);
        return MapToResponse(sub, customer?.Name ?? string.Empty);
    }

    // Central audit writer for all subscription changes
    private async Task WriteSubscriptionAudit(
        Guid subscriptionId, Guid tenantId, Guid? adminId,
        Customer_Plan_Audit_Action action,
        string column, string oldVal, string newVal,
        Guid customerId)
    {
        await _auditRepository.AddAsync(new CustomerPlanAudit
        {
            CustomerPlanId = Guid.NewGuid(),
            ChangedColumn = column,
            Action = action,
            OldValue = oldVal,
            NewValue = newVal,
            ChangedAt = DateTime.UtcNow,
            CustomerId = customerId,
            ChangedByAdminId = adminId,  // Can be null if no admin available
            SubscriptionId = subscriptionId,
            TenantId = tenantId
        });
    }

    private SubscriptionResponse MapToResponse(
        Subscription sub, string customerName) => new SubscriptionResponse
    {
        Subscription_Id = sub.Subscription_Id,
        PlanStartDate = sub.PlanStartDate,
        PlanEndDate = sub.PlanEndDate,
        Status = sub.Status?.ToString() ?? "Unknown",
        IsAutoRenew = sub.IsAutoRenew,
        NextBillingDate = sub.NextBillingDate,
        AutoRenewCycleCount = sub.AutoRenewCycleCount,
        IsActive = sub.IsActive,
        PlanName = sub.PlanName,
        PlanPrice = sub.PlanPrice,
        Currency = sub.Currency,
        TrailStartDate = sub.TrailStartDate,
        TrailEndDate = sub.TrailEndDate,
        PlanId = sub.PlanId,
        CustomerId = sub.CustomerId,
        CustomerName = customerName,
        TenantId = sub.TenantId,
        CreatedAt = sub.CreatedAt
    };
}