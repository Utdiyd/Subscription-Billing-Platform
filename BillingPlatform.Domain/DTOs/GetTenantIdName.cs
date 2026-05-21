namespace BillingPlatform.Domain.DTOs;

public class GetTenantIdName
{
    public Guid Tenant_Id { get; set; }
    public string Name { get; set; } = string.Empty;
}