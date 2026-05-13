using BillingPlatform.Domain.Entities;
 
namespace BillingPlatform.Domain.Interfaces;
 
public interface ISubscriptionRepository : IGenericRepository<Subscription>
{
    Task<IEnumerable<Subscription>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<Subscription>> GetByTenantAsync(Guid tenantId);
    Task<IEnumerable<Subscription>> GetActiveSubscriptionsAsync(Guid tenantId);
    Task<IEnumerable<Subscription>> GetSubscriptionsDueForAutoRenewAsync(DateTime asOfUtc);
    Task<IEnumerable<Subscription>> GetByPlanAsync(Guid planId);

}