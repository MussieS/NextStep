using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class DashboardSummary
{
    public int TotalOpportunities { get; set; }

    public int TotalScholarships { get; set; }

    public int TotalInternships { get; set; }

    public int SubmittedApplications { get; set; }

    public int Interviews { get; set; }

    public int AcceptedApplications { get; set; }

    public Dictionary<ApplicationStatus, int> ApplicationStatusCounts
    {
        get;
        set;
    } = new();

    public int EligibleOpportunities { get; set; }

    public int NotEligibleOpportunities { get; set; }

    public int NeedsReviewOpportunities { get; set; }

    public bool HasStudentProfile { get; set; }

    public string StudentName { get; set; } = string.Empty;

    public DeadlineSummary DeadlineSummary { get; set; } = new();

    public List<DashboardOpportunitySummary> UpcomingDeadlines
    {
        get;
        set;
    } = new();

    public List<DashboardOpportunitySummary> RecentOpportunities
    {
        get;
        set;
    } = new();
}

public class DashboardOpportunitySummary
{
    public int OpportunityId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Organization { get; set; } = string.Empty;

    public OpportunityType Type { get; set; }

    public ApplicationStatus Status { get; set; }

    public DateTime DateAdded { get; set; }

    public DateTime? Deadline { get; set; }

    public int DaysRemaining { get; set; }
}
