using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Lead : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public Guid? AssignedToUserId { get; set; }
    public string? Source { get; set; }
    public decimal? EstimatedValue { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public string? Description { get; set; }

    // Navigation Properties
    public Customer? Customer { get; set; }
    public User? AssignedToUser { get; set; }
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
