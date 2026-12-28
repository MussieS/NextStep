using NextStep.Web.EligibilityRules;
using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Tests.EligibilityRules;

public class ActuarialExamEligibilityRuleTests
{
    [Fact]
    public void Evaluate_WhenExamCountIsAboveRequirement_ReturnsPassed()
    {
        var student = new StudentProfile { ActuarialExamsPassed = 3 };
        var opportunity = new Opportunity { MinimumActuarialExams = 2 };
        var rule = new ActuarialExamEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenExamCountEqualsRequirement_ReturnsPassed()
    {
        var student = new StudentProfile { ActuarialExamsPassed = 2 };
        var opportunity = new Opportunity { MinimumActuarialExams = 2 };
        var rule = new ActuarialExamEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenExamCountIsBelowRequirement_ReturnsFailed()
    {
        var student = new StudentProfile { ActuarialExamsPassed = 1 };
        var opportunity = new Opportunity { MinimumActuarialExams = 2 };
        var rule = new ActuarialExamEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Failed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenExamCountAndMinimumAreZero_ReturnsPassed()
    {
        var student = new StudentProfile { ActuarialExamsPassed = 0 };
        var opportunity = new Opportunity { MinimumActuarialExams = 0 };
        var rule = new ActuarialExamEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenMinimumIsUnspecified_ReturnsNeedsReview()
    {
        var student = new StudentProfile { ActuarialExamsPassed = 2 };
        var opportunity = new Opportunity();
        var rule = new ActuarialExamEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }
}
