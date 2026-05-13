using BillingPlatform.Domain.Entities;

namespace BillingPlatform.Domain.Interfaces;

public interface IInvoiceRepository : IGenericRepository<Invoice>
{
    Task<IEnumerable<Invoice>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<Invoice>> GetBySubscriptionAsync(Guid subscriptionId);
    Task<bool> InvoiceExistsForPeriodAsync(Guid subscriptionId, DateTime start, DateTime end);
    Task<Invoice?> GetByInvoiceIdAsync(Guid invoiceId);
    Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber);
}