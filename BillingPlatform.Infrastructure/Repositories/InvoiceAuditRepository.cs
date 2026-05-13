using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class InvoiceAuditRepository
    : GenericRepository<InvoiceAudit>, IInvoiceAuditRepository
{
    public InvoiceAuditRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<InvoiceAudit>> GetByInvoiceAsync(Guid invoiceId)
    {
        return await _context.InvoiceAudits
            .Include(ia => ia.ChangedByAdmin)
            .Where(ia => ia.InvoiceId == invoiceId)
            .OrderByDescending(ia => ia.AuditAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<InvoiceAudit>> GetByDateAsync(DateTime date)
    {
        return await _context.InvoiceAudits
            .Where(ia => ia.AuditAt.Date == date.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<InvoiceAudit>> GetByDateRangeAsync(
        DateTime fromDate, DateTime toDate)
    {
        return await _context.InvoiceAudits
            .Where(ia => ia.AuditAt >= fromDate && ia.AuditAt <= toDate)
            .OrderByDescending(ia => ia.AuditAt)
            .ToListAsync();
    }
}