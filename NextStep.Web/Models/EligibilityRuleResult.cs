using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class EligibilityRuleResult
{
    public string RuleName { get; set; } = string.Empty;

    public EligibilityStatus Status { get; set; }

    public string Message { get; set; } = string.Empty;
}
