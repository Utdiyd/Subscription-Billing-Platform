namespace BillingPlatform.Domain.Entities;

public class Payment
{
    public Guid PaymentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public Guid InvoiceId { get; set; }

    // Navigation property
    public Invoice Invoice { get; set; } = null!;
}