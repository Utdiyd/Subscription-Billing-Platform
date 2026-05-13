using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class PlanAudit
{
    public Guid PlanAuditId { get; set; }
    public string ChangedColumn { get; set; } = string.Empty;
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
    public Plan_Audit_Action Action { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public Guid PlanId { get; set; }
    public Guid ChangedByAdminId { get; set; }

    // Navigation properties
    public Plan Plan { get; set; } = null!;
    public Admin ChangedByAdmin { get; set; } = null!;
}