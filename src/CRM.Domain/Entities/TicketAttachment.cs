namespace CRM.Domain.Entities;

public class TicketAttachment : BaseEntity
{
    public Guid TicketId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public Guid UploadedBy { get; set; }

    // Navigation Properties
    public Ticket Ticket { get; set; } = null!;
    public User UploadedByUser { get; set; } = null!;
}
