using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Application.DTOs.Requests;

public class CreateAdminRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public AdminRole Role { get; set; } = AdminRole.Employee;

    // Admin belongs to a tenant
    public Guid TenantId { get; set; }
}