using CRM.Domain.Enums;

namespace CRM.Application.DTOs.Leads;

public class CreateLeadDto
{
    public string Title { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public Guid? AssignedToUserId { get; set; }
    public string? Source { get; set; }
    public decimal? EstimatedValue { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public string? Description { get; set; }
}
