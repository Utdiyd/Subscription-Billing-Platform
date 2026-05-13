namespace BillingPlatform.Application.DTOs.Requests;

public class CreateSubscriptionRequest
{
    public Guid PlanId { get; set; }
    //public Guid CustomerId { get; set; }
    //public Guid TenantId { get; set; }

    public bool IsAutoRenew { get; set; } = false;
    
    /// <summary>
    /// Auto-renew cycle count - required when IsAutoRenew is true
    /// Defines how many times subscription will auto-renew
    /// </summary>
    public int? AutoRenewCycleCount { get; set; }

    // Trial dates — only needed when subscribing to a trial plan
    //public DateTime? TrialStartDate { get; set; }
    //public DateTime? TrialEndDate { get; set; }
}