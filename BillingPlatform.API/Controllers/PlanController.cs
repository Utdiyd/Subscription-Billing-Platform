using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace BillingPlatform.API.Controllers;

public class PlanController : BaseController
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    /// <summary>
    /// Create a new subscription plan
    /// AdminId and TenantId auto-read from JWT token
    /// Only Admin role can create plans
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> CreatePlan([FromBody] CreatePlanRequest request)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            // Enforce tenant isolation — use TenantId from token
            var TenantId = GetTenantIdFromToken();
            var AdminId = GetAdminIdFromToken();
            var adminRole = GetAdminRoleFromToken();

            var result = await _planService.CreatePlanAsync(request , TenantId , AdminId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get all plans for the logged-in admin's tenant
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPlans()
    {
        // try
        // {
            var tenantId = GetTenantIdFromToken();
            var result = await _planService.GetPlansByTenantAsync(tenantId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get only active plans — used when creating a subscription
    /// </summary>
    [HttpGet("active")]
    public async Task<IActionResult> GetActivePlans()
    {
        // try
        // {
            var tenantId = GetTenantIdFromToken();
            var result = await _planService.GetActivePlansByTenantAsync(tenantId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Get plan by ID
    /// </summary>
    [HttpGet("{planId}")]
    public async Task<IActionResult> GetPlanById(Guid planId)
    {
        // try
        // {
            var tenantId = GetTenantIdFromToken(); 
            var result = await _planService.GetPlanByIdAsync(planId);
            if (result == null)
                return NotFound(new { message = "Plan not found." });
            if (tenantId != result.TenantId)
                return NotFound(new { message = "Plan Can't able to see by this login" });
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Update plan — does NOT affect existing subscriptions
    /// </summary>
    [HttpPut("{planId}")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> UpdatePlan(
        Guid planId, [FromBody] UpdatePlanRequest request)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken(); 
            var result_check = await _planService.GetPlanByIdAsync(planId);
            if (result_check == null)
                return NotFound(new { message = "Plan not found." });
            if (tenantId != result_check.TenantId)
                return NotFound(new { message = "Plan Can't able to Change by this login" });
            var adminId = GetAdminIdFromToken();
            var result = await _planService.UpdatePlanAsync(planId, request, adminId);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Retire a plan — soft deactivate, existing subscriptions unaffected
    /// Only Admin role can delete/retire plans
    /// </summary>
    [HttpPatch("{planId}/delete")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> RetirePlan(Guid planId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var adminId = GetAdminIdFromToken();

            var result_check = await _planService.GetPlanByIdAsync(planId);
            if (result_check == null)
                return NotFound(new { message = "Plan not found." });
            if (tenantId != result_check.TenantId)
                return NotFound(new { message = "Plan Can't able to delete by this login" });
            
            var result = await _planService.RetirePlanAsync(planId, adminId);
            return Ok(new { message = "Plan retired successfully.", success = result });
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }

    /// <summary>
    /// Reactivate a plan — restore a retired plan
    /// Only Admin role can reactivate plans
    /// </summary>
    [HttpPatch("{planId}/Reactive")]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> ReActivePlan(Guid planId)
    {
        // try
        // {
            // var userType = User.FindFirst("UserType")?.Value;
            // if(userType != "Admin")
            //     return NotFound(new { message = "Illegal Entry" });
            
            var tenantId = GetTenantIdFromToken();
            var adminId = GetAdminIdFromToken();

            var result_check = await _planService.GetPlanByIdAsync(planId);
            if (result_check == null)
                return NotFound(new { message = "Plan not found." });
            if (tenantId != result_check.TenantId)
                return NotFound(new { message = "Plan Can't able to delete by this login" });
            
            var result = await _planService.ReActivePlanAsync(planId, adminId);
            return Ok(new { message = "Plan Re-Actived successfully.", success = result });
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
}