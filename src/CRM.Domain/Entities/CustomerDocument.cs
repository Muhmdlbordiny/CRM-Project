namespace CRM.Domain.Entities;

public class CustomerDocument : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public Guid UploadedBy { get; set; }

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
    public User UploadedByUser { get; set; } = null!;
}
