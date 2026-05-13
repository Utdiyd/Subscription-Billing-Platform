namespace BillingPlatform.Application.DTOs.Requests;

public class UpdateTenantRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Description { get; set; }
}
