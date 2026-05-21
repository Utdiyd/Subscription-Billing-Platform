using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.Interfaces;
using BillingPlatform.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BillingPlatform.API.Controllers;

public class TenantController : BaseController
{
    private readonly ITenantService _tenantService;
    private readonly IAdminService _adminService;

    public TenantController(ITenantService tenantService , IAdminService adminService)
    {
        _tenantService = tenantService;
        _adminService = adminService;
    }

    /// <summary>
    /// Create a new tenant (business/company)
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateTenant(
        [FromBody] CreateTenantRequest request)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            // var allowedTenantId = Guid.Parse("751F97F5-E7B6-4E7B-AF47-A2A40ABDA02A");
            // var admin_R = GetAdminIdFromToken();
            // var admin_detail = await _adminService.GetAdminByIdAsync(admin_R);

            // var Tenant_Id = GetTenantIdFromToken();
            // if (Tenant_Id != allowedTenantId || admin_detail.Role == AdminRole.Manager ) 
            //     return NotFound(new { message = " Can't able to create by this login" });
            var result = await _tenantService.CreateTenantAsync(request);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
    // ----------------------------------------------------------------------------------------------------------
    /// <summary>
    /// Get the tenant name and then tenant ID to everyone . 
    /// </summary>

    [HttpGet("Tenant-Name-ID")]
    [AllowAnonymous]
    public async Task<IActionResult> GetIdAndName()
    {
        var result = await _tenantService.GetTenantIdNames();
        return Ok(result);
    }
    // ----------------------------------------------------------------------------------------------------------
    /// <summary>
    /// Get Tenant Details
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllTenants()
    {
        // try
        // {
            var userType = User.FindFirst("UserType")?.Value;
            if(userType != "Admin")
                return NotFound(new { message = "Illegal Entry" });
            
            var TenantID = GetTenantIdFromToken();
            var result = await _tenantService.GetTenantByIdAsync(TenantID);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get tenant by ID By Web Profile only
    /// </summary>
    // [HttpGet("{tenantId}")]
    // public async Task<IActionResult> GetTenantById(Guid tenantId)
    // {
    //     // try
    //     // {
    //         var userType = User.FindFirst("UserType")?.Value;
    //         if(userType != "Admin")
    //             return NotFound(new { message = "Illegal Entry" });
            
    //         var allowedTenantId = Guid.Parse("751F97F5-E7B6-4E7B-AF47-A2A40ABDA02A");
    //         var Tenant_Id = GetTenantIdFromToken();
    //         if (Tenant_Id != allowedTenantId)
    //             return NotFound(new { message = " Can't able to see by this login" });
    //         var result = await _tenantService.GetTenantByIdAsync(tenantId);
    //         if (result == null)
    //             return NotFound(new { message = "Tenant not found." });
    //         return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    // }
    
    /// <summary>
    /// Update tenant details
    /// </summary>
    [HttpPut]
    public async Task<IActionResult> UpdateTenant([FromBody] UpdateTenantRequest request)
    {
        // try
        // {
            var userType = User.FindFirst("UserType")?.Value;
            if(userType != "Admin")
                return Unauthorized(new { message = "Illegal Entry" });
            
            var admin_R = GetAdminIdFromToken();
            var admin_detail = await _adminService.GetAdminByIdAsync(admin_R);
            if (admin_detail.Role == AdminRole.Manager)
                return NotFound(new { message = " Can't able to create by this login" });

            var tenantId = GetTenantIdFromToken();
            var result = await _tenantService.UpdateTenantAsync(tenantId, request);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Deactivate a tenant
    /// </summary>
    [HttpPatch("deactivate")]
    public async Task<IActionResult> DeactivateTenant()
    {
        // try
        // {
            var userType = User.FindFirst("UserType")?.Value;
            if(userType != "Admin")
                return NotFound(new { message = "Illegal Entry" });
            
            var admin_R = GetAdminIdFromToken();
            var admin_detail = await _adminService.GetAdminByIdAsync(admin_R);
            if (admin_detail.Role == AdminRole.Manager)
                return NotFound(new { message = " Only manager can able to deactive" });

            var tenantId = GetTenantIdFromToken();
            var result = await _tenantService.DeactivateTenantAsync(tenantId);
            return Ok(new { message = "Tenant deactivated.", success = result });
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Reactivate a tenant
    /// </summary>
    [HttpPatch("{tenantId}/Reactivate")]
    public async Task<IActionResult> ReactivateTenantAsync(Guid tenantId)
    {
        // try
        // {
            var userType = User.FindFirst("UserType")?.Value;
            if(userType != "Admin")
                return NotFound(new { message = "Illegal Entry" });
            
            // var allowedTenantId = Guid.Parse("751F97F5-E7B6-4E7B-AF47-A2A40ABDA02A");
            // var Tenant_Id = GetTenantIdFromToken();
            // if (Tenant_Id != allowedTenantId)
            //     return NotFound(new { message = "You are not authorized to reactivate tenants." });

            var ten_Id = GetTenantIdFromToken();
            if(tenantId != ten_Id)
                return BadRequest(new { message = "Not by this login" });
            var result_view = await _tenantService.GetTenantByIdAsync(tenantId);
            if (result_view == null)
                return NotFound(new { message = "Tenant not found." });
            if (result_view.IsActive)
                return BadRequest(new { message = "Tenant is already active." });
            
            var admin_R = GetAdminIdFromToken();
            var admin_detail = await _adminService.GetAdminByIdAsync(admin_R);
            if (admin_detail.Role == AdminRole.Manager)
                return NotFound(new { message = " Only manager can able to deactive" });

            var result = await _tenantService.ReactivateTenantAsync(tenantId);
            return Ok(new { message = "Tenant reactivated.", success = result });
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    
}