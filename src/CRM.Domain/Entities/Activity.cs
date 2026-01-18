using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Activity : BaseEntity
{
    public ActivityType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? OpportunityId { get; set; }
    public Guid? LeadId { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReminderAt { get; set; }
    public ActivityStatus Status { get; set; } = ActivityStatus.Pending;
    public Guid CreatedBy { get; set; }

    // Navigation Properties
    public Customer? Customer { get; set; }
    public Opportunity? Opportunity { get; set; }
    public Lead? Lead { get; set; }
    public User CreatedByUser { get; set; } = null!;
}
