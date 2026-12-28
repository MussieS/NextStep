using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NextStep.Web.Data;

namespace NextStep.Tests.IntegrationTests;

internal sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection connection;

    private TestDatabase(
        SqliteConnection connection,
        IDbContextFactory<NextStepDbContext> contextFactory)
    {
        this.connection = connection;
        ContextFactory = contextFactory;
    }

    public IDbContextFactory<NextStepDbContext> ContextFactory
    {
        get;
    }

    public static async Task<TestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection(
            "Data Source=:memory:");
        await connection.OpenAsync();

        DbContextOptions<NextStepDbContext> options =
            new DbContextOptionsBuilder<NextStepDbContext>()
                .UseSqlite(connection)
                .Options;

        var contextFactory =
            new TestDbContextFactory(options);

        await using var context =
            contextFactory.CreateDbContext();
        await context.Database.EnsureCreatedAsync();

        return new TestDatabase(connection, contextFactory);
    }

    public async ValueTask DisposeAsync()
    {
        await connection.DisposeAsync();
    }

    private sealed class TestDbContextFactory :
        IDbContextFactory<NextStepDbContext>
    {
        private readonly DbContextOptions<NextStepDbContext> options;

        public TestDbContextFactory(
            DbContextOptions<NextStepDbContext> options)
        {
            this.options = options;
        }

        public NextStepDbContext CreateDbContext()
        {
            return new NextStepDbContext(options);
        }
    }
}
