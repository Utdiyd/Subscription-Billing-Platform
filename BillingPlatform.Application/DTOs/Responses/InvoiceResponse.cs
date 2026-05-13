namespace BillingPlatform.Application.DTOs.Responses;

public class InvoiceResponse
{
    public Guid Invoice_Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime BillingStartDate { get; set; }
    public DateTime BillingEndDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime GeneratedDate { get; set; }
    public string? Description { get; set; }
    public DateTime? PaidDate { get; set; }

    // Related info
    public Guid SubscriptionId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
}