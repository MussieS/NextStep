using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class DeadlineItem
{
    public Opportunity Opportunity { get; set; } = new();

    public DateTime? DeadlineDate { get; set; }

    public int DaysRemaining { get; set; }

    public DeadlineUrgency Urgency { get; set; }
}
