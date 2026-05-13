using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class InvoiceAudit
{
    public Guid InvoiceAuditId { get; set; }
    public Invoice_Audit_Action Action { get; set; }
    public DateTime AuditAt { get; set; } = DateTime.UtcNow;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string ChangedColumn { get; set; } = string.Empty;
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;

    // Foreign keys
    public Guid InvoiceId { get; set; }
    public Guid ChangedByAdminId { get; set; }
    public Guid TenantId { get; set; }
    public Guid CustomerId { get; set; }

    // Navigation properties
    public Invoice Invoice { get; set; } = null!;
    public Admin ChangedByAdmin { get; set; } = null!;
    public Tenant Tenant { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
}