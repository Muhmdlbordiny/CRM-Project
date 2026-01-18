using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Opportunities;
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
    public interface IOpportunityService
    {
        Task<Guid> CreateAsync(CreateOpportunityDto dto, Guid userId, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(Guid id, CreateOpportunityDto dto, Guid userId, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<OpportunityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResultDto<OpportunityDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    }
    public class OpportunityService : IOpportunityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<OpportunityService> _logger;

        public OpportunityService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<OpportunityService> logger
            )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Guid> CreateAsync(CreateOpportunityDto dto, Guid userId, CancellationToken cancellationToken = default)
        {
            var opportunity = _mapper.Map<Opportunity>(dto);
            opportunity.CreatedBy = userId;
            opportunity.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Opportunities.AddAsync(opportunity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return opportunity.Id;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var opportunity = await _unitOfWork.Opportunities.GetByIdAsync(id, cancellationToken);
            if (opportunity == null)
                return false;

            _unitOfWork.Opportunities.Delete(opportunity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
        public async Task<bool> UpdateAsync(Guid id, CreateOpportunityDto dto, Guid userId, CancellationToken cancellationToken = default)
        {
            var opportunity = await _unitOfWork.Opportunities.GetByIdAsync(id, cancellationToken);
            if (opportunity == null) return false;
            _mapper.Map(dto, opportunity);
            opportunity.UpdatedBy = userId;
            opportunity.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Opportunities.Update(opportunity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;

        }

        public async Task<PagedResultDto<OpportunityDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var opportunities = await _unitOfWork.Opportunities.GetAllAsync(cancellationToken);
            var query = opportunities.AsQueryable();

            var totalCount = query.Count();

            var items = query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResultDto<OpportunityDto>
            {
                Items = _mapper.Map<List<OpportunityDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<OpportunityDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
          var opportunity =await _unitOfWork.Opportunities.GetByIdAsync(id, cancellationToken);
            return opportunity==null ? null : _mapper.Map<OpportunityDto>(opportunity);
        }

    }
}
