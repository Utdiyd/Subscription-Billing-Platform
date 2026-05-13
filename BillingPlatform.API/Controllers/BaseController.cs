using BillingPlatform.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BillingPlatform.API.Controllers;

// All controllers inherit from this
// [Authorize] here means every endpoint in every controller
// requires a valid JWT token by default
[ApiController]
[Authorize]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    // Helper — read TenantId from JWT token claims
    // Every request carries TenantId in the token
    // Controllers use this to enforce tenant isolation
    protected Guid GetTenantIdFromToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "TenantId");
        if (claim == null)
            throw new Exception("TenantId not found in token.");
        return Guid.Parse(claim.Value);
    }

    // Helper — read AdminId from JWT token claims
    protected Guid GetAdminIdFromToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "AdminId");
        if (claim == null)
            throw new Exception("AdminId not found in token.");
        return Guid.Parse(claim.Value);
    }

    protected Guid GetCustomerIdFromToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "Customer_Id");
        if (claim == null)
            throw new Exception("AdminId not found in token.");
        return Guid.Parse(claim.Value);
    }

    // Helper — read AdminRole from JWT token claims
    protected AdminRole GetAdminRoleFromToken()
    {
        var claim = User.Claims.FirstOrDefault(c => c.Type == "Role");
        if (claim == null)
            throw new Exception("Role not found in token.");
        return Enum.Parse<AdminRole>(claim.Value);
    }
}