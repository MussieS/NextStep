using Microsoft.EntityFrameworkCore;
using NextStep.Web.Data;
using NextStep.Web.Interfaces;
using NextStep.Web.Models;

namespace NextStep.Web.Repositories;

public class StudentProfileRepository : IStudentProfileRepository
{
    private readonly IDbContextFactory<NextStepDbContext> contextFactory;

    public StudentProfileRepository(
        IDbContextFactory<NextStepDbContext> contextFactory)
    {
        this.contextFactory = contextFactory;
    }

    // Retrieve the saved student profile.
    public async Task<StudentProfile?> GetAsync()
    {
        using var context = contextFactory.CreateDbContext();

        return await context.StudentProfiles
            .OrderBy(profile => profile.Id)
            .FirstOrDefaultAsync();
    }

    // Create or update a student profile.
    public async Task SaveAsync(StudentProfile profile)
    {
        using var context = contextFactory.CreateDbContext();

        var existingProfile = await context.StudentProfiles
            .OrderBy(student => student.Id)
            .FirstOrDefaultAsync();

        if (existingProfile == null)
        {
            // No profile exists, so create one.
            context.StudentProfiles.Add(profile);
        }
        else
        {
            // Preserve the existing profile ID.
            profile.Id = existingProfile.Id;

            // Update the existing profile.
            context.Entry(existingProfile)
                .CurrentValues.SetValues(profile);
        }

        await context.SaveChangesAsync();
    }
}