namespace BillingPlatform.Application.DTOs.Requests;

public class GenerateInvoiceRequest
{
    public Guid SubscriptionId { get; set; }
    public Guid TenantId { get; set; }

    // Admin who is triggering invoice generation
    public Guid GeneratedByAdminId { get; set; }
}