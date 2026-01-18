using CRM.Domain.Entities;

namespace CRM.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    IUserRepository Users { get; }
    ILeadRepository Leads { get; }
    IOpportunityRepository Opportunities { get; }
    IActivityRepository Activities { get; }
    ITicketRepository Tickets { get; }
    IRepository<Contact> Contacts { get; }
    IRepository<CustomerNote> CustomerNotes { get; }
    IRepository<CustomerDocument> CustomerDocuments { get; }
    IRepository<TicketComment> TicketComments { get; }
    IRepository<TicketAttachment> TicketAttachments { get; }
    IRepository<Role> Roles { get; }
    IRepository<UserRole> UserRoles { get; }
    IRepository<RefreshToken> RefreshTokens { get; }
    IRepository<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
