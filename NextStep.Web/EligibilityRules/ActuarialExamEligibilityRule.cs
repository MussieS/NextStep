using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.EligibilityRules;

public class ActuarialExamEligibilityRule : IEligibilityRule
{
    public EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        if (!opportunity.MinimumActuarialExams.HasValue)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(ActuarialExamEligibilityRule),
                Status = EligibilityStatus.NeedsReview,
                Message = "The opportunity's minimum actuarial exam count "
                    + "is not specified. Additional verification is needed."
            };
        }

        int minimumExams = opportunity.MinimumActuarialExams.Value;

        if (student.ActuarialExamsPassed >= minimumExams)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(ActuarialExamEligibilityRule),
                Status = EligibilityStatus.Passed,
                Message = $"The student has passed "
                    + $"{student.ActuarialExamsPassed} actuarial exams, "
                    + $"meeting the minimum of {minimumExams}."
            };
        }

        return new EligibilityRuleResult
        {
            RuleName = nameof(ActuarialExamEligibilityRule),
            Status = EligibilityStatus.Failed,
            Message = $"The student has passed "
                + $"{student.ActuarialExamsPassed} actuarial exams, "
                + $"which is fewer than the required minimum of {minimumExams}."
        };
    }
}
