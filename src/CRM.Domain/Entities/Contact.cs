namespace CRM.Domain.Entities;

public class Contact : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? JobTitle { get; set; }
    public string? Role { get; set; } // Decision Maker, Technical, Influencer, etc.
    public bool IsPrimary { get; set; } = false;

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
}
