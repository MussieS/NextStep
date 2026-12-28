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

        if (opportunity.MinimumGPA.HasValue &&
            (!double.IsFinite(opportunity.MinimumGPA.Value) ||
             opportunity.MinimumGPA.Value < 0 ||
             opportunity.MinimumGPA.Value > 4.0))
        {
            throw new ArgumentException(
                "Minimum GPA must be between 0 and 4.0.");
        }

        if (opportunity.MinimumActuarialExams.HasValue &&
            opportunity.MinimumActuarialExams.Value < 0)
        {
            throw new ArgumentException(
                "Minimum actuarial exams cannot be negative.");
        }

        if (opportunity.EarliestGraduationDate.HasValue &&
            opportunity.LatestGraduationDate.HasValue &&
            opportunity.EarliestGraduationDate.Value.Date >
            opportunity.LatestGraduationDate.Value.Date)
        {
            throw new ArgumentException(
                "Earliest graduation date cannot be after the latest graduation date.");
        }

    }
}