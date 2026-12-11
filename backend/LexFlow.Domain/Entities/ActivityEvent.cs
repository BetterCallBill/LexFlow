using LexFlow.Domain.Enums;

namespace LexFlow.Domain.Entities;

/// <summary>An entry in a matter's activity history (audit trail).</summary>
public class ActivityEvent
{
    public int Id { get; set; }

    /// <summary>Foreign key to the matter; null after the matter is deleted.</summary>
    public int? MatterId { get; set; }

    public ActivityEventType EventType { get; set; }

    public required string Description { get; set; }

    public DateTimeOffset OccurredAt { get; set; }

    public Matter? Matter { get; set; }
}
