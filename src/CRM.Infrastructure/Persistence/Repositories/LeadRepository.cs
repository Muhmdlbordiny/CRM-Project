using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence.Repositories;

public class LeadRepository : Repository<Lead>, ILeadRepository
{
    public LeadRepository(CrmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Lead>> GetByStatusAsync(LeadStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(l => l.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Lead>> GetByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(l => l.AssignedToUserId == userId).ToListAsync(cancellationToken);
    }
}
