using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Services;

public class OpportunityDocumentService
{
    private readonly IOpportunityDocumentRepository repository;
    private readonly OpportunityService opportunityService;

    public OpportunityDocumentService(
        IOpportunityDocumentRepository repository,
        OpportunityService opportunityService)
    {
        this.repository = repository;
        this.opportunityService = opportunityService;
    }

    public async Task<List<OpportunityDocument>> GetForOpportunityAsync(
        int opportunityId)
    {
        await ValidateOpportunityAsync(opportunityId);

        return await repository.GetForOpportunityAsync(opportunityId);
    }

    public async Task<OpportunityDocument?> GetByIdAsync(
        int id,
        int opportunityId)
    {
        await ValidateOpportunityAsync(opportunityId);

        return await repository.GetByIdAsync(id, opportunityId);
    }

    public async Task AddAsync(
        int opportunityId,
        OpportunityDocument document)
    {
        await ValidateOpportunityAsync(opportunityId);
        ValidateDocument(document);

        document.OpportunityId = opportunityId;

        await repository.AddAsync(document);
    }

    public async Task<bool> UpdateAsync(
        int opportunityId,
        OpportunityDocument document)
    {
        await ValidateOpportunityAsync(opportunityId);
        ValidateDocument(document);

        if (document.OpportunityId != opportunityId)
        {
            throw new ArgumentException(
                "The document does not belong to the selected opportunity.");
        }

        return await repository.UpdateAsync(document);
    }

    public async Task<bool> DeleteAsync(int id, int opportunityId)
    {
        await ValidateOpportunityAsync(opportunityId);

        return await repository.DeleteAsync(id, opportunityId);
    }

    public async Task<DocumentReadiness> GetReadinessAsync(
        int opportunityId)
    {
        List<OpportunityDocument> documents =
            await GetForOpportunityAsync(opportunityId);
        List<OpportunityDocument> requiredDocuments = documents
            .Where(document => document.IsRequired)
            .ToList();

        int completedCount = requiredDocuments.Count(document =>
            document.Status == DocumentStatus.Ready ||
            document.Status == DocumentStatus.Submitted);

        int percentage = requiredDocuments.Count == 0
            ? 0
            : completedCount * 100 / requiredDocuments.Count;

        return new DocumentReadiness
        {
            RequiredCount = requiredDocuments.Count,
            CompletedCount = completedCount,
            Percentage = percentage
        };
    }

    private async Task ValidateOpportunityAsync(int opportunityId)
    {
        Opportunity? opportunity =
            await opportunityService.GetByIdAsync(opportunityId);

        if (opportunity == null)
        {
            throw new ArgumentException(
                "The selected opportunity does not exist.");
        }
    }

    private static void ValidateDocument(OpportunityDocument document)
    {
        if (string.IsNullOrWhiteSpace(document.Title))
        {
            throw new ArgumentException(
                "Document title is required.");
        }

        if (!Enum.IsDefined(
            typeof(DocumentType),
            document.DocumentType))
        {
            throw new ArgumentException(
                "Document type is invalid.");
        }

        if (!Enum.IsDefined(
            typeof(DocumentStatus),
            document.Status))
        {
            throw new ArgumentException(
                "Document status is invalid.");
        }
    }
}
