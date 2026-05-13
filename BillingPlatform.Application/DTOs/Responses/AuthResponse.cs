namespace BillingPlatform.Application.DTOs.Responses;

// Returned after successful login
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string AdminName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public DateTime ExpiresAt { get; set; }
}