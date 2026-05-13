using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class Plan
{
    public Guid Plan_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "INR";
    public int Plan_Duration { get; set; }

    public bool IsTrial { get; set; } = false;
    public int TrialDays { get; set; } = 0;
    public Active_Status? Is_Active { get; set; } = Active_Status.Active;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Foreign keys
    public Guid TenantId { get; set; }
    public Guid Admin_Id { get; set; }

    // Navigation properties
    public Tenant Tenant { get; set; } = null!;
    public Admin CreatedByAdmin { get; set; } = null!;
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<PlanAudit> PlanAudits { get; set; } = new List<PlanAudit>();
}