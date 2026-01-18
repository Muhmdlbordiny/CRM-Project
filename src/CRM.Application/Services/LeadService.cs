using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Customers;
using CRM.Application.DTOs.Leads;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public interface ILeadService
    {
        Task<PagedResultDto<LeadDto>> GetLeadsAsync(LeadFilterDto dto,CancellationToken cancellationToken = default);
        Task<Guid> CreateLeadAsync(CreateLeadDto dto, Guid userid, CancellationToken cancellationToken= default);
        Task<bool> UpdateLeadAsync(Guid id, UpdateLeadDto dto,Guid userid, CancellationToken cancellationToken= default);
        Task<bool> DeleteLeadAsync(Guid id, CancellationToken cancellationToken= default);
        Task<LeadDto?> GetLeadByIdAsync(Guid id, CancellationToken cancellationToken= default);

    }
    public class LeadService:ILeadService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<LeadService> _logger;
        public LeadService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<LeadService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Guid> CreateLeadAsync(CreateLeadDto dto, Guid userid, CancellationToken cancellationToken = default)
        {
            var lead = _mapper.Map<Lead>(dto);
            lead.CreatedBy = userid;
            await _unitOfWork.Leads.AddAsync(lead, cancellationToken);
            await  _unitOfWork.SaveChangesAsync(cancellationToken);
            return lead.Id;
        }

        public async Task<bool> DeleteLeadAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var lead = await _unitOfWork.Leads.GetByIdAsync(id, cancellationToken);
            if(lead==null) return false;
             _unitOfWork.Leads.Delete(lead);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<LeadDto?> GetLeadByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var Lead = await _unitOfWork.Leads.GetByIdAsync(id, cancellationToken);
            return  Lead == null ? null : _mapper.Map<LeadDto>(Lead);
        }

        public async Task<PagedResultDto<LeadDto>> GetLeadsAsync(LeadFilterDto dto, CancellationToken cancellationToken = default)
        {
            var allLeads = await _unitOfWork.Leads.GetAllAsync(cancellationToken);
            var query = allLeads.AsQueryable();
            if(dto.Status.HasValue)
            {
                query = query.Where(l => l.Status == dto.Status.Value);
            }
            if(!string.IsNullOrWhiteSpace( dto.Source))
            {
                query = query.Where(l => l.Source == dto.Source);
            }
            if(!string.IsNullOrWhiteSpace(dto.Search))
            {
                var searchLower = dto.Search.ToLower();
                query = query.Where(l =>
                    l.Title.ToLower().Contains(searchLower) ||
                    (l.Activities != null && l.Description.ToLower().Contains(searchLower)) ||
                    (l.Customer != null && l.Customer.Name.Contains(searchLower))
                );
            }
            query = dto.SortBy?.ToLower() switch
            {
                "title" => dto.SortOrder == "desc"
                    ? query.OrderByDescending(l => l.Title)
                    : query.OrderBy(l => l.Title),

                "createdat" => dto.SortOrder == "desc"
                    ? query.OrderByDescending(l => l.CreatedAt)
                    : query.OrderBy(l => l.CreatedAt),

                "estimatedvalue" => dto.SortOrder == "desc"
                    ? query.OrderByDescending(l => l.EstimatedValue)
                    : query.OrderBy(l => l.EstimatedValue),

                _ => query.OrderByDescending(l => l.CreatedAt)
            };
            // 🔹 Pagination
            var totalCount = query.Count();

            var items = query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            return new PagedResultDto<LeadDto>
            {
                Items = _mapper.Map<List<LeadDto>>(items),
                TotalCount = totalCount,
                Page = dto.Page,
                PageSize = dto.PageSize
            };

        }

        public async Task<bool> UpdateLeadAsync(Guid id, UpdateLeadDto dto, Guid userid, CancellationToken cancellationToken = default)
        {
            var lead = await _unitOfWork.Leads.GetByIdAsync(id, cancellationToken);
            if (lead == null) return false;
            _mapper.Map(dto, lead);
            lead.UpdatedBy = userid;
            lead.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Leads.Update(lead);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;

        }
    }
}
