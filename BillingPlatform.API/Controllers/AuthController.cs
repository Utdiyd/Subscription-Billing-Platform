using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace BillingPlatform.API.Controllers;

// Auth endpoints are public — no JWT needed to login
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AuthController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    /// <summary>
    /// Admin login — returns JWT token
    /// Use this token in all other requests as: Bearer {token}
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] AdminLoginRequest request)
    {
        try
        {
            var result = await _adminService.LoginAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Register a new admin for a tenant
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] CreateAdminRequest request)
    {
        // try
        // {
            var result = await _adminService.CreateAdminAsync(request);
            return Ok(result);
        // }
        // catch (Exception ex)
        // {
        //     return BadRequest(new { message = ex.Message });
        // }
    }
}