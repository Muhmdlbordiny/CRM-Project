using CRM.Domain.Enums;

namespace CRM.Application.DTOs.Customers;

public class CustomerFilterDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public CustomerStatus? Status { get; set; }
    public string? Source { get; set; }
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; } = "asc";
}
