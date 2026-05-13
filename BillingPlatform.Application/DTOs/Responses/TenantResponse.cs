namespace BillingPlatform.Application.DTOs.Responses;

public class TenantResponse
{
    public Guid Tenant_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}