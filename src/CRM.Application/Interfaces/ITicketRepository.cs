using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Interfaces;

public interface ITicketRepository : IRepository<Ticket>
{
    Task<IReadOnlyList<Ticket>> GetByStatusAsync(TicketStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetByPriorityAsync(TicketPriority priority, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
