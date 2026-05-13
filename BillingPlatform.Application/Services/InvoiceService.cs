using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;
using BillingPlatform.Application.Interfaces;
using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;

namespace BillingPlatform.Application.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IInvoiceAuditRepository _invoiceAuditRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly ICustomerPlanAuditRepository _customerPlanAuditRepository;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        ISubscriptionRepository subscriptionRepository,
        IPaymentRepository paymentRepository,
        IInvoiceAuditRepository invoiceAuditRepository,
        ICustomerRepository customerRepository,
        ICustomerPlanAuditRepository customerPlanAuditRepository)
    {
        _invoiceRepository = invoiceRepository;
        _subscriptionRepository = subscriptionRepository;
        _paymentRepository = paymentRepository;
        _invoiceAuditRepository = invoiceAuditRepository;
        _customerRepository = customerRepository;
        _customerPlanAuditRepository = customerPlanAuditRepository;
    }

    public async Task<InvoiceResponse> GenerateInvoiceAsync(
        GenerateInvoiceRequest request)
    {
        var sub = await _subscriptionRepository.GetByIdAsync(request.SubscriptionId);
        if (sub == null)
            throw new Exception("Subscription not found.");

        if (sub.Status != SubscriptionStatus.Active)
            throw new Exception("Invoice can only be generated for active subscriptions.");

        // IDEMPOTENCY CHECK — prevent duplicate invoice for same billing period
        var exists = await _invoiceRepository.InvoiceExistsForPeriodAsync(
            sub.Subscription_Id, sub.PlanStartDate, sub.PlanEndDate);
        if (exists)
            throw new Exception(
                "Invoice already exists for this subscription and billing period.");

        // Generate unique invoice number: INV-YYYYMMDD-GUID(first 8 chars)
        var invoiceNumber =
            $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        var invoice = new Invoice
        {
            Invoice_Id = Guid.NewGuid(),
            InvoiceNumber = invoiceNumber,
            BillingStartDate = sub.PlanStartDate,
            BillingEndDate = sub.PlanEndDate,
            // Use snapshot PlanPrice — not current plan price
            // This ensures invoice is accurate even if plan changed
            TotalAmount = sub.PlanPrice,
            Currency = sub.Currency,
            Status = InvoiceStatus.Generated,
            GeneratedDate = DateTime.UtcNow,
            Description = $"Invoice for {sub.PlanName} " +
                          $"({sub.PlanStartDate:dd MMM yyyy} - {sub.PlanEndDate:dd MMM yyyy})",
            SubscriptionId = sub.Subscription_Id,
            PlanId = sub.PlanId,
            CustomerId = sub.CustomerId,
            TenantId = request.TenantId,
            CreatedAt = DateTime.UtcNow
        };

        await _invoiceRepository.AddAsync(invoice);

        // Write InvoiceAudit — log invoice generation
        await _invoiceAuditRepository.AddAsync(new InvoiceAudit
        {
            InvoiceAuditId = Guid.NewGuid(),
            Action = Invoice_Audit_Action.Generated,
            AuditAt = DateTime.UtcNow,
            InvoiceNumber = invoice.InvoiceNumber,
            ChangedColumn = "Created",
            OldStatus = InvoiceStatus.Draft.ToString(),
            NewStatus = InvoiceStatus.Generated.ToString(),
            InvoiceId = invoice.Invoice_Id,
            ChangedByAdminId = request.GeneratedByAdminId,
            TenantId = request.TenantId,
            CustomerId = sub.CustomerId
        });

        // Write CustomerPlanAudit for every invoice generation with period details
        await _customerPlanAuditRepository.AddAsync(new CustomerPlanAudit
        {
            CustomerPlanId = Guid.NewGuid(),
            ChangedColumn = "InvoicePeriod",
            Action = Customer_Plan_Audit_Action.Extend,
            OldValue = string.Empty,
            NewValue = $"{sub.PlanStartDate:yyyy-MM-dd} to {sub.PlanEndDate:yyyy-MM-dd}",
            ChangedAt = DateTime.UtcNow,
            CustomerId = sub.CustomerId,
            ChangedByAdminId = request.GeneratedByAdminId,
            SubscriptionId = sub.Subscription_Id,
            TenantId = request.TenantId
        });

        var customer = await _customerRepository.GetByIdAsync(sub.CustomerId);
        return MapToResponse(invoice, sub.PlanName ?? string.Empty,
            customer?.Name ?? string.Empty);
    }

    public async Task<InvoiceResponse?> GetInvoiceByIdAsync(Guid invoiceId)
    {
        var invoice = await _invoiceRepository.GetByInvoiceIdAsync(invoiceId);
        if (invoice == null) return null;

        var sub = await _subscriptionRepository.GetByIdAsync(invoice.SubscriptionId);
        var customer = await _customerRepository.GetByIdAsync(invoice.CustomerId);
        return MapToResponse(invoice,
            sub?.PlanName ?? string.Empty,
            customer?.Name ?? string.Empty);
    }

    public async Task<InvoiceResponse?> GetInvoiceByNumberAsync(string invoiceNumber)
    {
        var invoice = await _invoiceRepository.GetByInvoiceNumberAsync(invoiceNumber);
        if (invoice == null) return null;

        var sub = await _subscriptionRepository.GetByIdAsync(invoice.SubscriptionId);
        var customer = await _customerRepository.GetByIdAsync(invoice.CustomerId);
        return MapToResponse(invoice,
            sub?.PlanName ?? string.Empty,
            customer?.Name ?? string.Empty);
    }

    public async Task<IEnumerable<InvoiceResponse>> GetInvoicesByCustomerAsync(
        Guid customerId)
    { 
        var invoices = await _invoiceRepository.GetByCustomerAsync(customerId);
        var customer = await _customerRepository.GetByIdAsync(customerId);

        return invoices.Select(i => MapToResponse(
            i,
            i.Plan?.Name ?? string.Empty,
            customer?.Name ?? string.Empty));
    }

    public async Task<IEnumerable<InvoiceResponse>> GetInvoicesBySubscriptionAsync(
        Guid subscriptionId)
    {
        var invoices = await _invoiceRepository.GetBySubscriptionAsync(subscriptionId);
        var sub = await _subscriptionRepository.GetByIdAsync(subscriptionId);

        return invoices.Select(i => MapToResponse(
            i,
            sub?.PlanName ?? string.Empty,
            i.Customer?.Name ?? string.Empty));
    }

    public async Task<PaymentResponse> RecordPaymentAsync(RecordPaymentRequest request ,Guid tenant_Id)
    {
        var invoice = await _invoiceRepository.GetByInvoiceIdAsync(request.InvoiceId);
        if (invoice == null)
            throw new Exception("Invoice not found.");

        if (invoice.Status == InvoiceStatus.Paid)
            throw new Exception("Invoice is already paid.");

        if (invoice.Status == InvoiceStatus.Draft)
            throw new Exception(
                "Cannot pay a draft invoice. Generate it first.");

        // PAYMENT VALIDATION: Get subscription and validate payment amount
        var subscription = await _subscriptionRepository.GetByIdAsync(invoice.SubscriptionId);
        if (subscription == null)
            throw new Exception("Subscription not found for this invoice.");

        // Only valid amount can be entered — must match the subscription's total amount
        if (request.Amount != subscription.PlanPrice)
            throw new Exception(
                $"Invalid payment amount. Expected {subscription.PlanPrice} {subscription.Currency}, but received {request.Amount}.");

        var payment = new Payment
        {
            PaymentId = Guid.NewGuid(),
            Amount = request.Amount,
            PaymentDate = DateTime.UtcNow,
            PaymentMethod = request.PaymentMethod,
            InvoiceId = request.InvoiceId,
            CreatedAt = DateTime.UtcNow
        };

        await _paymentRepository.AddAsync(payment);

        // Move invoice status to Paid
        invoice.Status = InvoiceStatus.Paid;
        invoice.PaidDate = DateTime.UtcNow;
        await _invoiceRepository.UpdateAsync(invoice);

        // Write InvoiceAudit — log payment
        await _invoiceAuditRepository.AddAsync(new InvoiceAudit
        {
            InvoiceAuditId = Guid.NewGuid(),
            Action = Invoice_Audit_Action.Paid,
            AuditAt = DateTime.UtcNow,
            InvoiceNumber = invoice.InvoiceNumber,
            ChangedColumn = "Status",
            OldStatus = InvoiceStatus.Generated.ToString(),
            NewStatus = InvoiceStatus.Paid.ToString(),
            InvoiceId = invoice.Invoice_Id,
            ChangedByAdminId = tenant_Id,
            TenantId = invoice.TenantId,
            CustomerId = invoice.CustomerId
        });

        return new PaymentResponse
        {
            PaymentId = payment.PaymentId,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            PaymentMethod = payment.PaymentMethod,
            InvoiceId = payment.InvoiceId,
            InvoiceNumber = invoice.InvoiceNumber,
            CreatedAt = payment.CreatedAt
        };
    }

    private InvoiceResponse MapToResponse(
        Invoice invoice, string planName, string customerName) => new InvoiceResponse
    {
        Invoice_Id = invoice.Invoice_Id,
        InvoiceNumber = invoice.InvoiceNumber,
        BillingStartDate = invoice.BillingStartDate,
        BillingEndDate = invoice.BillingEndDate,
        TotalAmount = invoice.TotalAmount,
        Currency = invoice.Currency,
        Status = invoice.Status?.ToString() ?? "Unknown",
        GeneratedDate = invoice.GeneratedDate,
        Description = invoice.Description,
        PaidDate = invoice.PaidDate,
        SubscriptionId = invoice.SubscriptionId,
        PlanName = planName,
        CustomerName = customerName,
        TenantId = invoice.TenantId,
        CreatedAt = invoice.CreatedAt
    };
}