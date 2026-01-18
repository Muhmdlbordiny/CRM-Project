using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence.Repositories;

public class OpportunityRepository : Repository<Opportunity>, IOpportunityRepository
{
    public OpportunityRepository(CrmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Opportunity>> GetByStageAsync(OpportunityStage stage, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(o => o.Stage == stage).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Opportunity>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(o => o.CustomerId == customerId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Opportunity>> GetByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(o => o.AssignedToUserId == userId).ToListAsync(cancellationToken);
    }
}
