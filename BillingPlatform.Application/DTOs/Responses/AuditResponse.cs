namespace BillingPlatform.Application.DTOs.Responses;

// Generic audit response — used for PlanAudit, CustomerPlanAudit, InvoiceAudit
public class AuditResponse
{
    public Guid AuditId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ChangedColumn { get; set; } = string.Empty;
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
    public string ChangedByAdmin { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}