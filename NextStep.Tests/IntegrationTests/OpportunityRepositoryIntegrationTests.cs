using NextStep.Web.Enums;
using NextStep.Web.Models;
using NextStep.Web.Repositories;

namespace NextStep.Tests.IntegrationTests;

public class OpportunityRepositoryIntegrationTests
{
    [Fact]
    public async Task AddAsync_WhenOpportunityIsValid_CreatesOpportunity()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new OpportunityRepository(database.ContextFactory);
        var opportunity = CreateOpportunity("Scholarship");

        await repository.AddAsync(opportunity);

        Assert.True(opportunity.Id > 0);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOpportunityExists_ReturnsOpportunity()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new OpportunityRepository(database.ContextFactory);
        var opportunity = CreateOpportunity("Internship");
        await repository.AddAsync(opportunity);

        Opportunity? result =
            await repository.GetByIdAsync(opportunity.Id);

        Assert.NotNull(result);
        Assert.Equal("Internship", result.Title);
    }

    [Fact]
    public async Task GetAllAsync_WhenOpportunitiesExist_ReturnsAll()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new OpportunityRepository(database.ContextFactory);
        await repository.AddAsync(CreateOpportunity("One"));
        await repository.AddAsync(CreateOpportunity("Two"));

        List<Opportunity> results =
            await repository.GetAllAsync();

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public async Task UpdateAsync_WhenStatusChanges_UpdatesOpportunity()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new OpportunityRepository(database.ContextFactory);
        var opportunity = CreateOpportunity("Update Test");
        await repository.AddAsync(opportunity);
        opportunity.Title = "Updated Title";
        opportunity.Status = ApplicationStatus.Interview;

        bool updated = await repository.UpdateAsync(opportunity);
        Opportunity? result =
            await repository.GetByIdAsync(opportunity.Id);

        Assert.True(updated);
        Assert.NotNull(result);
        Assert.Equal("Updated Title", result.Title);
        Assert.Equal(ApplicationStatus.Interview, result.Status);
    }

    [Fact]
    public async Task DeleteAsync_WhenOpportunityExists_DeletesOpportunity()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new OpportunityRepository(database.ContextFactory);
        var opportunity = CreateOpportunity("Delete Test");
        await repository.AddAsync(opportunity);

        bool deleted =
            await repository.DeleteAsync(opportunity.Id);
        Opportunity? result =
            await repository.GetByIdAsync(opportunity.Id);

        Assert.True(deleted);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOpportunityDoesNotExist_ReturnsNull()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new OpportunityRepository(database.ContextFactory);

        Opportunity? result =
            await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    private static Opportunity CreateOpportunity(string title)
    {
        return new Opportunity
        {
            Title = title,
            Organization = "Test Organization",
            Type = OpportunityType.Scholarship,
            Status = ApplicationStatus.NotApplied
        };
    }
}
