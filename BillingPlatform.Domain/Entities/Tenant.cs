namespace BillingPlatform.Domain.Entities;

public class Tenant
{
    public Guid Tenant_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Admin> Admins { get; set; } = new List<Admin>();
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Plan> Plans { get; set; } = new List<Plan>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    public ICollection<CustomerPlanAudit> CustomerPlanAudits { get; set; } = new List<CustomerPlanAudit>();
    public ICollection<InvoiceAudit> InvoiceAudits { get; set; } = new List<InvoiceAudit>();
}