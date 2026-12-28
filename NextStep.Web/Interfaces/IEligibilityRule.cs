using NextStep.Web.Models;

namespace NextStep.Web.Interfaces;

public interface IEligibilityRule
{
    EligibilityRuleResult Evaluate(
        StudentProfile student,
        Opportunity opportunity);
}
