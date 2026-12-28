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

    public DbSet<OpportunityDocument> OpportunityDocuments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OpportunityDocument>()
            .HasOne(document => document.Opportunity)
            .WithMany(opportunity => opportunity.Documents)
            .HasForeignKey(document => document.OpportunityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}