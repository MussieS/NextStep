using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.EligibilityRules;

public class MajorEligibilityRule : IEligibilityRule
{
    public EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        if (string.IsNullOrWhiteSpace(opportunity.EligibleMajors))
        {
            return ReviewResult(
                "The opportunity's eligible majors are missing.");
        }

        string[] acceptedMajors = opportunity.EligibleMajors.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (acceptedMajors.Length == 0)
        {
            return ReviewResult(
                "The opportunity's eligible majors are missing.");
        }

        bool hasPrimaryMajor = !string.IsNullOrWhiteSpace(student.PrimaryMajor);
        bool hasSecondaryMajor =
            !string.IsNullOrWhiteSpace(student.SecondaryMajor);

        if (!hasPrimaryMajor && !hasSecondaryMajor)
        {
            return ReviewResult(
                "The student's primary and secondary majors are missing.");
        }

        bool primaryMatches = hasPrimaryMajor &&
            MatchesAcceptedMajor(student.PrimaryMajor, acceptedMajors);
        bool secondaryMatches = hasSecondaryMajor &&
            MatchesAcceptedMajor(student.SecondaryMajor, acceptedMajors);

        if (primaryMatches || secondaryMatches)
        {
            return new EligibilityRuleResult
            {
                RuleName = nameof(MajorEligibilityRule),
                Status = EligibilityStatus.Passed,
                Message = "The student's primary or secondary major "
                    + "matches one of the opportunity's eligible majors."
            };
        }

        if (!hasPrimaryMajor || !hasSecondaryMajor)
        {
            return ReviewResult(
                "One of the student's majors is missing, so a complete "
                    + "major comparison cannot be made.");
        }

        return new EligibilityRuleResult
        {
            RuleName = nameof(MajorEligibilityRule),
            Status = EligibilityStatus.Failed,
            Message = "Neither the student's primary major nor secondary major "
                + "matches the opportunity's eligible majors."
        };
    }

    private static bool MatchesAcceptedMajor(
        string studentMajor,
        string[] acceptedMajors)
    {
        return acceptedMajors.Any(acceptedMajor =>
            string.Equals(
                studentMajor.Trim(),
                acceptedMajor,
                StringComparison.OrdinalIgnoreCase));
    }

    private static EligibilityRuleResult ReviewResult(string reason)
    {
        return new EligibilityRuleResult
        {
            RuleName = nameof(MajorEligibilityRule),
            Status = EligibilityStatus.NeedsReview,
            Message = reason + " Additional verification is needed."
        };
    }
}
