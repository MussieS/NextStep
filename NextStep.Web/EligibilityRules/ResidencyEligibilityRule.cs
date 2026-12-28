using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.EligibilityRules;

public class ResidencyEligibilityRule : IEligibilityRule
{
    public EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        if (opportunity.ResidencyRequirement ==
            ResidencyRequirement.NoRestriction)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(ResidencyEligibilityRule),
                Status = EligibilityStatus.NotApplicable,
                Message = "The opportunity has no residency restriction."
            };
        }

        if (opportunity.ResidencyRequirement ==
            ResidencyRequirement.NotSpecified)
        {
            return ReviewResult(
                "The opportunity's residency requirement is not specified.");
        }

        if (student.ResidencyStatus == ResidencyStatus.NotSpecified ||
            student.ResidencyStatus == ResidencyStatus.Other ||
            !Enum.IsDefined(
                typeof(ResidencyStatus),
                student.ResidencyStatus))
        {
            return ReviewResult(
                "The student's residency status is unspecified or unknown.");
        }

        bool passes = opportunity.ResidencyRequirement switch
        {
            ResidencyRequirement.USCitizenOnly =>
                student.ResidencyStatus == ResidencyStatus.USCitizen,
            ResidencyRequirement.USCitizenOrPermanentResident =>
                student.ResidencyStatus == ResidencyStatus.USCitizen ||
                student.ResidencyStatus == ResidencyStatus.PermanentResident,
            _ => false
        };

        if (opportunity.ResidencyRequirement is not
            ResidencyRequirement.USCitizenOnly and not
            ResidencyRequirement.USCitizenOrPermanentResident)
        {
            return ReviewResult(
                "The opportunity's residency requirement is unknown.");
        }

        if (passes)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(ResidencyEligibilityRule),
                Status = EligibilityStatus.Passed,
                Message = $"The student's residency status of "
                    + $"{student.ResidencyStatus} meets the opportunity's "
                    + $"{opportunity.ResidencyRequirement} requirement."
            };
        }

        return new EligibilityRuleResult
        {
            RuleName = nameof(ResidencyEligibilityRule),
            Status = EligibilityStatus.Failed,
            Message = $"The student's residency status of "
                + $"{student.ResidencyStatus} does not meet the opportunity's "
                + $"{opportunity.ResidencyRequirement} requirement."
        };
    }

    private static EligibilityRuleResult ReviewResult(string reason)
    {
        return new EligibilityRuleResult
        {
            RuleName = nameof(ResidencyEligibilityRule),
            Status = EligibilityStatus.NeedsReview,
            Message = reason + " Additional verification is needed."
        };
    }
}
