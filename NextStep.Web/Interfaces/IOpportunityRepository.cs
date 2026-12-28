using NextStep.Web.Models;

namespace NextStep.Web.Interfaces;

public interface IOpportunityRepository
{
    Task<List<Opportunity>> GetAllAsync();

    Task<Opportunity?> GetByIdAsync(int id);

    Task AddAsync(Opportunity opportunity);

    Task<bool> UpdateAsync(Opportunity opportunity);

    Task<bool> DeleteAsync(int id);
}