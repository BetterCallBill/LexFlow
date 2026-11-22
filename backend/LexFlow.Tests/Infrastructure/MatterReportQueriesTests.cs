using LexFlow.Application.Dtos;
using LexFlow.Domain.Entities;
using LexFlow.Domain.Enums;
using LexFlow.Infrastructure.Persistence.Queries;

namespace LexFlow.Tests.Infrastructure;

/// <summary>
/// Integration tests (real SQL Server) for Exercise 5: MatterReportQueries.
/// Prerequisite: Exercise 4 (a migration exists) and SQL Server is running.
/// </summary>
public sealed class MatterReportQueriesTests(SqlServerTestDatabase database)
    : IClassFixture<SqlServerTestDatabase>, IAsyncLifetime
{
    private static readonly DateTimeOffset FixedTime = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public Task InitializeAsync() => database.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact(Skip = "Pending: Chapter 2 Exercise 5 (LINQ query)")]
    public async Task GetActiveMatters_ExcludesMattersThatAreNotActive()
    {
        await ArrangeAsync(
            NewMatter("MAT-3001", MatterStatus.Active),
            NewMatter("MAT-3002", MatterStatus.OnHold),
            NewMatter("MAT-3003", MatterStatus.Closed));

        var result = await ActAsync();

        var only = Assert.Single(result);
        Assert.Equal("MAT-3001", only.Reference);
    }

    [Fact(Skip = "Pending: Chapter 2 Exercise 5 (LINQ query)")]
    public async Task GetActiveMatters_CountsOnlyIncompleteTasks_AndZeroWhenNoTasks()
    {
        var withTasks = NewMatter("MAT-3101", MatterStatus.Active);
        var withoutTasks = NewMatter("MAT-3102", MatterStatus.Active);
        await ArrangeAsync(withTasks, withoutTasks);
        await ArrangeTasksAsync(
            NewTask(withTasks.Id, MatterTaskStatus.Todo),
            NewTask(withTasks.Id, MatterTaskStatus.InProgress),
            NewTask(withTasks.Id, MatterTaskStatus.Completed));

        var result = await ActAsync();

        Assert.Equal(2, result.Single(m => m.Reference == "MAT-3101").IncompleteTaskCount);
        Assert.Equal(0, result.Single(m => m.Reference == "MAT-3102").IncompleteTaskCount);
    }

    [Fact(Skip = "Pending: Chapter 2 Exercise 5 (LINQ query)")]
    public async Task GetActiveMatters_IsOrderedByReference_AndMapsAllFields()
    {
        await ArrangeAsync(
            NewMatter("MAT-3203", MatterStatus.Active),
            NewMatter("MAT-3201", MatterStatus.Active, MatterPriority.Urgent),
            NewMatter("MAT-3202", MatterStatus.Active));

        var result = await ActAsync();

        Assert.Equal(["MAT-3201", "MAT-3202", "MAT-3203"], result.Select(m => m.Reference));
        var first = result[0];
        Assert.True(first.Id > 0);
        Assert.Equal("Title of MAT-3201", first.Title);
        Assert.Equal("Client of MAT-3201", first.ClientName);
        Assert.Equal(MatterPriority.Urgent, first.Priority);
    }

    // ---- helpers ------------------------------------------------------------------------

    private async Task<IReadOnlyList<ActiveMatterSummaryDto>> ActAsync()
    {
        // A fresh context: nothing is cached from Arrange, so the data really comes from SQL Server.
        await using var db = database.CreateContext();
        return await new MatterReportQueries(db)
            .GetActiveMattersWithIncompleteTaskCountsAsync(CancellationToken.None);
    }

    private async Task ArrangeAsync(params Matter[] matters)
    {
        await using var db = database.CreateContext();
        db.Matters.AddRange(matters);
        await db.SaveChangesAsync(); // fills in each matter's Id
    }

    private async Task ArrangeTasksAsync(params MatterTask[] tasks)
    {
        await using var db = database.CreateContext();
        db.MatterTasks.AddRange(tasks);
        await db.SaveChangesAsync();
    }

    private static Matter NewMatter(
        string reference, MatterStatus status, MatterPriority priority = MatterPriority.Medium) => new()
        {
            Reference = reference,
            Title = $"Title of {reference}",
            ClientName = $"Client of {reference}",
            Status = status,
            Priority = priority,
            CreatedAt = FixedTime,
            UpdatedAt = FixedTime,
        };

    private static MatterTask NewTask(int matterId, MatterTaskStatus status) => new()
    {
        MatterId = matterId,
        Title = $"Task ({status})",
        Status = status,
    };
}
