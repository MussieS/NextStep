using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;
using NextStep.Web.Services;

namespace NextStep.Tests.Services;

public class EligibilityServiceTests
{
    [Fact]
    public void Evaluate_WhenAllRulesPass_ReturnsPassed()
    {
        var service = CreateService(
            EligibilityStatus.Passed,
            EligibilityStatus.Passed);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.Passed, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenOneRuleFailsAmongPassingRules_ReturnsFailed()
    {
        var service = CreateService(
            EligibilityStatus.Passed,
            EligibilityStatus.Failed,
            EligibilityStatus.Passed);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.Failed, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenOneRuleNeedsReviewAmongPassingRules_ReturnsNeedsReview()
    {
        var service = CreateService(
            EligibilityStatus.Passed,
            EligibilityStatus.NeedsReview,
            EligibilityStatus.Passed);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.NeedsReview, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenPassedAndNotApplicableAreCombined_ReturnsPassed()
    {
        var service = CreateService(
            EligibilityStatus.Passed,
            EligibilityStatus.NotApplicable);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.Passed, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenEveryRuleIsNotApplicable_ReturnsNeedsReview()
    {
        var service = CreateService(
            EligibilityStatus.NotApplicable,
            EligibilityStatus.NotApplicable);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.NeedsReview, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenFailedAndNeedsReviewAreCombined_ReturnsFailed()
    {
        var service = CreateService(
            EligibilityStatus.Failed,
            EligibilityStatus.NeedsReview);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.Failed, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenNoRulesAreRegistered_ReturnsNeedsReview()
    {
        var service = new EligibilityService(
            Array.Empty<IEligibilityRule>());

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(EligibilityStatus.NeedsReview, result.OverallStatus);
    }

    [Fact]
    public void Evaluate_WhenResultsContainEveryStatus_CalculatesCounts()
    {
        var service = CreateService(
            EligibilityStatus.Passed,
            EligibilityStatus.Failed,
            EligibilityStatus.NeedsReview,
            EligibilityStatus.NotApplicable);

        EligibilityEvaluationResult result = service.Evaluate(
            new StudentProfile(),
            new Opportunity());

        Assert.Equal(1, result.PassedCount);
        Assert.Equal(1, result.FailedCount);
        Assert.Equal(1, result.NeedsReviewCount);
        Assert.Equal(1, result.NotApplicableCount);
    }

    private static EligibilityService CreateService(
        params EligibilityStatus[] statuses)
    {
        var rules = statuses
            .Select(status => new FakeEligibilityRule(status))
            .Cast<IEligibilityRule>()
            .ToList();

        return new EligibilityService(rules);
    }

    private class FakeEligibilityRule : IEligibilityRule
    {
        private readonly EligibilityStatus status;

        public FakeEligibilityRule(EligibilityStatus status)
        {
            this.status = status;
        }

        public EligibilityRuleResult Evaluate(
            StudentProfile student,
            Opportunity opportunity)
        {
            return new EligibilityRuleResult
            {
                RuleName = "FakeRule",
                Status = status,
                Message = "Fake rule result."
            };
        }
    }
}
