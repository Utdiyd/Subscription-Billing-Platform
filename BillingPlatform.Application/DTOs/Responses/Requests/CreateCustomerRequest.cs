namespace BillingPlatform.Application.DTOs.Requests;

public class CreateCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    // Company is optional — service will auto-fetch from Tenant.Name
    // if not provided by client
    //public string? Company { get; set; }

    //public Guid TenantId { get; set; }
}