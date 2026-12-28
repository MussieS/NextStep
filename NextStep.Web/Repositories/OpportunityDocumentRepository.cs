using Microsoft.EntityFrameworkCore;
using NextStep.Web.Data;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Repositories;

public class OpportunityDocumentRepository :
    IOpportunityDocumentRepository
{
    private readonly IDbContextFactory<NextStepDbContext> contextFactory;

    public OpportunityDocumentRepository(
        IDbContextFactory<NextStepDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    public async Task<List<OpportunityDocument>> GetForOpportunityAsync(
        int opportunityId)
    {
        using var context = contextFactory.CreateDbContext();

        return await context.OpportunityDocuments
            .Where(document => document.OpportunityId == opportunityId)
            .OrderBy(document => document.Title)
            .ToListAsync();
    }

    public async Task<OpportunityDocument?> GetByIdAsync(
        int id,
        int opportunityId)
    {
        using var context = contextFactory.CreateDbContext();

        return await context.OpportunityDocuments
            .FirstOrDefaultAsync(document =>
                document.Id == id &&
                document.OpportunityId == opportunityId);
    }

    public async Task AddAsync(OpportunityDocument document)
    {
        using var context = contextFactory.CreateDbContext();

        context.OpportunityDocuments.Add(document);

        await context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(OpportunityDocument document)
    {
        using var context = contextFactory.CreateDbContext();

        OpportunityDocument? existing =
            await context.OpportunityDocuments
                .FirstOrDefaultAsync(item =>
                    item.Id == document.Id &&
                    item.OpportunityId == document.OpportunityId);

        if (existing == null)
        {
            return false;
        }

        context.Entry(existing).CurrentValues.SetValues(document);

        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id, int opportunityId)
    {
        using var context = contextFactory.CreateDbContext();

        OpportunityDocument? document =
            await context.OpportunityDocuments
                .FirstOrDefaultAsync(item =>
                    item.Id == id &&
                    item.OpportunityId == opportunityId);

        if (document == null)
        {
            return false;
        }

        context.OpportunityDocuments.Remove(document);

        await context.SaveChangesAsync();

        return true;
    }
}
