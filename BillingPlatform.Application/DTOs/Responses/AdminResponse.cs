using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Application.DTOs.Responses;

// Never include PasswordHash in response
public class AdminResponse
{
    public Guid Admin_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public AdminRole Role {get; set;}
}