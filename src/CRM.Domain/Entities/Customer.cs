using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string? Address { get; set; }
    public string? Source { get; set; }
    public CustomerStatus Status { get; set; } = CustomerStatus.Lead;
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }

    // Navigation Properties
    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    public ICollection<Lead> Leads { get; set; } = new List<Lead>();
    public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    public ICollection<CustomerNote> CustomerNotes { get; set; } = new List<CustomerNote>();
    public ICollection<CustomerDocument> CustomerDocuments { get; set; } = new List<CustomerDocument>();
}
