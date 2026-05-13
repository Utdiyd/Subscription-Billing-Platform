namespace BillingPlatform.Domain.Entities;

public class Customer
{
    public Guid Customer_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Company { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public Guid TenantId { get; set; }

    // Navigation properties
    public Tenant Tenant { get; set; } = null!;
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<CustomerPlanAudit> CustomerPlanAudits { get; set; } = new List<CustomerPlanAudit>();
    public ICollection<InvoiceAudit> InvoiceAudits { get; set; } = new List<InvoiceAudit>();
}