namespace LexFlow.Domain.Entities;

/// <summary>
/// A manually entered legal deadline for a matter. LexFlow never calculates
/// legally prescribed deadlines itself.
/// </summary>
public class Deadline
{
    public int Id { get; set; }

    /// <summary>Foreign key value pointing at <see cref="Matter.Id"/>.</summary>
    public int MatterId { get; set; }

    public required string Title { get; set; }

    /// <summary>Calendar date (no time of day). Mapped to the SQL Server <c>date</c> type.</summary>
    public DateOnly DueDate { get; set; }

    public string? Description { get; set; }

    public Matter Matter { get; set; } = null!;
}
