using BillingPlatform.Domain.Enums;

namespace BillingPlatform.Application.DTOs.Requests;

// Used for cancel, suspend, upgrade, downgrade
public class UpdateSubscriptionRequest
{
    public SubscriptionStatus Status { get; set; }
    public bool IsAutoRenew { get; set; }

    // Which admin is making this change — needed for audit log
    public Guid ChangedByAdminId { get; set; }

    // What field changed and why — stored in CustomerPlanAudit
    public string ChangedColumn { get; set; } = string.Empty;
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
}