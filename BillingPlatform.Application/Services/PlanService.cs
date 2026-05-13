using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;
using BillingPlatform.Application.Interfaces;
using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;

namespace BillingPlatform.Application.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _planRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IPlanAuditRepository _planAuditRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;

    public PlanService(
        IPlanRepository planRepository,
        ITenantRepository tenantRepository,
        IPlanAuditRepository planAuditRepository , 
        ISubscriptionRepository subscriptionRepository)
    {
        _planRepository = planRepository;
        _tenantRepository = tenantRepository;
        _planAuditRepository = planAuditRepository;
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<PlanResponse> CreatePlanAsync(CreatePlanRequest request , Guid TenantId , Guid AdminId)
    {
        var tenant = await _tenantRepository.GetByIdAsync(TenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        // TRIAL VALIDATION: If IsTrial is false, force TrialDays to 0
        var trialDays = !request.IsTrial ? 0 : request.TrialDays;

        var plan = new Plan
        {
            Plan_Id = Guid.NewGuid(),
            Name = request.Name,
            Price = request.Price,
            Currency = request.Currency,
            Plan_Duration = request.Plan_Duration,
            IsTrial = request.IsTrial,
            TrialDays = trialDays,  // Will be 0 if IsTrial is false
            Is_Active = Active_Status.Active,
            Description = request.Description,
            TenantId = TenantId,
            Admin_Id = AdminId,
            CreatedAt = DateTime.UtcNow
        };

        await _planRepository.AddAsync(plan);

        // Write PlanAudit for creation
        await _planAuditRepository.AddAsync(new PlanAudit
        {
            PlanAuditId = Guid.NewGuid(),
            ChangedColumn = "Plan",
            OldValue = "None",
            NewValue = plan.Name,
            Action = Plan_Audit_Action.Create,
            ChangedAt = DateTime.UtcNow,
            PlanId = plan.Plan_Id,
            ChangedByAdminId = AdminId
        });

        return MapToResponse(plan);
    }

    public async Task<PlanResponse?> GetPlanByIdAsync(Guid planId)
    {
        var plan = await _planRepository.GetByIdAsync(planId);
        if (plan == null) return null;
        return MapToResponse(plan);
    }

    public async Task<IEnumerable<PlanResponse>> GetPlansByTenantAsync(Guid tenantId)
    {
        var plans = await _planRepository.GetByTenantAsync(tenantId);
        return plans.Select(MapToResponse);
    }

    public async Task<IEnumerable<PlanResponse>> GetActivePlansByTenantAsync(
        Guid tenantId)
    {
        var plans = await _planRepository.GetActivePlansByTenantAsync(tenantId);
        return plans.Select(MapToResponse);
    }

    public async Task<PlanResponse> UpdatePlanAsync(
        Guid planId, UpdatePlanRequest request, Guid adminId)
    {
        var plan = await _planRepository.GetByIdAsync(planId);
        if (plan == null)
            throw new Exception("Plan not found.");

        if (plan.Is_Active == Active_Status.Not_Active)
            throw new Exception("Cannot update a retired plan.");

        // Write audit for each field that changed
        // IMPORTANT: Updating a plan does NOT affect existing subscriptions
        // because subscriptions store snapshot fields (PlanName, PlanPrice, Currency)
        var newName = string.IsNullOrWhiteSpace(request.Name)
            ? plan.Name
            : request.Name!;
        var newPrice = request.Price ?? plan.Price;
        var newDescription = string.IsNullOrWhiteSpace(request.Description)
            ? plan.Description
            : request.Description;
        var newPlanDuration = request.Plan_Duration ?? plan.Plan_Duration;

        await WriteAuditIfChanged(planId, adminId, "Name",
            plan.Name, newName);
        await WriteAuditIfChanged(planId, adminId, "Price",
            plan.Price.ToString(), newPrice.ToString());
        await WriteAuditIfChanged(planId, adminId, "Plan_Duration",
            plan.Plan_Duration.ToString(), newPlanDuration.ToString());

        // Apply updates
        plan.Name = newName;
        plan.Price = newPrice;
        plan.Description = newDescription;
        plan.Plan_Duration = newPlanDuration;
        plan.UpdatedAt = DateTime.UtcNow;

        await _planRepository.UpdateAsync(plan);
        return MapToResponse(plan);
    }

    public async Task<bool> RetirePlanAsync(Guid planId, Guid adminId)
    {
        var plan = await _planRepository.GetByIdAsync(planId);
        if (plan == null)
            throw new Exception("Plan not found.");

        if (plan.Is_Active == Active_Status.Not_Active)
            throw new Exception("Plan is already retired.");

        // Write audit before retiring
        await _planAuditRepository.AddAsync(new PlanAudit
        {
            PlanAuditId = Guid.NewGuid(),
            ChangedColumn = "Is_Active",
            OldValue = Active_Status.Active.ToString(),
            NewValue = Active_Status.Not_Active.ToString(),
            Action = Plan_Audit_Action.Cancel,
            ChangedAt = DateTime.UtcNow,
            PlanId = planId,
            ChangedByAdminId = adminId
        });
/*
        var subscriptions = await _subscriptionRepository.GetByPlanAsync(planId);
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
        */

        plan.Is_Active = Active_Status.Not_Active;
        plan.UpdatedAt = DateTime.UtcNow;
        await _planRepository.UpdateAsync(plan);
        return true;
    }


// Created By Velan ReActive

public async Task<bool> ReActivePlanAsync(Guid planId, Guid adminId)
    {
        var plan = await _planRepository.GetByIdAsync(planId);
        if (plan == null)
            throw new Exception("Plan not found.");

        if (plan.Is_Active == Active_Status.Active)
            throw new Exception("Plan is already In Active Status.");

        // Write audit before retiring
        await _planAuditRepository.AddAsync(new PlanAudit
        {
            PlanAuditId = Guid.NewGuid(),
            ChangedColumn = "Is_Active",
            OldValue = Active_Status.Not_Active.ToString(),
            NewValue = Active_Status.Active.ToString(),
            Action = Plan_Audit_Action.Reactive,
            ChangedAt = DateTime.UtcNow,
            PlanId = planId,
            ChangedByAdminId = adminId
        });
        /*
        var subscriptions = await _subscriptionRepository.GetByTenantAsync(planId);
        foreach (var subscription in subscriptions)
        {
            if (subscription.Status == SubscriptionStatus.Suspended)
            {
                subscription.Status = SubscriptionStatus.Active;
            }
            subscription.IsActive = true;
            await _subscriptionRepository.UpdateAsync(subscription);
        }
        */

        plan.Is_Active = Active_Status.Active;
        plan.UpdatedAt = DateTime.UtcNow;
        await _planRepository.UpdateAsync(plan);
        return true;
    }

// The Reactive Plan Done By Velan
    private async Task WriteAuditIfChanged(
        Guid planId, Guid adminId,
        string column, string oldVal, string newVal)
    {
        if (oldVal == newVal) return;

        await _planAuditRepository.AddAsync(new PlanAudit
        {
            PlanAuditId = Guid.NewGuid(),
            ChangedColumn = column,
            OldValue = oldVal,
            NewValue = newVal,
            Action = Plan_Audit_Action.Change,
            ChangedAt = DateTime.UtcNow,
            PlanId = planId,
            ChangedByAdminId = adminId
        });
    }

    private PlanResponse MapToResponse(Plan plan) => new PlanResponse
    {
        Plan_Id = plan.Plan_Id,
        Name = plan.Name,
        Price = plan.Price,
        Currency = plan.Currency,
        Plan_Duration = plan.Plan_Duration,
        DurationLabel = $"{plan.Plan_Duration} Month{(plan.Plan_Duration > 1 ? "s" : "")}",
        IsTrial = plan.IsTrial,
        TrialDays = plan.TrialDays,
        Is_Active = plan.Is_Active?.ToString() ?? Active_Status.Not_Active.ToString(),
        Description = plan.Description,
        TenantId = plan.TenantId,
        CreatedAt = plan.CreatedAt
    };
}