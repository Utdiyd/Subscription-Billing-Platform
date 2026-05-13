namespace BillingPlatform.Application.DTOs.Requests;

public class CreatePlanRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "INR";

    // Number of months — flexible duration (1, 2, 3, 6, 12 etc.)
    public int Plan_Duration { get; set; }

    public bool IsTrial { get; set; } = false;
    public int TrialDays { get; set; } = 0;
    public string? Description { get; set; }

    //public Guid TenantId { get; set; }
    //public Guid AdminId { get; set; }
}