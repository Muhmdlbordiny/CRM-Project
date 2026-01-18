using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence.Repositories;

public class TicketRepository : Repository<Ticket>, ITicketRepository
{
    public TicketRepository(CrmDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Ticket>> GetByStatusAsync(TicketStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(t => t.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> GetByPriorityAsync(TicketPriority priority, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(t => t.Priority == priority).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> GetByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(t => t.AssignedToUserId == userId).ToListAsync(cancellationToken);
    }
}
