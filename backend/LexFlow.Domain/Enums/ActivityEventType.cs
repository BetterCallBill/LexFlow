namespace LexFlow.Domain.Enums;

/// <summary>Kinds of significant changes recorded in a matter's activity history.</summary>
public enum ActivityEventType
{
    MatterCreated,
    MatterUpdated,
    MatterStatusChanged,
    TaskCreated,
    TaskStatusChanged,
    DeadlineCreated,
    DeadlineUpdated,
}
