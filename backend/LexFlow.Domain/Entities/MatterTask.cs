using LexFlow.Domain.Enums;

namespace LexFlow.Domain.Entities;

/// <summary>A piece of work that belongs to exactly one matter.</summary>
public class MatterTask
{
    public int Id { get; set; }

    /// <summary>Foreign key value pointing at <see cref="Matter.Id"/>.</summary>
    public int MatterId { get; set; }

    public required string Title { get; set; }

    public MatterTaskStatus Status { get; set; } = MatterTaskStatus.Todo;

    /// <summary>Critical tasks must be completed before the matter can be closed (Chapter 6).</summary>
    public bool IsCritical { get; set; }

    /// <summary>Name of the person responsible. Optional.</summary>
    public string? Assignee { get; set; }

    /// <summary>Calendar date the task is due. Optional.</summary>
    public DateOnly? DueDate { get; set; }

    public Matter Matter { get; set; } = null!;
}
