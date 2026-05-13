namespace BillingPlatform.Application.DTOs.Responses;

public class PlanResponse
{
    public Guid Plan_Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int Plan_Duration { get; set; }
    public string DurationLabel { get; set; } = string.Empty; // "1 Month", "3 Months" etc.
    public bool IsTrial { get; set; }
    public int TrialDays { get; set; }
    public string Is_Active { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
}