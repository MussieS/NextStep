using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Services;

public class OpportunityService
{
    private readonly IOpportunityRepository repository;

    public OpportunityService(IOpportunityRepository repository)
    {
        this.repository = repository;
    }

    public async Task<List<Opportunity>> GetAllAsync()
    {
        return await repository.GetAllAsync();
    }

    public async Task<Opportunity?> GetByIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Opportunity opportunity)
    {
        ValidateOpportunity(opportunity);

        await repository.AddAsync(opportunity);
    }

    public async Task<bool> UpdateAsync(Opportunity opportunity)
    {
        ValidateOpportunity(opportunity);

        return await repository.UpdateAsync(opportunity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await repository.DeleteAsync(id);
    }

    // Validate information before saving.
    private void ValidateOpportunity(Opportunity opportunity)
    {
        if (string.IsNullOrWhiteSpace(opportunity.Title))
        {
            throw new ArgumentException("Title is required.");
        }

        if (string.IsNullOrWhiteSpace(opportunity.Organization))
        {
            throw new ArgumentException("Organization is required.");
        }
    }
}