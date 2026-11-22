namespace LexFlow.Domain.Enums;

/// <summary>
/// Progress of a task. A task is "incomplete" when its status is anything other than
/// <see cref="Completed"/> (used by the matter-closure rule in Chapter 6).
/// </summary>
public enum MatterTaskStatus
{
    Todo,
    InProgress,
    Completed,
}
