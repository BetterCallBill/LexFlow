using LexFlow.Domain.Enums;

namespace LexFlow.Application.Dtos;

/// <summary>An active matter plus the number of its tasks that are not completed yet.</summary>
public sealed record ActiveMatterSummaryDto(
    int Id,
    string Reference,
    string Title,
    string ClientName,
    MatterPriority Priority,
    int IncompleteTaskCount);
