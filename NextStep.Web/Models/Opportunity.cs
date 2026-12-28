using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class Opportunity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Organization { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public OpportunityType Type { get; set; }

    public string Location { get; set; } = string.Empty;

    public DateTime? Deadline { get; set; }

    public string ApplicationUrl { get; set; } = string.Empty;

    public ApplicationStatus Status { get; set; }
        = ApplicationStatus.NotApplied;

    public DateTime DateAdded { get; set; } = DateTime.Now;

    public string Notes { get; set; } = string.Empty;
}