namespace NextStep.Web.Models;

public class DeadlineSummary
{
    public List<DeadlineItem> Overdue { get; set; } = new();

    public List<DeadlineItem> DueToday { get; set; } = new();

    public List<DeadlineItem> DueSoon { get; set; } = new();

    public List<DeadlineItem> Upcoming { get; set; } = new();

    public List<DeadlineItem> Later { get; set; } = new();

    public List<DeadlineItem> Unspecified { get; set; } = new();

    public int OverdueCount => Overdue.Count;

    public int DueTodayCount => DueToday.Count;

    public int DueSoonCount => DueSoon.Count;

    public int UpcomingCount => Upcoming.Count;

    public int LaterCount => Later.Count;

    public int UnspecifiedCount => Unspecified.Count;
}
