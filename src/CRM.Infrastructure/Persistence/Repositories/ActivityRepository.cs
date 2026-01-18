using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence.Repositories;

public class ActivityRepository : Repository<Activity>, IActivityRepository
{
    public ActivityRepository(CrmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Activity>> GetByTypeAsync(ActivityType type, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(a => a.Type == type).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Activity>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(a => a.CustomerId == customerId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Activity>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.DueDate >= startDate && a.DueDate <= endDate)
            .ToListAsync(cancellationToken);
    }
}
