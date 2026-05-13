namespace BillingPlatform.Application.DTOs.Requests;

public class CreateTenantRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Description { get; set; }
}