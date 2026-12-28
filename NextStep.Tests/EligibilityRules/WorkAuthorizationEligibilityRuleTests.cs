using NextStep.Web.EligibilityRules;
using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Tests.EligibilityRules;

public class WorkAuthorizationEligibilityRuleTests
{
    [Fact]
    public void Evaluate_WhenUnrestrictedAuthorizationMeetsRequirement_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            WorkAuthorization = WorkAuthorization.Unrestricted
        };
        var opportunity = new Opportunity
        {
            WorkAuthorizationRequirement =
                WorkAuthorizationRequirement.AllowsCPTOrOPT
        };
        var rule = new WorkAuthorizationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenRequiresCptAndAllowsCpt_ReturnsNeedsReview()
    {
        var student = new StudentProfile
        {
            WorkAuthorization = WorkAuthorization.RequiresCPT
        };
        var opportunity = new Opportunity
        {
            WorkAuthorizationRequirement =
                WorkAuthorizationRequirement.AllowsCPT
        };
        var rule = new WorkAuthorizationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }

    [Fact]
    public void Evaluate_WhenRequiresOptAndAllowsOpt_ReturnsNeedsReview()
    {
        var student = new StudentProfile
        {
            WorkAuthorization = WorkAuthorization.RequiresOPT
        };
        var opportunity = new Opportunity
        {
            WorkAuthorizationRequirement =
                WorkAuthorizationRequirement.AllowsOPT
        };
        var rule = new WorkAuthorizationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }

    [Fact]
    public void Evaluate_WhenRequiresCptAndUnrestrictedOnly_ReturnsFailed()
    {
        var student = new StudentProfile
        {
            WorkAuthorization = WorkAuthorization.RequiresCPT
        };
        var opportunity = new Opportunity
        {
            WorkAuthorizationRequirement =
                WorkAuthorizationRequirement.UnrestrictedOnly
        };
        var rule = new WorkAuthorizationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Failed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenRequirementIsNoRestriction_ReturnsNotApplicable()
    {
        var student = new StudentProfile();
        var opportunity = new Opportunity
        {
            WorkAuthorizationRequirement =
                WorkAuthorizationRequirement.NoRestriction
        };
        var rule = new WorkAuthorizationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NotApplicable, result.Status);
    }

    [Fact]
    public void Evaluate_WhenAuthorizationIsUnspecified_ReturnsNeedsReview()
    {
        var student = new StudentProfile();
        var opportunity = new Opportunity
        {
            WorkAuthorizationRequirement =
                WorkAuthorizationRequirement.AllowsCPT
        };
        var rule = new WorkAuthorizationEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }
}
