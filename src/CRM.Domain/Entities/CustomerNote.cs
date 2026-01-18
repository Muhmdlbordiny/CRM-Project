namespace CRM.Domain.Entities;

public class CustomerNote : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string Note { get; set; } = string.Empty;
    public Guid CreatedBy { get; set; }

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
}
