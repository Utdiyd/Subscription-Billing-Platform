namespace BillingPlatform.Application.DTOs.Requests;

public class UpdateCustomerRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Contact { get; set; }
    public string? Password { get; set; }
}