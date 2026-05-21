using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace BillingPlatform.API.Controllers;

public class CustomerController : BaseController
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // ------------------------------------
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] CustomerLoginRequest request)
    {
        try
        {
            var result = await _customerService.LoginAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    // Register new customer
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] CustomerRegistrationRequest request)
    {
        // try
        // {
            var result = await _customerService.RegisterAsync(request);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
    // ---------------------------------

    /// <summary>
    /// Create a new customer
    /// Company auto-populated from Tenant.Name if not provided
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreateCustomer(
        [FromBody] CreateCustomerRequest request)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return Unauthorized(new { message = "Illegal Entry" });
            // TenantId from token — tenant isolation enforced
            var TenantId = GetTenantIdFromToken();
            var result = await _customerService.CreateCustomerAsync(request , TenantId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get all customers for the logged-in admin's tenant
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetCustomers()
    {
        // try
        // // {
        //     var userType = User.FindFirst("UserType")?.Value;
        //     if(userType != "Admin")
        //         return Forbid(/*new { message = "Illegal Entry" }*/);
            var tenantId = GetTenantIdFromToken();
            var result = await _customerService.GetCustomersByTenantAsync(tenantId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get customer by ID
    /// </summary>
    [HttpGet("{customerId}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetCustomerById(Guid customerId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            var tenantId = GetTenantIdFromToken(); // change by vel
            var result = await _customerService.GetCustomerByIdAsync(customerId);
            if (result == null )
                return NotFound(new { message = "Customer not found." });
            if (tenantId != result.TenantId)
                return NotFound(new { message = "Customer not found " });
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Update customer — customer can update their own profile, admin can update any customer
    /// </summary>
    [HttpPut("{customerId}")]
        public async Task<IActionResult> UpdateCustomer(
        Guid customerId, [FromBody] UpdateCustomerRequest request)
    {
        // try
        // {
            var userType = User.FindFirst("UserType")?.Value;
            var tenantId = GetTenantIdFromToken();
            
            if (userType == "Customer")
            {
                // Customer can only update their own profile
                var customerIdFromToken = GetCustomerIdFromToken();
                //if (customerIdFromToken == null )
                //  return BadRequest(new { message = "Invalid customer token." });
                
                if (customerIdFromToken != customerId)
                    return NotFound(new { message = "You can only update your own profile." });
                var adminId_cust =Guid.Parse("4a49c39e-ddd2-49e1-bf29-2391d285226e");
                
                var result = await _customerService.UpdateCustomerAsync(
                    customerId, request, adminId_cust);
                return Ok(result);
            }
            else if (userType == "Admin")
            {
                // Admin can update any customer
                var adminId = GetAdminIdFromToken();
                var result_view = await _customerService.GetCustomerByIdAsync(customerId);
                if (result_view == null)
                    return NotFound(new { message = "Customer not found." });
                if (tenantId != result_view.TenantId)
                    return NotFound(new { message = "Customer not found " });
                var result = await _customerService.UpdateCustomerAsync(
                    customerId, request, adminId);
                return Ok(result);
            }
            else
            {
                return NotFound(new { message = "Illegal Entry" });
            }
        //}
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Deactivate a customer — soft delete, does not affect existing subscriptions/invoices
    /// </summary>
    [HttpPatch("{customerId}/deactivate")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeactivateCustomer(Guid customerId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var adminId = GetAdminIdFromToken();
            var tenantId = GetTenantIdFromToken();
            var result_check = await _customerService.GetCustomerByIdAsync(customerId);
            if (result_check == null)
                return NotFound(new { message = "Customer not found." });
            if (tenantId != result_check.TenantId)
                return NotFound(new { message = "Customer does not belong to this tenant." });
            var result = await _customerService.DeactivateCustomerAsync(
                customerId, adminId, tenantId);
            return Ok(new { message = "Customer deactivated successfully.", data = result });
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Reactivate a customer
    /// </summary>
    [HttpPatch("{customerId}/reactivate")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ReactivateCustomer(Guid customerId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var adminId = GetAdminIdFromToken();
            var tenantId = GetTenantIdFromToken();
            var result_check = await _customerService.GetCustomerByIdAsync(customerId);
            if (result_check == null)
                return NotFound(new { message = "Customer not found." });
            if (tenantId != result_check.TenantId)
                return NotFound(new { message = "Customer does not belong to this tenant." });
            var result = await _customerService.ReactivateCustomerAsync(
                customerId, adminId, tenantId);
            return Ok(new { message = "Customer reactivated successfully.", data = result });
        //}
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
}