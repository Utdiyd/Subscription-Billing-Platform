using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class Invoice
{
    public Guid Invoice_Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime BillingStartDate { get; set; }
    public DateTime BillingEndDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "INR";
    public InvoiceStatus? Status { get; set; } = InvoiceStatus.Draft;
    public DateTime GeneratedDate { get; set; }
    public string? Description { get; set; }
    public DateTime? PaidDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public Guid SubscriptionId { get; set; }
    public Guid PlanId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid TenantId { get; set; }

    // Navigation properties
    public Subscription Subscription { get; set; } = null!;
    public Plan Plan { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Tenant Tenant { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<InvoiceAudit> InvoiceAudits { get; set; } = new List<InvoiceAudit>();
}   