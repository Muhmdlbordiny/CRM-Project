using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Tickets;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public interface ITicketService
    {
        Task<Guid> CreateAsync(CreateTicketDto dto, Guid userId, CancellationToken cancellationToken = default);
        Task<bool> UpdateStatusAsync(Guid id, TicketStatus status, Guid userId, CancellationToken cancellationToken = default);
        Task<bool> AssignAsync(Guid id, Guid assignedUserId, Guid userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<TicketDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResultDto<TicketDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    }
    public class TicketService : ITicketService
    {
        readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<TicketService> _logger;

        public TicketService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<TicketService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }


        public async Task<Guid> CreateAsync(CreateTicketDto dto, Guid userId, CancellationToken cancellationToken = default)
        {
            var ticket = _mapper.Map<Domain.Entities.Ticket>(dto);
            ticket.CreatedBy = userId;
            ticket.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Tickets.AddAsync(ticket, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return ticket.Id;
        }
        public async Task<bool> UpdateStatusAsync(Guid id, TicketStatus status, Guid userId, CancellationToken cancellationToken = default)
        {
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(id, cancellationToken);
            if (ticket == null)
                return false;
            ticket.Status = status;
            ticket.UpdatedBy = userId;
            ticket.UpdatedAt = DateTime.UtcNow;
            if(status == TicketStatus.Resolved)
            {
                ticket.ResolvedAt = DateTime.UtcNow;
            }
             _unitOfWork.Tickets.Update(ticket);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> AssignAsync(Guid id, Guid assignedUserId, Guid userId, CancellationToken cancellationToken = default)
        {
             var ticket = await _unitOfWork.Tickets.GetByIdAsync(id, cancellationToken);
            if (ticket == null)
                return false;
            ticket.AssignedToUserId = assignedUserId;
            ticket.UpdatedBy = userId;
            ticket.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Tickets.Update(ticket);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;


        }

        public async Task<PagedResultDto<TicketDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
           var tickets = await _unitOfWork.Tickets.GetAllAsync(cancellationToken);
            var query = tickets.AsQueryable();

            var totalCount = query.Count();

            var items = query
                .OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResultDto<TicketDto>
            {
                Items = _mapper.Map<List<TicketDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<TicketDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var ticket = await _unitOfWork.Tickets.GetByIdAsync(id, cancellationToken);
            return ticket == null ? null : _mapper.Map<TicketDto>(ticket);
        }

    }
}
