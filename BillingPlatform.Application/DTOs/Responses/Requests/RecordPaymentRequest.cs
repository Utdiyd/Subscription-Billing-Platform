namespace BillingPlatform.Application.DTOs.Requests;

public class RecordPaymentRequest
{
    public Guid InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;

    // Admin who recorded the payment — for InvoiceAudit log
    //public Guid RecordedByAdminId { get; set; }
}