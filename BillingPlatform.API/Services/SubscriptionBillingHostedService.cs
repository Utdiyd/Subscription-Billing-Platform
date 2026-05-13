using BillingPlatform.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BillingPlatform.API.Services;

public class SubscriptionBillingHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SubscriptionBillingHostedService> _logger;

    public SubscriptionBillingHostedService(
        IServiceScopeFactory scopeFactory,
        ILogger<SubscriptionBillingHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Subscription billing hosted service started.");

        // Run once immediately on startup.
        await ProcessBillingCycleAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }

            await ProcessBillingCycleAsync(stoppingToken);
        }

        _logger.LogInformation("Subscription billing hosted service stopped.");
    }

    private async Task ProcessBillingCycleAsync(CancellationToken stoppingToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var subscriptionService = scope.ServiceProvider.GetRequiredService<ISubscriptionService>();

        try
        {
            _logger.LogInformation("Processing due subscription billing cycle.");
            await subscriptionService.ProcessDueSubscriptionsAsync();
            _logger.LogInformation("Completed due subscription billing cycle.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while processing due subscription billing.");
        }
    }
}
