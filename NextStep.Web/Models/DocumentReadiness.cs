namespace NextStep.Web.Models;

public class DocumentReadiness
{
    public int RequiredCount { get; set; }

    public int CompletedCount { get; set; }

    public int Percentage { get; set; }

    public bool HasRequiredDocuments => RequiredCount > 0;
}
