using Microsoft.EntityFrameworkCore;
using NextStep.Web.Models;

namespace NextStep.Web.Data;

public class NextStepDbContext : DbContext
{
    public NextStepDbContext(
        DbContextOptions<NextStepDbContext> options)
        : base(options)
    {
    }

    public DbSet<Opportunity> Opportunities { get; set; }

    public DbSet<StudentProfile> StudentProfiles { get; set; }
}