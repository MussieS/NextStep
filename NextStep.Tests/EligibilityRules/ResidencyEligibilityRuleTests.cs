using NextStep.Web.EligibilityRules;
using NextStep.Web.Enums;
using NextStep.Web.Models;

namespace NextStep.Tests.EligibilityRules;

public class ResidencyEligibilityRuleTests
{
    [Fact]
    public void Evaluate_WhenUsCitizenMeetsUsCitizenOnly_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            ResidencyStatus = ResidencyStatus.USCitizen
        };
        var opportunity = new Opportunity
        {
            ResidencyRequirement = ResidencyRequirement.USCitizenOnly
        };
        var rule = new ResidencyEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenPermanentResidentMeetsCombinedRequirement_ReturnsPassed()
    {
        var student = new StudentProfile
        {
            ResidencyStatus = ResidencyStatus.PermanentResident
        };
        var opportunity = new Opportunity
        {
            ResidencyRequirement =
                ResidencyRequirement.USCitizenOrPermanentResident
        };
        var rule = new ResidencyEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.Passed, result.Status);
    }

    [Fact]
    public void Evaluate_WhenInternationalStudentMeetsUsCitizenOnly_ReturnsFailed()
    {
        var student = new StudentProfile
        {
            ResidencyStatus = ResidencyStatus.InternationalStudent
        };
        var opportunity = new Opportunity
        {
            ResidencyRequirement = ResidencyRequirement.USCitizenOnly
        };
        var rule = new ResidencyEligibilityRule();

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
            ResidencyRequirement = ResidencyRequirement.NoRestriction
        };
        var rule = new ResidencyEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NotApplicable, result.Status);
    }

    [Fact]
    public void Evaluate_WhenRequirementIsUnspecified_ReturnsNeedsReview()
    {
        var student = new StudentProfile
        {
            ResidencyStatus = ResidencyStatus.USCitizen
        };
        var opportunity = new Opportunity();
        var rule = new ResidencyEligibilityRule();

        EligibilityRuleResult result =
            rule.Evaluate(student, opportunity);

        Assert.Equal(EligibilityStatus.NeedsReview, result.Status);
    }
}
