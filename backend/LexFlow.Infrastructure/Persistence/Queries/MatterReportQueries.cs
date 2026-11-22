using LexFlow.Application.Dtos;
using LexFlow.Application.Interfaces;
using LexFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LexFlow.Infrastructure.Persistence.Queries;

/// <summary>EF Core implementation of the read-only matter reports.</summary>
public sealed class MatterReportQueries(LexFlowDbContext db) : IMatterReportQueries
{
    public async Task<IReadOnlyList<ActiveMatterSummaryDto>> GetActiveMattersWithIncompleteTaskCountsAsync(
        CancellationToken cancellationToken)
    {
        // Chapter 2, Exercise 5 — full solution given on the developer's explicit request.
        // Building the query does not touch the database; ToListAsync sends ONE SQL statement.
        var query = db.Matters
            .Where(m => m.Status == MatterStatus.Active)
            .OrderBy(m => m.Reference)
            .Select(m => new ActiveMatterSummaryDto(
                m.Id,
                m.Reference,
                m.Title,
                m.ClientName,
                m.Priority,
                // Runs in SQL as a correlated COUNT subquery; COUNT of no rows is 0.
                m.MatterTasks.Count(t => t.Status != MatterTaskStatus.Completed)));

        return await query.ToListAsync(cancellationToken);
    }
}
