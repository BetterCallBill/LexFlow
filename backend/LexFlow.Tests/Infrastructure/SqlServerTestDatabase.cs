using LexFlow.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace LexFlow.Tests.Infrastructure;

/// <summary>
/// xUnit class fixture that creates a brand-new SQL Server database for one test class,
/// applies the real EF Core migrations to it, and drops it at the end.
/// </summary>
/// <remarks>
/// Needs the local SQL Server from compose.yaml to be running. The server address and
/// credentials come from the API's user secrets (ConnectionStrings:LexFlow) or the
/// ConnectionStrings__LexFlow environment variable; only the database name is replaced.
/// No seed data is inserted: each test arranges its own rows (deterministic tests).
/// </remarks>
public sealed class SqlServerTestDatabase : IAsyncLifetime
{
    private readonly string _connectionString;

    public SqlServerTestDatabase()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var baseConnectionString = configuration.GetConnectionString("LexFlow")
            ?? throw new InvalidOperationException(
                "Connection string 'LexFlow' not found for integration tests. " +
                "Set it in the API's user secrets or the ConnectionStrings__LexFlow environment variable.");

        _connectionString = new SqlConnectionStringBuilder(baseConnectionString)
        {
            InitialCatalog = $"LexFlow_Tests_{Guid.NewGuid():N}",
        }.ConnectionString;
    }

    /// <summary>Creates a new context. Use a fresh one for Arrange and for Act/Assert.</summary>
    public LexFlowDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<LexFlowDbContext>().UseSqlServer(_connectionString).Options);

    /// <summary>Deletes all rows (children first) so each test starts from empty tables.</summary>
    public async Task ResetAsync()
    {
        await using var db = CreateContext();
        await db.ActivityEvents.ExecuteDeleteAsync();
        await db.Deadlines.ExecuteDeleteAsync();
        await db.MatterTasks.ExecuteDeleteAsync();
        await db.Matters.ExecuteDeleteAsync();
    }

    public async Task InitializeAsync()
    {
        await using var db = CreateContext();
        // MigrateAsync (not EnsureCreated): the tests check the schema your migrations really produce.
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await using var db = CreateContext();
        await db.Database.EnsureDeletedAsync();
    }
}
