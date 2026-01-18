using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Ticket : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CustomerId { get; set; }
    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public Guid? AssignedToUserId { get; set; }
    public string? Category { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public Guid CreatedBy { get; set; }

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
    public User? AssignedToUser { get; set; }
    public User CreatedByUser { get; set; } = null!;
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();
}
