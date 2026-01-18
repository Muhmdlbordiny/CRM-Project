using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Interfaces;

public interface IActivityRepository : IRepository<Activity>
{
    Task<IReadOnlyList<Activity>> GetByTypeAsync(ActivityType type, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Activity>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Activity>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
