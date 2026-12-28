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


    // ---------------- Eligibility Requirements ----------------

    public double? MinimumGPA { get; set; }

    public string EligibleMajors { get; set; } = string.Empty;

    public DateTime? EarliestGraduationDate { get; set; }

    public DateTime? LatestGraduationDate { get; set; }

    public ResidencyRequirement ResidencyRequirement { get; set; }
        = ResidencyRequirement.NotSpecified;

    public WorkAuthorizationRequirement WorkAuthorizationRequirement { get; set; }
        = WorkAuthorizationRequirement.NotSpecified;

    public int? MinimumActuarialExams { get; set; }

    public List<OpportunityDocument> Documents { get; set; } = new();
}