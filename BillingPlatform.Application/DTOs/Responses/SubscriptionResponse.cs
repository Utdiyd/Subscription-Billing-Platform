namespace BillingPlatform.Application.DTOs.Responses;

public class SubscriptionResponse
{
    public Guid Subscription_Id { get; set; }
    public DateTime PlanStartDate { get; set; }
    public DateTime PlanEndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsAutoRenew { get; set; }
    public DateTime? NextBillingDate { get; set; }
    public int AutoRenewCycleCount { get; set; }
    public bool IsActive { get; set; }

    // Snapshot fields
    public string? PlanName { get; set; }
    public decimal PlanPrice { get; set; }
    public string Currency { get; set; } = string.Empty;

    // Trial info
    public DateTime? TrailStartDate { get; set; }
    public DateTime? TrailEndDate { get; set; }

    // FK references
    public Guid PlanId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
}