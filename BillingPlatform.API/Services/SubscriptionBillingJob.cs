using BillingPlatform.Application.Interfaces;

namespace BillingPlatform.API.Services;

public class SubscriptionBillingJob
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionBillingJob(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    public async Task ExecuteAsync()
    {
        await _subscriptionService.ProcessDueSubscriptionsAsync();
    }
}