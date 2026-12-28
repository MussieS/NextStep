using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Web.Services;

public class DashboardService
{
    private readonly OpportunityService opportunityService;
    private readonly StudentProfileService studentProfileService;
    private readonly EligibilityService eligibilityService;
    private readonly DeadlineService deadlineService;

    public DashboardService(
        OpportunityService opportunityService,
        StudentProfileService studentProfileService,
        EligibilityService eligibilityService,
        DeadlineService deadlineService)
    {
        this.opportunityService = opportunityService;
        this.studentProfileService = studentProfileService;
        this.eligibilityService = eligibilityService;
        this.deadlineService = deadlineService;
    }

    public async Task<DashboardSummary> GetSummaryAsync()
    {
        List<Opportunity> opportunities =
            await opportunityService.GetAllAsync();
        StudentProfile? profile =
            await studentProfileService.GetAsync();

        var summary = new DashboardSummary
        {
            TotalOpportunities = opportunities.Count,
            TotalScholarships = opportunities.Count(opportunity =>
                opportunity.Type == OpportunityType.Scholarship),
            TotalInternships = opportunities.Count(opportunity =>
                opportunity.Type == OpportunityType.Internship),
            SubmittedApplications = opportunities.Count(opportunity =>
                opportunity.Status == ApplicationStatus.Submitted),
            Interviews = opportunities.Count(opportunity =>
                opportunity.Status == ApplicationStatus.Interview),
            AcceptedApplications = opportunities.Count(opportunity =>
                opportunity.Status == ApplicationStatus.Accepted),
            HasStudentProfile = profile != null,
            StudentName = profile?.FullName ?? string.Empty
        };

        InitializeApplicationStatusCounts(summary);

        foreach (Opportunity opportunity in opportunities)
        {
            summary.ApplicationStatusCounts[opportunity.Status]++;
        }

        CalculateEligibilityCounts(summary, opportunities, profile);
        await CalculateDeadlineInformation(summary);
        CalculateRecentOpportunities(summary, opportunities);

        return summary;
    }

    private static void InitializeApplicationStatusCounts(
        DashboardSummary summary)
    {
        foreach (ApplicationStatus status in
            Enum.GetValues<ApplicationStatus>())
        {
            summary.ApplicationStatusCounts[status] = 0;
        }
    }

    private void CalculateEligibilityCounts(
        DashboardSummary summary,
        List<Opportunity> opportunities,
        StudentProfile? profile)
    {
        if (profile == null)
        {
            return;
        }

        foreach (Opportunity opportunity in opportunities)
        {
            EligibilityEvaluationResult evaluation =
                eligibilityService.Evaluate(profile, opportunity);

            if (evaluation.OverallStatus == EligibilityStatus.Passed)
            {
                summary.EligibleOpportunities++;
            }
            else if (evaluation.OverallStatus == EligibilityStatus.Failed)
            {
                summary.NotEligibleOpportunities++;
            }
            else if (evaluation.OverallStatus ==
                EligibilityStatus.NeedsReview)
            {
                summary.NeedsReviewOpportunities++;
            }
        }
    }

    private async Task CalculateDeadlineInformation(
        DashboardSummary summary)
    {
        summary.DeadlineSummary =
            await deadlineService.GetSummaryAsync(DateTime.Today);

        summary.UpcomingDeadlines = summary.DeadlineSummary.DueToday
            .Concat(summary.DeadlineSummary.DueSoon)
            .Concat(summary.DeadlineSummary.Upcoming)
            .OrderBy(item => item.DeadlineDate)
            .Take(5)
            .Select(item => CreateOpportunitySummary(
                item.Opportunity,
                item.DaysRemaining))
            .ToList();
    }

    private static void CalculateRecentOpportunities(
        DashboardSummary summary,
        List<Opportunity> opportunities)
    {
        summary.RecentOpportunities = opportunities
            .OrderByDescending(opportunity => opportunity.DateAdded)
            .Take(5)
            .Select(opportunity => CreateOpportunitySummary(opportunity))
            .ToList();
    }

    private static DashboardOpportunitySummary CreateOpportunitySummary(
        Opportunity opportunity,
        int daysRemaining = 0)
    {
        return new DashboardOpportunitySummary
        {
            OpportunityId = opportunity.Id,
            Title = opportunity.Title,
            Organization = opportunity.Organization,
            Type = opportunity.Type,
            Status = opportunity.Status,
            DateAdded = opportunity.DateAdded,
            Deadline = opportunity.Deadline,
            DaysRemaining = daysRemaining
        };
    }
}
