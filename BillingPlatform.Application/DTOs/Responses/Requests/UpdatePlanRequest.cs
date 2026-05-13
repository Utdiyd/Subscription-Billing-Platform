namespace BillingPlatform.Application.DTOs.Requests;

// Only fields that are safe to update
// Updating a plan must NOT affect existing subscriptions
// Service layer handles this — snapshot fields on Subscription are untouched
public class UpdatePlanRequest
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public string? Description { get; set; }
    public int? Plan_Duration { get; set; }
}