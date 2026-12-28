using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Web.Services;

public class DeadlineService
{
    private readonly OpportunityService opportunityService;

    public DeadlineService(OpportunityService opportunityService)
    {
        this.opportunityService = opportunityService;
    }

    public async Task<DeadlineSummary> GetSummaryAsync()
    {
        return await GetSummaryAsync(DateTime.Today);
    }

    public async Task<DeadlineSummary> GetSummaryAsync(
        DateTime referenceDate)
    {
        List<Opportunity> opportunities =
            await opportunityService.GetAllAsync();
        DateTime referenceDay = referenceDate.Date;
        var summary = new DeadlineSummary();

        foreach (Opportunity opportunity in opportunities)
        {
            if (opportunity.Status != ApplicationStatus.NotApplied &&
                opportunity.Status != ApplicationStatus.InProgress)
            {
                continue;
            }

            if (!opportunity.Deadline.HasValue)
            {
                summary.Unspecified.Add(CreateDeadlineItem(
                    opportunity,
                    null,
                    0,
                    DeadlineUrgency.Unspecified));
                continue;
            }

            DateTime deadlineDate = opportunity.Deadline.Value.Date;
            int daysRemaining = (deadlineDate - referenceDay).Days;
            DeadlineUrgency urgency = GetUrgency(
                deadlineDate,
                referenceDay);
            DeadlineItem item = CreateDeadlineItem(
                opportunity,
                deadlineDate,
                daysRemaining,
                urgency);

            AddToGroup(summary, item);
        }

        SortKnownDeadlines(summary);

        return summary;
    }

    private static DeadlineUrgency GetUrgency(
        DateTime deadlineDate,
        DateTime referenceDay)
    {
        int daysRemaining = (deadlineDate - referenceDay).Days;

        if (daysRemaining < 0)
        {
            return DeadlineUrgency.Overdue;
        }

        if (daysRemaining == 0)
        {
            return DeadlineUrgency.DueToday;
        }

        if (daysRemaining <= 7)
        {
            return DeadlineUrgency.DueSoon;
        }

        if (daysRemaining <= 30)
        {
            return DeadlineUrgency.Upcoming;
        }

        return DeadlineUrgency.Later;
    }

    private static DeadlineItem CreateDeadlineItem(
        Opportunity opportunity,
        DateTime? deadlineDate,
        int daysRemaining,
        DeadlineUrgency urgency)
    {
        return new DeadlineItem
        {
            Opportunity = opportunity,
            DeadlineDate = deadlineDate,
            DaysRemaining = daysRemaining,
            Urgency = urgency
        };
    }

    private static void AddToGroup(
        DeadlineSummary summary,
        DeadlineItem item)
    {
        switch (item.Urgency)
        {
            case DeadlineUrgency.Overdue:
                summary.Overdue.Add(item);
                break;
            case DeadlineUrgency.DueToday:
                summary.DueToday.Add(item);
                break;
            case DeadlineUrgency.DueSoon:
                summary.DueSoon.Add(item);
                break;
            case DeadlineUrgency.Upcoming:
                summary.Upcoming.Add(item);
                break;
            case DeadlineUrgency.Later:
                summary.Later.Add(item);
                break;
        }
    }

    private static void SortKnownDeadlines(DeadlineSummary summary)
    {
        summary.Overdue = summary.Overdue
            .OrderBy(item => item.DeadlineDate)
            .ToList();
        summary.DueToday = summary.DueToday
            .OrderBy(item => item.DeadlineDate)
            .ToList();
        summary.DueSoon = summary.DueSoon
            .OrderBy(item => item.DeadlineDate)
            .ToList();
        summary.Upcoming = summary.Upcoming
            .OrderBy(item => item.DeadlineDate)
            .ToList();
        summary.Later = summary.Later
            .OrderBy(item => item.DeadlineDate)
            .ToList();
    }
}
