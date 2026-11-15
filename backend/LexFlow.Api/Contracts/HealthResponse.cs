namespace LexFlow.Api.Contracts;

/// <summary>
/// Response body for GET /api/health.
/// Serialised to JSON as { "status": "...", "timestampUtc": "..." } (camelCase by default).
/// </summary>
public sealed record HealthResponse(string Status, DateTimeOffset TimestampUtc);
