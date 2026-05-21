using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BillingPlatform.API.Controllers;

public class InvoiceController : BaseController
{
    private readonly IInvoiceService _invoiceService;

    public InvoiceController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    /// <summary>
    /// Generate invoice for a subscription
    /// Idempotent — will not create duplicate for same billing period
    /// </summary>
    [HttpPost("generate")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GenerateInvoice(
        [FromBody] GenerateInvoiceRequest request)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            request.TenantId = GetTenantIdFromToken();
            request.GeneratedByAdminId = GetAdminIdFromToken();
            var result = await _invoiceService.GenerateInvoiceAsync(request);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get invoice by ID
    /// </summary>
    [HttpGet("{invoiceId}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetInvoiceById(Guid invoiceId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken(); 
            var result = await _invoiceService.GetInvoiceByIdAsync(invoiceId);
            if (result == null)
                return NotFound(new { message = "Invoice not found." });
            if (tenantId != result.TenantId)
                return NotFound(new { message = "Invoice Can't able to see by this login" });
            return Ok(result);
        //}
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get invoice by invoice number e.g. INV-20250428-ABC12345
    /// </summary>
    [HttpGet("number/{invoiceNumber}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetInvoiceByNumber(string invoiceNumber)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken(); 
            var result = await _invoiceService.GetInvoiceByNumberAsync(invoiceNumber);
            if (result == null)
                return NotFound(new { message = "Invoice not found." });
            if (tenantId != result.TenantId)
                return NotFound(new { message = "Invoice Can't able to see by this login" });
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get all invoices for a customer — billing history
    /// </summary>
    [HttpGet("customer/{customerId}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var result = await _invoiceService.GetInvoicesByCustomerAsync(customerId);
            if (result == null || !result.Any())
                return NotFound(new { message = "Invoice not found." });
            // Filter only allowed tenant invoices
            var filteredInvoices = result.Where(x => x.TenantId == tenantId).ToList();
            if (!filteredInvoices.Any())
                return NotFound(new { message = "No invoices access for this tenant." });
            return Ok(filteredInvoices);
        //}
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get all invoices for a subscription
    /// </summary>
    [HttpGet("subscription/{subscriptionId}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetBySubscription(Guid subscriptionId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var result = await _invoiceService
                .GetInvoicesBySubscriptionAsync(subscriptionId);
            if (result == null || !result.Any())
                return NotFound(new { message = "Invoice not found." });
            // Filter only allowed tenant invoices
            var filteredInvoices = result.Where(x => x.TenantId == tenantId).ToList();
            if (!filteredInvoices.Any())
                return NotFound(new { message = "No invoices access for this tenant." });
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Record payment for an invoice — moves status to Paid
    /// Writes InvoiceAudit log
    /// </summary>
    [HttpPost("payment")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> RecordPayment(
        [FromBody] RecordPaymentRequest request)
    {
        // try
        // // {
        //     var userType = User.FindFirst("UserType")?.Value;
        //     if(userType != "Admin")
        //         return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var result_view = await _invoiceService.GetInvoiceByIdAsync(request.InvoiceId);
            if (result_view == null)
                return NotFound(new { message = "Invoice not found." });
            if (tenantId != result_view.TenantId)
                return NotFound(new { message = "Invoice Can't able to see by this login" });
            tenantId = GetAdminIdFromToken();
            var result = await _invoiceService.RecordPaymentAsync(request , tenantId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
}