using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingPlatform.Infrastructure.Repositories;

public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(AppDbContext context) : base(context)
    {
    }

    // All invoices for a customer — for billing history page
    public async Task<IEnumerable<Invoice>> GetByCustomerAsync(Guid customerId)
    {
        return await _context.Invoices
            .Include(i => i.Plan)
            .Include(i => i.Subscription)
            .Where(i => i.CustomerId == customerId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    // All invoices for a specific subscription
    public async Task<IEnumerable<Invoice>> GetBySubscriptionAsync(Guid subscriptionId)
    {
        return await _context.Invoices
            .Where(i => i.SubscriptionId == subscriptionId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    // IDEMPOTENCY CHECK — most critical method in the billing system
    // Before generating an invoice, check if one already exists
    // for this subscription in the same billing period
    // This prevents duplicate invoices for the same period
    public async Task<bool> InvoiceExistsForPeriodAsync(
        Guid subscriptionId, DateTime start, DateTime end)
    {
        return await _context.Invoices
            .AnyAsync(i =>
                i.SubscriptionId == subscriptionId &&
                i.BillingStartDate == start &&
                i.BillingEndDate == end);
    }

    // Fetch single invoice by its ID
    public async Task<Invoice?> GetByInvoiceIdAsync(Guid invoiceId)
    {
        return await _context.Invoices
            .Include(i => i.Payments)
            .Include(i => i.InvoiceAudits)
            .FirstOrDefaultAsync(i => i.Invoice_Id == invoiceId);
    }

    // Fetch invoice by its human-readable number like INV-2025-0001
    public async Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber)
    {
        return await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.Plan)
            .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
    }
}