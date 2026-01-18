using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Customers;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace CRM.Application.Services;

public interface ICustomerService
{
    Task<PagedResultDto<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter, CancellationToken cancellationToken = default);
    Task<CustomerDto?> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Guid> CreateCustomerAsync(CreateCustomerDto dto, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> UpdateCustomerAsync(Guid id, UpdateCustomerDto dto, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> DeleteCustomerAsync(Guid id, CancellationToken cancellationToken = default);
}

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CustomerService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResultDto<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter, CancellationToken cancellationToken = default)
    {
        var allCustomers = await _unitOfWork.Customers.GetAllAsync(cancellationToken);
        var query = allCustomers.AsQueryable();

        if (filter.Status.HasValue)
        {
            query = query.Where(c => c.Status == filter.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Source))
        {
            query = query.Where(c => c.Source == filter.Source);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchLower = filter.Search.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(searchLower) ||
                (c.Email != null && c.Email.ToLower().Contains(searchLower)) ||
                (c.Company != null && c.Company.ToLower().Contains(searchLower)));
        }

        var totalCount = query.Count();

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            query = filter.SortBy.ToLower() switch
            {
                "name" => filter.SortOrder == "desc" ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
                "createdat" => filter.SortOrder == "desc" ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
                _ => query.OrderByDescending(c => c.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(c => c.CreatedAt);
        }

        var customers = query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var customerDtos = _mapper.Map<List<CustomerDto>>(customers);

        return new PagedResultDto<CustomerDto>
        {
            Items = customerDtos,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken);
        return customer == null ? null : _mapper.Map<CustomerDto>(customer);
    }

    public async Task<Guid> CreateCustomerAsync(CreateCustomerDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var customer = _mapper.Map<Customer>(dto);
        customer.CreatedBy = userId;

        await _unitOfWork.Customers.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }

    public async Task<bool> UpdateCustomerAsync(Guid id, UpdateCustomerDto dto, Guid userId, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken);
        if (customer == null) return false;

        _mapper.Map(dto, customer);
        customer.UpdatedBy = userId;
        customer.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Customers.Update(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteCustomerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(id, cancellationToken);
        if (customer == null) return false;

        _unitOfWork.Customers.Delete(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
