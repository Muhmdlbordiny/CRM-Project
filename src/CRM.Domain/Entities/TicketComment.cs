namespace CRM.Domain.Entities;

public class TicketComment : BaseEntity
{
    public Guid TicketId { get; set; }
    public string Comment { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }

    // Navigation Properties
    public Ticket Ticket { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
}
