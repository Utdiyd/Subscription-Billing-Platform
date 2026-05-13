namespace BillingPlatform.Application.DTOs.Responses;

public class CustomerResponse
{
    public Guid Customer_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;

    // Auto-populated from Tenant.Name in service layer
    public string? Company { get; set; }

    public Guid TenantId { get; set; }
    public DateTime JoinedAt { get; set; }
}