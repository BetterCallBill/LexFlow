using LexFlow.Application.Dtos;
using LexFlow.Application.Interfaces;

namespace LexFlow.Infrastructure.Persistence.Queries;

/// <summary>EF Core implementation of the read-only matter reports.</summary>
public sealed class MatterReportQueries(LexFlowDbContext db) : IMatterReportQueries
{
    public Task<IReadOnlyList<ActiveMatterSummaryDto>> GetActiveMattersWithIncompleteTaskCountsAsync(
        CancellationToken cancellationToken)
    {
        // TODO(DEVELOPER): Chapter 2, Exercise 5
        // Write ONE LINQ query against `db` that:
        //   1. keeps only matters whose Status is Active,
        //   2. projects each one into an ActiveMatterSummaryDto,
        //   3. counts that matter's tasks whose Status is not Completed (0 when it has none),
        //   4. orders the result by Reference,
        //   5. runs asynchronously and passes `cancellationToken` on.
        // Rules: the counting must happen in SQL Server, not in C# memory.
        //        Do not load whole MatterTask entities into memory.
        // Then: call `.ToQueryString()` on the query (before executing it) or read the SQL log,
        //       and paste the generated SQL into docs/learning/ch02-sql-practice.sql (Part B).
        //
        // Verify: remove the Skip from MatterReportQueriesTests and run `dotnet test`.

        throw new NotImplementedException();
    }
}
