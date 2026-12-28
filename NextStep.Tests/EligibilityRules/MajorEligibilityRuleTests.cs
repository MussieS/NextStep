using NextStep.Web.EligibilityRules;
using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Tests.EligibilityRules;

public class MajorEligibilityRuleTests
{
    [Fact]
    public void Evaluate_WhenPrimaryMajorMatches_ReturnsPassed()
    {
        var student = new StudentProfile { PrimaryMajor = "Mathematics" };
        var opportunity = new Opportunity
        {
            EligibleMajors = "Mathematics, Statistics"
        };
        var rule = new MajorEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenSecondaryMajorMatches_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            PrimaryMajor = "English",
            SecondaryMajor = "Statistics"
        };
        var opportunity = new Opportunity
        {
            EligibleMajors = "Mathematics, Statistics"
        };
        var rule = new MajorEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenMajorMatchesCaseInsensitively_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            PrimaryMajor = "computer science"
        };
        var opportunity = new Opportunity
        {
            EligibleMajors = "Computer Science"
        };
        var rule = new MajorEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenMajorHasExtraWhitespace_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            PrimaryMajor = "  Statistics  "
        };
        var opportunity = new Opportunity
        {
            EligibleMajors = "Mathematics,  Statistics "
        };
        var rule = new MajorEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenMajorsDoNotMatch_ReturnsFailed()
    {
        var student = new StudentProfile
        {
            PrimaryMajor = "English",
            SecondaryMajor = "History"
        };
        var opportunity = new Opportunity
        {
            EligibleMajors = "Mathematics, Statistics"
        };
        var rule = new MajorEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Failed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenEligibleMajorsAreMissing_ReturnsNeedsReview()
    {
        var student = new StudentProfile
        {
            PrimaryMajor = "Mathematics"
        };
        var opportunity = new Opportunity();
        var rule = new MajorEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }
}
