using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class Subscription
{
    public Guid Subscription_Id { get; set; }
    public DateTime PlanStartDate { get; set; }
    public DateTime PlanEndDate { get; set; }
    public SubscriptionStatus? Status { get; set; } = SubscriptionStatus.Active;
    public bool IsAutoRenew { get; set; } = false;
    public DateTime? NextBillingDate { get; set; }
    public int AutoRenewCycleCount { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? PlanName { get; set; }
    public decimal PlanPrice { get; set; }
    public string Currency { get; set; } = "INR";
    public DateTime? TrailStartDate { get; set; }
    public DateTime? TrailEndDate { get; set; }
    

    // Foreign keys
    public Guid PlanId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid TenantId { get; set; }

    // Navigation properties
    public Plan Plan { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Tenant Tenant { get; set; } = null!;
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<CustomerPlanAudit> CustomerPlanAudits { get; set; } = new List<CustomerPlanAudit>();
}