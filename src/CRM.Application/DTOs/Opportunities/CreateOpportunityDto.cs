using CRM.Domain.Enums;

namespace CRM.Application.DTOs.Opportunities;

public class CreateOpportunityDto
{
    public string Title { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public OpportunityStage Stage { get; set; } = OpportunityStage.New;
    public decimal Amount { get; set; }
    public DateTime ExpectedCloseDate { get; set; }
    public int WinProbability { get; set; } = 0;
    public Guid? AssignedToUserId { get; set; }
    public string? Description { get; set; }
}
