using BillingPlatform.Domain.Entities;
 
namespace BillingPlatform.Domain.Interfaces;
 
public interface IInvoiceAuditRepository : IGenericRepository<InvoiceAudit>
{
    Task<IEnumerable<InvoiceAudit>> GetByInvoiceAsync(Guid invoiceId);
    Task<IEnumerable<InvoiceAudit>> GetByDateAsync(DateTime date); 
    Task<IEnumerable<InvoiceAudit>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);}