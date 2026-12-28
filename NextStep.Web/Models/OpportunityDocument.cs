using NextStep.Web.Enums;

namespace NextStep.Web.Models;

public class OpportunityDocument
{
    public int Id { get; set; }

    public int OpportunityId { get; set; }

    public Opportunity Opportunity { get; set; } = null!;

    public string Title { get; set; } = string.Empty;

    public DocumentType DocumentType { get; set; }

    public DocumentStatus Status { get; set; }
        = DocumentStatus.NotStarted;

    public bool IsRequired { get; set; } = true;

    public DateTime? DueDate { get; set; }

    public string Notes { get; set; } = string.Empty;
}
