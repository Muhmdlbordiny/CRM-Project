using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Opportunity : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public OpportunityStage Stage { get; set; } = OpportunityStage.New;
    public decimal Amount { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public int WinProbability { get; set; } = 0; // 0-100
    public Guid? AssignedToUserId { get; set; }
    public string? Description { get; set; }

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
    public User? AssignedToUser { get; set; }
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
