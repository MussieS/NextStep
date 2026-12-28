using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Services;

public class EligibilityService
{
    private readonly List<IEligibilityRule> rules;

    public EligibilityService(IEnumerable<IEligibilityRule> rules)
    {
        this.rules = rules.ToList();
    }

    public EligibilityEvaluationResult Evaluate(
        StudentProfile student,
        Opportunity opportunity)
    {
        var results = rules
            .Select(rule => rule.Evaluate(student, opportunity))
            .ToList();

        EligibilityStatus overallStatus = DetermineOverallStatus(results);

        return new EligibilityEvaluationResult
        {
            OverallStatus = overallStatus,
            Results = results,
            Summary = CreateSummary(overallStatus, results)
        };
    }

    private static EligibilityStatus DetermineOverallStatus(
        List<EligibilityRuleResult> results)
    {
        // Apply the overall status priorities from highest to lowest.
        if (results.Any(result =>
            result.Status == EligibilityStatus.Failed))
        {
            return EligibilityStatus.Failed;
        }

        if (results.Any(result =>
            result.Status == EligibilityStatus.NeedsReview))
        {
            return EligibilityStatus.NeedsReview;
        }

        if (results.Any(result =>
            result.Status == EligibilityStatus.Passed) &&
            results.All(result =>
                result.Status == EligibilityStatus.Passed ||
                result.Status == EligibilityStatus.NotApplicable))
        {
            return EligibilityStatus.Passed;
        }

        return EligibilityStatus.NeedsReview;
    }

    private static string CreateSummary(
        EligibilityStatus overallStatus,
        List<EligibilityRuleResult> results)
    {
        int passedCount = results.Count(result =>
            result.Status == EligibilityStatus.Passed);
        int failedCount = results.Count(result =>
            result.Status == EligibilityStatus.Failed);
        int needsReviewCount = results.Count(result =>
            result.Status == EligibilityStatus.NeedsReview);
        int notApplicableCount = results.Count(result =>
            result.Status == EligibilityStatus.NotApplicable);

        string counts = $"{passedCount} passed, {failedCount} failed, "
            + $"{needsReviewCount} need review, "
            + $"{notApplicableCount} not applicable.";

        if (overallStatus == EligibilityStatus.Passed)
        {
            return $"Overall eligibility status: Passed. {counts} "
                + "This result reflects manually recorded requirements only "
                + "and is not proof of final eligibility.";
        }

        if (overallStatus == EligibilityStatus.Failed)
        {
            return $"Overall eligibility status: Failed. {counts} "
                + "One or more recorded requirements did not pass.";
        }

        if (results.Count == 0)
        {
            return "Overall eligibility status: NeedsReview. "
                + "No eligibility rules were registered.";
        }

        if (results.All(result =>
            result.Status == EligibilityStatus.NotApplicable))
        {
            return "Overall eligibility status: NeedsReview. "
                + "No eligibility rules were applicable, so additional review "
                + "is needed.";
        }

        return $"Overall eligibility status: NeedsReview. {counts} "
            + "Additional verification is needed.";
    }
}
