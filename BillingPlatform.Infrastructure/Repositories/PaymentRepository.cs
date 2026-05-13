using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context)
    {
    }

    // Get all payments for a specific invoice
    // An invoice could have multiple partial payments in future
    public async Task<IEnumerable<Payment>> GetByInvoiceAsync(Guid invoiceId)
    {
        return await _context.Payments
            .Where(p => p.InvoiceId == invoiceId)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();
    }
}