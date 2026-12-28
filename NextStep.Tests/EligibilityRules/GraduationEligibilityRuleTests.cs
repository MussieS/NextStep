using NextStep.Web.EligibilityRules;
using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Tests.EligibilityRules;

public class GraduationEligibilityRuleTests
{
    [Fact]
    public void Evaluate_WhenGraduationIsWithinRange_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2027, 5, 15)
        };
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 1, 1),
            LatestGraduationDate = new DateTime(2027, 12, 31)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenGraduationEqualsEarliestBoundary_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2027, 5, 15)
        };
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 5, 15),
            LatestGraduationDate = new DateTime(2027, 12, 31)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenGraduationEqualsLatestBoundary_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2027, 12, 31)
        };
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 1, 1),
            LatestGraduationDate = new DateTime(2027, 12, 31)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenGraduationIsBeforeRange_ReturnsFailed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2026, 12, 31)
        };
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 1, 1),
            LatestGraduationDate = new DateTime(2027, 12, 31)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Failed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenGraduationIsAfterRange_ReturnsFailed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2028, 1, 1)
        };
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 1, 1),
            LatestGraduationDate = new DateTime(2027, 12, 31)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Failed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenOnlyEarliestDateIsSpecified_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2030, 1, 1)
        };
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 1, 1)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenOnlyLatestDateIsSpecified_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            GraduationDate = new DateTime(2026, 1, 1)
        };
        var opportunity = new Opportunity
        {
            LatestGraduationDate = new DateTime(2027, 12, 31)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenStudentGraduationDateIsMissing_ReturnsNeedsReview()
    {
        var student = new StudentProfile();
        var opportunity = new Opportunity
        {
            EarliestGraduationDate = new DateTime(2027, 1, 1)
        };
        var rule = new GraduationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }
}
