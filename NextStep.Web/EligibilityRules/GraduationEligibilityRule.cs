using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.EligibilityRules;

public class GraduationEligibilityRule : IEligibilityRule
{
    public EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        if (!student.GraduationDate.HasValue)
        {
            return ReviewResult(
                "The student's expected graduation date is missing.");
        }

        if (!opportunity.EarliestGraduationDate.HasValue &&
            !opportunity.LatestGraduationDate.HasValue)
        {
            return ReviewResult(
                "The opportunity's graduation date boundaries are missing.");
        }

        DateOnly studentDate =
            DateOnly.FromDateTime(student.GraduationDate.Value);
        DateOnly? earliestDate = opportunity.EarliestGraduationDate.HasValue
            ? DateOnly.FromDateTime(opportunity.EarliestGraduationDate.Value)
            : null;
        DateOnly? latestDate = opportunity.LatestGraduationDate.HasValue
            ? DateOnly.FromDateTime(opportunity.LatestGraduationDate.Value)
            : null;

        if (earliestDate.HasValue &&
            latestDate.HasValue &&
            earliestDate.Value > latestDate.Value)
        {
            return ReviewResult(
                "The opportunity's earliest graduation date is after its latest "
                    + "graduation date.");
        }

        if (earliestDate.HasValue && studentDate < earliestDate.Value)
        {
            return FailedResult(
                $"The student's graduation date of {studentDate:yyyy-MM-dd} "
                    + $"is before the earliest accepted date of "
                    + $"{earliestDate.Value:yyyy-MM-dd}.");
        }

        if (latestDate.HasValue && studentDate > latestDate.Value)
        {
            return FailedResult(
                $"The student's graduation date of {studentDate:yyyy-MM-dd} "
                    + $"is after the latest accepted date of "
                    + $"{latestDate.Value:yyyy-MM-dd}.");
        }

        return new EligibilityRuleResult
        {
            RuleName = nameof(GraduationEligibilityRule),
            Status = EligibilityStatus.Passed,
            Message = $"The student's graduation date of {studentDate:yyyy-MM-dd} "
                + "falls within the opportunity's accepted date range."
        };
    }

    private static EligibilityRuleResult ReviewResult(string reason)
    {
        return new EligibilityRuleResult
        {
            RuleName = nameof(GraduationEligibilityRule),
            Status = EligibilityStatus.NeedsReview,
            Message = reason + " Additional verification is needed."
        };
    }

    private static EligibilityRuleResult FailedResult(string message)
    {
        return new EligibilityRuleResult
        {
            RuleName = nameof(GraduationEligibilityRule),
            Status = EligibilityStatus.Failed,
            Message = message
        };
    }
}
