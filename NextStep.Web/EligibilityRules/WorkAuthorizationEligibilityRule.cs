using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.EligibilityRules;

public class WorkAuthorizationEligibilityRule : IEligibilityRule
{
    public EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        if (opportunity.WorkAuthorizationRequirement ==
            WorkAuthorizationRequirement.NoRestriction)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(WorkAuthorizationEligibilityRule),
                Status = EligibilityStatus.NotApplicable,
                Message = "The opportunity has no work authorization restriction."
            };
        }

        if (opportunity.WorkAuthorizationRequirement ==
            WorkAuthorizationRequirement.NotSpecified)
        {
            return ReviewResult(
                "The opportunity's work authorization requirement is not specified.");
        }

        if (student.WorkAuthorization == WorkAuthorization.NotSpecified ||
            student.WorkAuthorization == WorkAuthorization.Other ||
            !Enum.IsDefined(
                typeof(WorkAuthorization),
                student.WorkAuthorization))
        {
            return ReviewResult(
                "The student's work authorization is unspecified or unknown.");
        }

        // Employer policy compatibility does not prove that CPT was granted.
        if (student.WorkAuthorization == WorkAuthorization.RequiresCPT &&
            opportunity.WorkAuthorizationRequirement is
                WorkAuthorizationRequirement.AllowsCPT or
                WorkAuthorizationRequirement.AllowsCPTOrOPT)
        {
            return ReviewResult(
                "The employer's recorded policy allows CPT, but the student's "
                    + "actual CPT authorization still requires verification.");
        }

        // Employer policy compatibility does not prove that OPT was granted.
        if (student.WorkAuthorization == WorkAuthorization.RequiresOPT &&
            opportunity.WorkAuthorizationRequirement is
                WorkAuthorizationRequirement.AllowsOPT or
                WorkAuthorizationRequirement.AllowsCPTOrOPT)
        {
            return ReviewResult(
                "The employer's recorded policy allows OPT, but the student's "
                    + "actual OPT authorization still requires verification.");
        }

        bool passes = opportunity.WorkAuthorizationRequirement switch
        {
            WorkAuthorizationRequirement.UnrestrictedOnly =>
                student.WorkAuthorization == WorkAuthorization.Unrestricted,
            WorkAuthorizationRequirement.AllowsCPT =>
                student.WorkAuthorization == WorkAuthorization.Unrestricted,
            WorkAuthorizationRequirement.AllowsOPT =>
                student.WorkAuthorization == WorkAuthorization.Unrestricted,
            WorkAuthorizationRequirement.AllowsCPTOrOPT =>
                student.WorkAuthorization == WorkAuthorization.Unrestricted,
            _ => false
        };

        if (opportunity.WorkAuthorizationRequirement is not
            WorkAuthorizationRequirement.UnrestrictedOnly and not
            WorkAuthorizationRequirement.AllowsCPT and not
            WorkAuthorizationRequirement.AllowsOPT and not
            WorkAuthorizationRequirement.AllowsCPTOrOPT)
        {
            return ReviewResult(
                "The opportunity's work authorization requirement is unknown.");
        }

        if (passes)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(WorkAuthorizationEligibilityRule),
                Status = EligibilityStatus.Passed,
                Message = $"The student's work authorization category of "
                    + $"{student.WorkAuthorization} meets the opportunity's "
                    + $"{opportunity.WorkAuthorizationRequirement} requirement."
            };
        }

        return new EligibilityRuleResult
        {
            RuleName = nameof(WorkAuthorizationEligibilityRule),
            Status = EligibilityStatus.Failed,
            Message = $"The student's work authorization category of "
                + $"{student.WorkAuthorization} does not meet the opportunity's "
                + $"{opportunity.WorkAuthorizationRequirement} requirement."
        };
    }

    private static EligibilityRuleResult ReviewResult(string reason)
    {
        return new EligibilityRuleResult
        {
            RuleName = nameof(WorkAuthorizationEligibilityRule),
            Status = EligibilityStatus.NeedsReview,
            Message = reason + " Additional verification is needed."
        };
    }
}
