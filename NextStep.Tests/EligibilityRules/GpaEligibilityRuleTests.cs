using NextStep.Web.EligibilityRules;
using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Tests.EligibilityRules;

public class GpaEligibilityRuleTests
{
    [Fact]
    public void Evaluate_WhenGpaIsAboveMinimum_ReturnsPassed()
    {
        var student = new StudentProfile { GPA = 3.5 };
        var opportunity = new Opportunity { MinimumGPA = 3.0 };
        var rule = new GpaEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenGpaEqualsMinimum_ReturnsPassed()
    {
        var student = new StudentProfile { GPA = 3.0 };
        var opportunity = new Opportunity { MinimumGPA = 3.0 };
        var rule = new GpaEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenGpaIsBelowMinimum_ReturnsFailed()
    {
        var student = new StudentProfile { GPA = 2.9 };
        var opportunity = new Opportunity { MinimumGPA = 3.0 };
        var rule = new GpaEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Failed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenStudentGpaIsMissing_ReturnsNeedsReview()
    {
        var student = new StudentProfile();
        var opportunity = new Opportunity { MinimumGPA = 3.0 };
        var rule = new GpaEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }

    [Fact]
    public void Evaluate_WhenMinimumGpaIsMissing_ReturnsNeedsReview()
    {
        var student = new StudentProfile { GPA = 3.0 };
        var opportunity = new Opportunity();
        var rule = new GpaEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Evaluate_WhenGpaIsNotFinite_ReturnsNeedsReview(
        double studentGpa)
    {
        var student = new StudentProfile { GPA = studentGpa };
        var opportunity = new Opportunity { MinimumGPA = 3.0 };
        var rule = new GpaEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }
}
