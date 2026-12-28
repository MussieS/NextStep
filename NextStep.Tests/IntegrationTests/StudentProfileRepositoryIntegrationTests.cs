using Microsoft.EntityFrameworkCore;
using NextStep.Web.Models;
using NextStep.Web.Repositories;

namespace NextStep.Tests.IntegrationTests;

public class StudentProfileRepositoryIntegrationTests
{
    [Fact]
    public async Task SaveAsync_WhenProfileDoesNotExist_CreatesProfile()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new StudentProfileRepository(database.ContextFactory);
        var profile = new StudentProfile
        {
            FullName = "Test Student",
            University = "Test University",
            PrimaryMajor = "Mathematics"
        };

        await repository.SaveAsync(profile);

        Assert.True(profile.Id > 0);
    }

    [Fact]
    public async Task GetAsync_WhenProfileWasSaved_ReturnsProfile()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new StudentProfileRepository(database.ContextFactory);
        var profile = new StudentProfile
        {
            FullName = "Test Student",
            University = "Test University",
            PrimaryMajor = "Mathematics"
        };
        await repository.SaveAsync(profile);

        StudentProfile? result = await repository.GetAsync();

        Assert.NotNull(result);
        Assert.Equal("Test Student", result.FullName);
    }

    [Fact]
    public async Task SaveAsync_WhenProfileExists_UpdatesWithoutDuplicate()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository =
            new StudentProfileRepository(database.ContextFactory);
        var firstProfile = new StudentProfile
        {
            FullName = "Original Name",
            University = "Original University",
            PrimaryMajor = "Mathematics"
        };
        await repository.SaveAsync(firstProfile);

        var updatedProfile = new StudentProfile
        {
            FullName = "Updated Name",
            University = "Updated University",
            PrimaryMajor = "Statistics"
        };
        await repository.SaveAsync(updatedProfile);

        StudentProfile? savedProfile =
            await repository.GetAsync();
        await using var context =
            database.ContextFactory.CreateDbContext();
        int profileCount =
            await context.StudentProfiles.CountAsync();

        Assert.NotNull(savedProfile);
        Assert.Equal("Updated Name", savedProfile.FullName);
        Assert.Equal("Updated University", savedProfile.University);
        Assert.Equal("Statistics", savedProfile.PrimaryMajor);
        Assert.Equal(1, profileCount);
    }
}
