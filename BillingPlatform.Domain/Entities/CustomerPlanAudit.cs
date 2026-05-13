using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class CustomerPlanAudit
{
    public Guid CustomerPlanId { get; set; }
    public string ChangedColumn { get; set; } = string.Empty;
    public Customer_Plan_Audit_Action Action { get; set; }
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public Guid CustomerId { get; set; }
    public Guid? ChangedByAdminId { get; set; }
    public Guid? SubscriptionId { get; set; }
    public Guid TenantId { get; set; }

    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public Admin? ChangedByAdmin { get; set; }
    public Subscription? Subscription { get; set; }
    public Tenant Tenant { get; set; } = null!;
}