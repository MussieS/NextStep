using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;
using NextStep.Web.Services;

namespace NextStep.Tests.Services;

public class DeadlineServiceTests
{
    private static readonly DateTime ReferenceDate =
        new(2027, 6, 15);

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsBeforeToday_ReturnsOverdue()
    {
        var service = CreateService(
            CreateOpportunity("Overdue", ReferenceDate.AddDays(-1)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.Overdue);
        Assert.Equal(DeadlineUrgency.Overdue,
            result.Overdue[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsToday_ReturnsDueToday()
    {
        var service = CreateService(
            CreateOpportunity("Today", ReferenceDate));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.DueToday);
        Assert.Equal(DeadlineUrgency.DueToday,
            result.DueToday[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsTomorrow_ReturnsDueSoon()
    {
        var service = CreateService(
            CreateOpportunity("Tomorrow", ReferenceDate.AddDays(1)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.DueSoon);
        Assert.Equal(DeadlineUrgency.DueSoon,
            result.DueSoon[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsSevenDaysAway_ReturnsDueSoon()
    {
        var service = CreateService(
            CreateOpportunity("Seven Days", ReferenceDate.AddDays(7)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.DueSoon);
        Assert.Equal(DeadlineUrgency.DueSoon,
            result.DueSoon[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsEightDaysAway_ReturnsUpcoming()
    {
        var service = CreateService(
            CreateOpportunity("Eight Days", ReferenceDate.AddDays(8)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.Upcoming);
        Assert.Equal(DeadlineUrgency.Upcoming,
            result.Upcoming[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsThirtyDaysAway_ReturnsUpcoming()
    {
        var service = CreateService(
            CreateOpportunity("Thirty Days", ReferenceDate.AddDays(30)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.Upcoming);
        Assert.Equal(DeadlineUrgency.Upcoming,
            result.Upcoming[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsThirtyOneDaysAway_ReturnsLater()
    {
        var service = CreateService(
            CreateOpportunity("Thirty One Days", ReferenceDate.AddDays(31)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.Later);
        Assert.Equal(DeadlineUrgency.Later,
            result.Later[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsMissing_ReturnsUnspecified()
    {
        var service = CreateService(
            CreateOpportunity("Unspecified", null));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Single(result.Unspecified);
        Assert.Equal(DeadlineUrgency.Unspecified,
            result.Unspecified[0].Urgency);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenStatusesAreSubmittedOrClosed_ExcludesOpportunities()
    {
        var opportunities = new List<Opportunity>
        {
            CreateOpportunity(
                "Submitted",
                ReferenceDate,
                ApplicationStatus.Submitted),
            CreateOpportunity(
                "Interview",
                ReferenceDate,
                ApplicationStatus.Interview),
            CreateOpportunity(
                "Accepted",
                ReferenceDate,
                ApplicationStatus.Accepted),
            CreateOpportunity(
                "Rejected",
                ReferenceDate,
                ApplicationStatus.Rejected),
            CreateOpportunity(
                "Withdrawn",
                ReferenceDate,
                ApplicationStatus.Withdrawn)
        };
        var service = CreateService(opportunities.ToArray());

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Equal(0, result.DueTodayCount);
        Assert.Equal(0, result.OverdueCount);
        Assert.Equal(0, result.DueSoonCount);
        Assert.Equal(0, result.UpcomingCount);
        Assert.Equal(0, result.LaterCount);
        Assert.Equal(0, result.UnspecifiedCount);
    }

    [Fact]
    public async Task GetSummaryAsync_WhenDeadlineIsFiveDaysAway_CalculatesDaysRemaining()
    {
        var service = CreateService(
            CreateOpportunity("Five Days", ReferenceDate.AddDays(5)));

        DeadlineSummary result =
            await service.GetSummaryAsync(ReferenceDate);

        Assert.Equal(5, result.DueSoon[0].DaysRemaining);
    }

    private static DeadlineService CreateService(
        params Opportunity[] opportunities)
    {
        var repository = new FakeOpportunityRepository(opportunities);
        var opportunityService = new OpportunityService(repository);
        return new DeadlineService(opportunityService);
    }

    private static Opportunity CreateOpportunity(
        string title,
        DateTime? deadline,
        ApplicationStatus status = ApplicationStatus.NotApplied)
    {
        return new Opportunity
        {
            Title = title,
            Organization = "Test Organization",
            Deadline = deadline,
            Status = status
        };
    }

    private class FakeOpportunityRepository :
        IOpportunityRepository
    {
        private readonly List<Opportunity> opportunities;

        public FakeOpportunityRepository(
            IEnumerable<Opportunity> opportunities)
        {
            this.opportunities = opportunities.ToList();
        }

        public Task<List<Opportunity>> GetAllAsync()
        {
            return Task.FromResult(opportunities);
        }

        public Task<Opportunity?> GetByIdAsync(int id)
        {
            return Task.FromResult(
                opportunities.FirstOrDefault(opportunity =>
                    opportunity.Id == id));
        }

        public Task AddAsync(Opportunity opportunity)
        {
            opportunities.Add(opportunity);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(Opportunity opportunity)
        {
            return Task.FromResult(false);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return Task.FromResult(false);
        }
    }
}
