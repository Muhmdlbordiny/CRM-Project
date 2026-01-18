using CRM.Domain.Enums;

namespace CRM.Application.DTOs.Customers;

public class CreateCustomerDto
{
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Address { get; set; }
    public string? Source { get; set; }
    public CustomerStatus Status { get; set; } = CustomerStatus.Lead;
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }
}
