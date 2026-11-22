using LexFlow.Application.Dtos;

namespace LexFlow.Application.Interfaces;

/// <summary>
/// Read-only reporting queries over matters. Defined here (Application), implemented in
/// Infrastructure with EF Core (ADR-002). Used later by the dashboard (Chapter 5).
/// </summary>
public interface IMatterReportQueries
{
    /// <summary>
    /// Returns every matter with status Active, ordered by Reference, each with the count of its
    /// tasks that are not Completed (0 when the matter has no tasks).
    /// </summary>
    Task<IReadOnlyList<ActiveMatterSummaryDto>> GetActiveMattersWithIncompleteTaskCountsAsync(
        CancellationToken cancellationToken);
}
