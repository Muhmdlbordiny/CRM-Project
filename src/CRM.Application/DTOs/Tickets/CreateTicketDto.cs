using CRM.Domain.Enums;

namespace CRM.Application.DTOs.Tickets;

public class CreateTicketDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CustomerId { get; set; }
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public string? Category { get; set; }
}
