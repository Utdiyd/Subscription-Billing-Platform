using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace BillingPlatform.API.Controllers;

public class SubscriptionController : BaseController
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IPlanService _planService;
    private readonly ICustomerService _customerService;
    private readonly IInvoiceService _invoiceService;


    public SubscriptionController(ISubscriptionService subscriptionService , IPlanService planService , ICustomerService customerService , IInvoiceService invoiceService )
    {
        _subscriptionService = subscriptionService; 
        _planService = planService;     
        _customerService = customerService; 
        _invoiceService = invoiceService;
    }

    /// <summary>
    /// Create a new subscription for a customer
    /// PlanName, PlanPrice, Currency auto-fetched from Plan
    /// AutoRenewCycleCount is required when IsAutoRenew is true
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "CustomerOnly")]
    public async Task<IActionResult> CreateSubscription(
        [FromBody] CreateSubscriptionRequest request)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Customer")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            // Validate request
            if (request == null)
                return BadRequest(new { message = "Request body is required." });

            // Get customer ID from token
            var customerIdFromToken = User.FindFirst("Customer_Id")?.Value;
            if (customerIdFromToken == null || !Guid.TryParse(customerIdFromToken, out Guid tokenCustomerId))
                return BadRequest(new { message = "Invalid customer token." });
            var custom_is = GetCustomerIdFromToken();
            
            // Override CustomerId with token ID for security
            //request.CustomerId = tokenCustomerId;
            
            Guid tenantId = GetTenantIdFromToken();
            Guid adminId = Guid.Parse("4a49c39e-ddd2-49e1-bf29-2391d285226e");// No admin for customer-created subscription

            var plan = await _planService.GetPlanByIdAsync(request.PlanId);
            var customer = await _customerService.GetCustomerByIdAsync(custom_is);

            if (plan == null )
                return NotFound(new { message = "PLan not found." });
            if (tenantId != plan.TenantId)
                return NotFound(new { message = "Plan not belongs to this tenant " });
            
            if (customer == null )
                return NotFound(new { message = "Customer not found." });
            if (tenantId != customer.TenantId)
                return NotFound(new { message = "Customer not belongs to this tenant " });
            
            var result = await _subscriptionService.CreateSubscriptionAsync(request, adminId , tenantId , custom_is);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get subscription by ID
    /// </summary>
    [HttpGet("{subscriptionId}")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> GetSubscriptionById(Guid subscriptionId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            var TenantId = GetTenantIdFromToken();
            var result = await _subscriptionService
                .GetSubscriptionByIdAsync(subscriptionId);
            if (result == null)
                return NotFound(new { message = "Subscription not found." });
            if (result.TenantId != TenantId)
                return NotFound(new { message = "Subscription not found." });
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get all subscriptions for a customer
    /// </summary>
    [HttpGet("customer/{customerId}")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var result = await _subscriptionService
                .GetSubscriptionsByCustomerAsync(customerId);
            if (result == null || !result.Any())
                return NotFound(new { message = "Subscription not found." });
            var filteredSub = result.Where(x => x.TenantId == tenantId).ToList();
            if (!filteredSub.Any())
                return Unauthorized(new { message = "No Subscriptions access for this tenant." });
            return Ok(filteredSub);

        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get all subscriptions for the logged-in tenant
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> GetByTenant()
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var result = await _subscriptionService
                .GetSubscriptionsByTenantAsync(tenantId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Cancel a subscription — writes CustomerPlanAudit
    /// </summary>
    [HttpPatch("{subscriptionId}/cancel")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> Cancel(Guid subscriptionId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var sub_det = await _subscriptionService
                .GetSubscriptionByIdAsync(subscriptionId);
            if (sub_det == null)
                return NotFound(new { message = "Subscription not found." });
            if (sub_det.TenantId != tenantId)
                return NotFound(new { message = "Subscription not found." });

            var adminId = GetAdminIdFromToken();
            var result = await _subscriptionService
                .CancelSubscriptionAsync(subscriptionId, adminId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Suspend a subscription — writes CustomerPlanAudit
    /// </summary>
    [HttpPatch("{subscriptionId}/suspend")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> Suspend(Guid subscriptionId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var sub_det = await _subscriptionService
                .GetSubscriptionByIdAsync(subscriptionId);
            if (sub_det == null)
                return NotFound(new { message = "Subscription not found." });
            if (sub_det.TenantId != tenantId)
                return NotFound(new { message = "Subscription not found." });
            var adminId = GetAdminIdFromToken();
            var result = await _subscriptionService
                .SuspendSubscriptionAsync(subscriptionId, adminId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Reactivate a suspended subscription — writes CustomerPlanAudit
    /// </summary>
    [HttpPatch("{subscriptionId}/reactivate")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> Reactivate(Guid subscriptionId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var sub_det = await _subscriptionService
                .GetSubscriptionByIdAsync(subscriptionId);
            if (sub_det == null)
                return NotFound(new { message = "Subscription not found." });
            if (sub_det.TenantId != tenantId)
                return NotFound(new { message = "Subscription not found." });

            var adminId = GetAdminIdFromToken();
            var result = await _subscriptionService
                .ReactivateSubscriptionAsync(subscriptionId, adminId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Change plan (upgrade or downgrade) — writes CustomerPlanAudit
    /// </summary>
    [HttpPatch("{subscriptionId}/change-plan/{newPlanId}")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> ChangePlan(
        Guid subscriptionId, Guid newPlanId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var sub_det = await _subscriptionService
                .GetSubscriptionByIdAsync(subscriptionId);
            if (sub_det == null)
                return NotFound(new { message = "Subscription not found." });
            if (sub_det.TenantId != tenantId)
                return NotFound(new { message = "Subscription not found." });

            var adminId = GetAdminIdFromToken();
            var result = await _subscriptionService
                .ChangePlanAsync(subscriptionId, newPlanId, adminId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
}