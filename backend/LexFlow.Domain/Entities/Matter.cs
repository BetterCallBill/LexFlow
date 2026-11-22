using LexFlow.Domain.Enums;

namespace LexFlow.Domain.Entities;

/// <summary>
/// A legal matter (a "case" or "file") handled by the firm. All data is fictional.
/// </summary>
/// <remarks>
/// Entities are plain classes with public setters for now. Chapter 6 revisits how a
/// domain model protects its own rules (invariants).
/// </remarks>
public class Matter
{
    public int Id { get; set; }

    /// <summary>Human-readable business key, for example "MAT-1001". Must be unique.</summary>
    public required string Reference { get; set; }

    public required string Title { get; set; }

    public required string ClientName { get; set; }

    public MatterStatus Status { get; set; } = MatterStatus.Active;

    public MatterPriority Priority { get; set; } = MatterPriority.Medium;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<ActivityEvent> ActivityEvents { get; set; } = [];

    public ICollection<MatterTask> MatterTasks { get; set; } = [];

    public ICollection<Deadline> Deadlines { get; set; } = [];
}
