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

    [Fact]
    public async Task SaveChanges_TaskWithUnknownMatterId_IsRejectedByForeignKey()
    {
        await using var db = database.CreateContext();
        db.MatterTasks.Add(new MatterTask { MatterId = 999_999, Title = "Orphan task" });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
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

    [Fact]
    public async Task SaveChanges_DeleteMatter_PreservesEventsAndDeletesTasksAndDeadlines()
    {
        int matterId;
        await using (var arrange = database.CreateContext())
        {
            var matter = NewMatter("MAT-DELETE");
            matter.MatterTasks.Add(new MatterTask { Title = "Dependent task" });
            matter.Deadlines.Add(new Deadline
            {
                Title = "Dependent deadline",
                DueDate = new DateOnly(2026, 12, 3),
            });
            matter.ActivityEvents.Add(new ActivityEvent
            {
                Description = "Matter created",
                OccurredAt = matter.CreatedAt,
            });
            arrange.Matters.Add(matter);
            await arrange.SaveChangesAsync();
            matterId = matter.Id;
        }

        // Leave children unloaded to verify the database's delete actions.
        await using (var act = database.CreateContext())
        {
            var matter = await act.Matters.SingleAsync(m => m.Id == matterId);
            act.Matters.Remove(matter);
            await act.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.False(await verify.Matters.AnyAsync());
        Assert.False(await verify.MatterTasks.AnyAsync());
        Assert.False(await verify.Deadlines.AnyAsync());
        var retainedEvent = await verify.ActivityEvents.SingleAsync();
        Assert.Null(retainedEvent.MatterId);
        Assert.Equal("Matter created", retainedEvent.Description);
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
