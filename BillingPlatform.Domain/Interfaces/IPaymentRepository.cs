using BillingPlatform.Domain.Entities;
 
namespace BillingPlatform.Domain.Interfaces;
 
public interface IPaymentRepository : IGenericRepository<Payment>
{
    Task<IEnumerable<Payment>> GetByInvoiceAsync(Guid invoiceId);
}