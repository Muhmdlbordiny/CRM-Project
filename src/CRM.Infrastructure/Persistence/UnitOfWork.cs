using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace CRM.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly CrmDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(CrmDbContext context)
    {
        _context = context;
        Customers = new CustomerRepository(_context);
        Users = new UserRepository(_context);
        Leads = new LeadRepository(_context);
        Opportunities = new OpportunityRepository(_context);
        Activities = new ActivityRepository(_context);
        Tickets = new TicketRepository(_context);
        Contacts = new Repository<Contact>(_context);
        CustomerNotes = new Repository<CustomerNote>(_context);
        CustomerDocuments = new Repository<CustomerDocument>(_context);
        TicketComments = new Repository<TicketComment>(_context);
        TicketAttachments = new Repository<TicketAttachment>(_context);
        Roles = new Repository<Role>(_context);
        UserRoles = new Repository<UserRole>(_context);
        RefreshTokens = new Repository<RefreshToken>(_context);
        AuditLogs = new Repository<AuditLog>(_context);
    }

    public ICustomerRepository Customers { get; }
    public IUserRepository Users { get; }
    public ILeadRepository Leads { get; }
    public IOpportunityRepository Opportunities { get; }
    public IActivityRepository Activities { get; }
    public ITicketRepository Tickets { get; }
    public IRepository<Contact> Contacts { get; }
    public IRepository<CustomerNote> CustomerNotes { get; }
    public IRepository<CustomerDocument> CustomerDocuments { get; }
    public IRepository<TicketComment> TicketComments { get; }
    public IRepository<TicketAttachment> TicketAttachments { get; }
    public IRepository<Role> Roles { get; }
    public IRepository<UserRole> UserRoles { get; }
    public IRepository<RefreshToken> RefreshTokens { get; }
    public IRepository<AuditLog> AuditLogs { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
