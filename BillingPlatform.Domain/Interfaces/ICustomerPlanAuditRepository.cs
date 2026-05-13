using BillingPlatform.Domain.Entities;
 
namespace BillingPlatform.Domain.Interfaces;
 
public interface ICustomerPlanAuditRepository : IGenericRepository<CustomerPlanAudit>
{
    Task<IEnumerable<CustomerPlanAudit>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<CustomerPlanAudit>> GetBySubscriptionAsync(Guid subscriptionId);
    Task<IEnumerable<CustomerPlanAudit>> GetByDateAsync(DateTime date); 
    Task<IEnumerable<CustomerPlanAudit>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
}