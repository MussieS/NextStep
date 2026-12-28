using NextStep.Web.Models;

namespace NextStep.Web.Interfaces;

public interface IOpportunityDocumentRepository
{
    Task<List<OpportunityDocument>> GetForOpportunityAsync(
        int opportunityId);

    Task<OpportunityDocument?> GetByIdAsync(
        int id,
        int opportunityId);

    Task AddAsync(OpportunityDocument document);

    Task<bool> UpdateAsync(OpportunityDocument document);

    Task<bool> DeleteAsync(int id, int opportunityId);
}
