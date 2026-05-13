using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Domain.Entities;

public class Admin
{
    public Guid Admin_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public AdminRole Role { get; set; } = AdminRole.Employee;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public Guid TenantId { get; set; }

    // Navigation properties
    public Tenant Tenant { get; set; } = null!;
    public ICollection<Plan> CreatedPlans { get; set; } = new List<Plan>();
    public ICollection<PlanAudit> PlanAudits { get; set; } = new List<PlanAudit>();
    public ICollection<CustomerPlanAudit> CustomerPlanAudits { get; set; } = new List<CustomerPlanAudit>();
    public ICollection<InvoiceAudit> InvoiceAudits { get; set; } = new List<InvoiceAudit>();
}