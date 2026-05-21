namespace BillingPlatform.Application.DTOs.Responses;

public class GetTenantIdNameDTO
{
    public Guid Tenant_Id { get; set; }
    public string Name { get; set; } = string.Empty;
}