using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Interfaces;

public interface ILeadRepository : IRepository<Lead>
{
    Task<IReadOnlyList<Lead>> GetByStatusAsync(LeadStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Lead>> GetByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
