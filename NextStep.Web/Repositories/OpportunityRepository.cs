using Microsoft.EntityFrameworkCore;
using NextStep.Web.Data;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Repositories;

public class OpportunityRepository : IOpportunityRepository
{
    private readonly IDbContextFactory<NextStepDbContext> contextFactory;

    public OpportunityRepository(
        IDbContextFactory<NextStepDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    // Retrieve all opportunities.
    public async Task<List<Opportunity>> GetAllAsync()
    {
        using var context = contextFactory.CreateDbContext();

        return await context.Opportunities.ToListAsync();
    }

    // Retrieve an opportunity by its ID.
    public async Task<Opportunity?> GetByIdAsync(int id)
    {
        using var context = contextFactory.CreateDbContext();

        return await context.Opportunities.FindAsync(id);
    }

    // Add a new opportunity.
    public async Task AddAsync(Opportunity opportunity)
    {
        using var context = contextFactory.CreateDbContext();

        context.Opportunities.Add(opportunity);

        await context.SaveChangesAsync();
    }

    // Update an existing opportunity.
    public async Task<bool> UpdateAsync(Opportunity opportunity)
    {
        using var context = contextFactory.CreateDbContext();

        var existing = await context.Opportunities
            .FindAsync(opportunity.Id);

        if (existing == null)
        {
            return false;
        }

        context.Entry(existing).CurrentValues.SetValues(opportunity);

        await context.SaveChangesAsync();

        return true;
    }

    // Delete an opportunity by its ID.
    public async Task<bool> DeleteAsync(int id)
    {
        using var context = contextFactory.CreateDbContext();

        var opportunity = await context.Opportunities.FindAsync(id);

        if (opportunity == null)
        {
            return false;
        }

        context.Opportunities.Remove(opportunity);

        await context.SaveChangesAsync();

        return true;
    }
}