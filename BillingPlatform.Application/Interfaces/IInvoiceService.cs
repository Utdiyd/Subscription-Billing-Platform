using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;

namespace BillingPlatform.Application.Interfaces;

public interface IInvoiceService
{
    // Idempotent — will not generate duplicate invoice for same period
    Task<InvoiceResponse> GenerateInvoiceAsync(GenerateInvoiceRequest request);

    Task<InvoiceResponse?> GetInvoiceByIdAsync(Guid invoiceId);
    Task<InvoiceResponse?> GetInvoiceByNumberAsync(string invoiceNumber);
    Task<IEnumerable<InvoiceResponse>> GetInvoicesByCustomerAsync(Guid customerId);
    Task<IEnumerable<InvoiceResponse>> GetInvoicesBySubscriptionAsync(
        Guid subscriptionId);

    // Records payment and moves invoice status to Paid
    // Writes InvoiceAudit row
    Task<PaymentResponse> RecordPaymentAsync(RecordPaymentRequest request , Guid tenant_id);
}