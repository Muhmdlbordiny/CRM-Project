using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Application.Interfaces;

public interface IOpportunityRepository : IRepository<Opportunity>
{
    Task<IReadOnlyList<Opportunity>> GetByStageAsync(OpportunityStage stage, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Opportunity>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Opportunity>> GetByAssignedUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
