using LexFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LexFlow.Tests.Infrastructure;

/// <summary>
/// Integration tests (real SQL Server) for Exercises 1 and 2: the database itself must reject bad data,
/// even if application code has a bug.
/// Prerequisite: Exercise 4 (a migration exists) and SQL Server is running.
/// </summary>
public sealed class SchemaConstraintTests(SqlServerTestDatabase database)
    : IClassFixture<SqlServerTestDatabase>, IAsyncLifetime
{
    public Task InitializeAsync() => database.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact(Skip = "Pending: Chapter 2 Exercise 1 (relationships) + Exercise 4 (migration)")]
    public async Task SaveChanges_TaskWithUnknownMatterId_IsRejectedByForeignKey()
    {
        await using var db = database.CreateContext();
        db.MatterTasks.Add(new MatterTask { MatterId = 999_999, Title = "Orphan task" });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact(Skip = "Pending: Chapter 2 Exercise 2 (unique Reference) + Exercise 4 (migration)")]
    public async Task SaveChanges_DuplicateMatterReference_IsRejectedByUniqueIndex()
    {
        await using (var arrange = database.CreateContext())
        {
            arrange.Matters.Add(NewMatter("MAT-2001"));
            await arrange.SaveChangesAsync();
        }

        await using var db = database.CreateContext();
        db.Matters.Add(NewMatter("MAT-2001"));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    private static Matter NewMatter(string reference) => new()
    {
        Reference = reference,
        Title = "Test matter",
        ClientName = "Test Client Pty Ltd",
        CreatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
        UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
    };
}
