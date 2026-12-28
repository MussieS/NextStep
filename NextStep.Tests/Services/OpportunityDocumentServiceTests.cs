using NextStep.Web.Enums;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;
using NextStep.Web.Services;

namespace NextStep.Tests.Services;

public class OpportunityDocumentServiceTests
{
    [Fact]
    public async Task AddAsync_WhenTitleIsEmpty_ThrowsArgumentException()
    {
        var service = CreateService();
        var document = new OpportunityDocument
        {
            Title = " ",
            DocumentType = DocumentType.Resume
        };

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddAsync(1, document));
    }

    [Fact]
    public async Task AddAsync_WhenDocumentIsValid_AddsDocument()
    {
        var service = CreateService();
        var document = new OpportunityDocument
        {
            Title = "Resume",
            DocumentType = DocumentType.Resume
        };

        await service.AddAsync(1, document);
        List<OpportunityDocument> documents =
            await service.GetForOpportunityAsync(1);

        Assert.Single(documents);
        Assert.Equal("Resume", documents[0].Title);
        Assert.Equal(1, documents[0].OpportunityId);
    }

    [Fact]
    public async Task GetReadinessAsync_WhenDocumentIsReady_CountsAsCompleted()
    {
        var service = CreateService();
        await service.AddAsync(
            1,
            CreateDocument(
                "Resume",
                DocumentStatus.Ready,
                isRequired: true));

        DocumentReadiness readiness =
            await service.GetReadinessAsync(1);

        Assert.Equal(1, readiness.CompletedCount);
        Assert.Equal(100, readiness.Percentage);
    }

    [Fact]
    public async Task GetReadinessAsync_WhenDocumentIsSubmitted_CountsAsCompleted()
    {
        var service = CreateService();
        await service.AddAsync(
            1,
            CreateDocument(
                "Transcript",
                DocumentStatus.Submitted,
                isRequired: true));

        DocumentReadiness readiness =
            await service.GetReadinessAsync(1);

        Assert.Equal(1, readiness.CompletedCount);
        Assert.Equal(100, readiness.Percentage);
    }

    [Theory]
    [InlineData(DocumentStatus.InProgress)]
    [InlineData(DocumentStatus.NotStarted)]
    public async Task GetReadinessAsync_WhenDocumentIsIncomplete_CountsAsIncomplete(
        DocumentStatus status)
    {
        var service = CreateService();
        await service.AddAsync(
            1,
            CreateDocument(
                "Essay",
                status,
                isRequired: true));

        DocumentReadiness readiness =
            await service.GetReadinessAsync(1);

        Assert.Equal(0, readiness.CompletedCount);
        Assert.Equal(0, readiness.Percentage);
    }

    [Fact]
    public async Task GetReadinessAsync_WhenOptionalDocumentExists_DoesNotAffectPercentage()
    {
        var service = CreateService();
        await service.AddAsync(
            1,
            CreateDocument(
                "Required Resume",
                DocumentStatus.Ready,
                isRequired: true));
        await service.AddAsync(
            1,
            CreateDocument(
                "Optional Essay",
                DocumentStatus.NotStarted,
                isRequired: false));

        DocumentReadiness readiness =
            await service.GetReadinessAsync(1);

        Assert.Equal(1, readiness.RequiredCount);
        Assert.Equal(1, readiness.CompletedCount);
        Assert.Equal(100, readiness.Percentage);
    }

    [Fact]
    public async Task GetReadinessAsync_WhenNoRequiredDocumentsExist_ReturnsZeroSafely()
    {
        var service = CreateService();
        await service.AddAsync(
            1,
            CreateDocument(
                "Optional Essay",
                DocumentStatus.Ready,
                isRequired: false));

        DocumentReadiness readiness =
            await service.GetReadinessAsync(1);

        Assert.Equal(0, readiness.RequiredCount);
        Assert.Equal(0, readiness.CompletedCount);
        Assert.Equal(0, readiness.Percentage);
        Assert.False(readiness.HasRequiredDocuments);
    }

    [Fact]
    public async Task AddAsync_WhenMultipleRecommendationLettersAreAdded_TracksIndependently()
    {
        var service = CreateService();
        await service.AddAsync(
            1,
            CreateDocument(
                "Professor Recommendation",
                DocumentStatus.Ready,
                isRequired: true,
                DocumentType.RecommendationLetter));
        await service.AddAsync(
            1,
            CreateDocument(
                "Employer Recommendation",
                DocumentStatus.InProgress,
                isRequired: true,
                DocumentType.RecommendationLetter));

        List<OpportunityDocument> documents =
            await service.GetForOpportunityAsync(1);

        Assert.Equal(2, documents.Count);
        Assert.Equal(2, documents.Count(document =>
            document.DocumentType ==
            DocumentType.RecommendationLetter));
        Assert.Contains(documents, document =>
            document.Title == "Professor Recommendation");
        Assert.Contains(documents, document =>
            document.Title == "Employer Recommendation");
    }

    private static OpportunityDocumentService CreateService()
    {
        var opportunityRepository =
            new FakeOpportunityRepository();
        var opportunityService =
            new OpportunityService(opportunityRepository);
        var documentRepository =
            new FakeOpportunityDocumentRepository();

        return new OpportunityDocumentService(
            documentRepository,
            opportunityService);
    }

    private static OpportunityDocument CreateDocument(
        string title,
        DocumentStatus status,
        bool isRequired,
        DocumentType documentType = DocumentType.Other)
    {
        return new OpportunityDocument
        {
            Title = title,
            Status = status,
            IsRequired = isRequired,
            DocumentType = documentType
        };
    }

    private class FakeOpportunityRepository :
        IOpportunityRepository
    {
        public Task<List<Opportunity>> GetAllAsync()
        {
            return Task.FromResult(new List<Opportunity>());
        }

        public Task<Opportunity?> GetByIdAsync(int id)
        {
            return Task.FromResult<Opportunity?>(
                id == 1
                    ? new Opportunity { Id = 1, Title = "Test Opportunity" }
                    : null);
        }

        public Task AddAsync(Opportunity opportunity)
        {
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(Opportunity opportunity)
        {
            return Task.FromResult(false);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return Task.FromResult(false);
        }
    }

    private class FakeOpportunityDocumentRepository :
        IOpportunityDocumentRepository
    {
        private readonly List<OpportunityDocument> documents = new();
        private int nextId = 1;

        public Task<List<OpportunityDocument>> GetForOpportunityAsync(
            int opportunityId)
        {
            return Task.FromResult(documents
                .Where(document =>
                    document.OpportunityId == opportunityId)
                .ToList());
        }

        public Task<OpportunityDocument?> GetByIdAsync(
            int id,
            int opportunityId)
        {
            return Task.FromResult(documents.FirstOrDefault(document =>
                document.Id == id &&
                document.OpportunityId == opportunityId));
        }

        public Task AddAsync(OpportunityDocument document)
        {
            document.Id = nextId++;
            documents.Add(document);
            return Task.CompletedTask;
        }

        public Task<bool> UpdateAsync(OpportunityDocument document)
        {
            OpportunityDocument? existing = documents.FirstOrDefault(
                item =>
                    item.Id == document.Id &&
                    item.OpportunityId == document.OpportunityId);

            if (existing == null)
            {
                return Task.FromResult(false);
            }

            documents.Remove(existing);
            documents.Add(document);

            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id, int opportunityId)
        {
            OpportunityDocument? document = documents.FirstOrDefault(
                item =>
                    item.Id == id &&
                    item.OpportunityId == opportunityId);

            if (document == null)
            {
                return Task.FromResult(false);
            }

            documents.Remove(document);

            return Task.FromResult(true);
        }
    }
}
