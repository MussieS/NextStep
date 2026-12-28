using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.EligibilityRules;

public class GpaEligibilityRule : IEligibilityRule
{
    public EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        if (!student.GPA.HasValue ||
            !double.IsFinite(student.GPA.Value) ||
            !opportunity.MinimumGPA.HasValue ||
            !double.IsFinite(opportunity.MinimumGPA.Value))
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(GpaEligibilityRule),
                Status = EligibilityStatus.NeedsReview,
                Message = "The student's GPA or the opportunity's minimum GPA "
                    + "is missing or invalid. Additional verification is needed."
            };
        }

        if (student.GPA.Value >= opportunity.MinimumGPA.Value)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(GpaEligibilityRule),
                Status = EligibilityStatus.Passed,
                Message = $"The student's GPA of {student.GPA.Value:F2} "
                    + $"meets the minimum GPA of {opportunity.MinimumGPA.Value:F2}."
            };
        }

        return new EligibilityRuleResult
        {
            RuleName = nameof(GpaEligibilityRule),
            Status = EligibilityStatus.Failed,
            Message = $"The student's GPA of {student.GPA.Value:F2} "
                + $"is below the minimum GPA of {opportunity.MinimumGPA.Value:F2}."
        };
    }
}
