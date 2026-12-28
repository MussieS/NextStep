using Microsoft.EntityFrameworkCore;
using NextStep.Web.Enums;
using NextStep.Web.Models;
using NextStep.Web.Repositories;

namespace NextStep.Tests.IntegrationTests;

public class OpportunityDocumentRepositoryIntegrationTests
{
    [Fact]
    public async Task AddAsync_WhenDocumentsAreAdded_CreatesDocuments()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity opportunity = await AddOpportunity(database);
        var repository =
            new OpportunityDocumentRepository(database.ContextFactory);
        var document = CreateDocument(
            opportunity.Id,
            "Resume");

        await repository.AddAsync(document);

        Assert.True(document.Id > 0);
    }

    [Fact]
    public async Task GetForOpportunityAsync_WhenDocumentsExist_ReturnsOnlyMatchingOpportunity()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity firstOpportunity =
            await AddOpportunity(database, "First");
        Opportunity secondOpportunity =
            await AddOpportunity(database, "Second");
        var repository =
            new OpportunityDocumentRepository(database.ContextFactory);
        await repository.AddAsync(CreateDocument(
            firstOpportunity.Id,
            "First Resume"));
        await repository.AddAsync(CreateDocument(
            secondOpportunity.Id,
            "Second Resume"));

        List<OpportunityDocument> result =
            await repository.GetForOpportunityAsync(
                firstOpportunity.Id);

        Assert.Single(result);
        Assert.Equal("First Resume", result[0].Title);
    }

    [Fact]
    public async Task UpdateAsync_WhenStatusChanges_UpdatesDocument()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity opportunity = await AddOpportunity(database);
        var repository =
            new OpportunityDocumentRepository(database.ContextFactory);
        var document = CreateDocument(
            opportunity.Id,
            "Transcript");
        await repository.AddAsync(document);
        document.Status = DocumentStatus.Ready;

        bool updated = await repository.UpdateAsync(document);
        OpportunityDocument? result =
            await repository.GetByIdAsync(
                document.Id,
                opportunity.Id);

        Assert.True(updated);
        Assert.NotNull(result);
        Assert.Equal(DocumentStatus.Ready, result.Status);
    }

    [Fact]
    public async Task DeleteAsync_WhenDocumentExists_DeletesDocument()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity opportunity = await AddOpportunity(database);
        var repository =
            new OpportunityDocumentRepository(database.ContextFactory);
        var document = CreateDocument(
            opportunity.Id,
            "Essay");
        await repository.AddAsync(document);

        bool deleted = await repository.DeleteAsync(
            document.Id,
            opportunity.Id);
        OpportunityDocument? result =
            await repository.GetByIdAsync(
                document.Id,
                opportunity.Id);

        Assert.True(deleted);
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOpportunityIdDoesNotMatch_ReturnsNull()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity firstOpportunity =
            await AddOpportunity(database, "First");
        Opportunity secondOpportunity =
            await AddOpportunity(database, "Second");
        var repository =
            new OpportunityDocumentRepository(database.ContextFactory);
        var document = CreateDocument(
            firstOpportunity.Id,
            "Resume");
        await repository.AddAsync(document);

        OpportunityDocument? result =
            await repository.GetByIdAsync(
                document.Id,
                secondOpportunity.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenOpportunityIsDeleted_CascadesToDocuments()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity opportunity = await AddOpportunity(database);
        var documentRepository =
            new OpportunityDocumentRepository(database.ContextFactory);
        await documentRepository.AddAsync(CreateDocument(
            opportunity.Id,
            "Resume"));
        var opportunityRepository =
            new OpportunityRepository(database.ContextFactory);

        await opportunityRepository.DeleteAsync(opportunity.Id);

        await using var context =
            database.ContextFactory.CreateDbContext();
        int documentCount =
            await context.OpportunityDocuments.CountAsync();

        Assert.Equal(0, documentCount);
    }

    [Fact]
    public async Task AddAsync_WhenDocumentIsCreated_DoesNotCreateOpportunity()
    {
        await using var database = await TestDatabase.CreateAsync();
        Opportunity opportunity = await AddOpportunity(database);
        var repository =
            new OpportunityDocumentRepository(database.ContextFactory);

        await repository.AddAsync(CreateDocument(
            opportunity.Id,
            "Resume"));

        await using var context =
            database.ContextFactory.CreateDbContext();
        int opportunityCount =
            await context.Opportunities.CountAsync();

        Assert.Equal(1, opportunityCount);
    }

    private static async Task<Opportunity> AddOpportunity(
        TestDatabase database,
        string title = "Test Opportunity")
    {
        var repository =
            new OpportunityRepository(database.ContextFactory);
        var opportunity = new Opportunity
        {
            Title = title,
            Organization = "Test Organization",
            Type = OpportunityType.Scholarship,
            Status = ApplicationStatus.NotApplied
        };
        await repository.AddAsync(opportunity);
        return opportunity;
    }

    private static OpportunityDocument CreateDocument(
        int opportunityId,
        string title)
    {
        return new OpportunityDocument
        {
            OpportunityId = opportunityId,
            Title = title,
            DocumentType = DocumentType.Resume,
            Status = DocumentStatus.NotStarted,
            IsRequired = true
        };
    }
}
