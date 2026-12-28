using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class EligibilityEvaluationResult
{
    public EligibilityStatus OverallStatus { get; set; }

    public List<EligibilityRuleResult> Results { get; set; } = new();

    public int PassedCount =>
        Results.Count(result => result.Status == EligibilityStatus.Passed);

    public int FailedCount =>
        Results.Count(result => result.Status == EligibilityStatus.Failed);

    public int NeedsReviewCount =>
        Results.Count(result =>
            result.Status == EligibilityStatus.NeedsReview);

    public int NotApplicableCount =>
        Results.Count(result =>
            result.Status == EligibilityStatus.NotApplicable);

    public string Summary { get; set; } = string.Empty;
}
