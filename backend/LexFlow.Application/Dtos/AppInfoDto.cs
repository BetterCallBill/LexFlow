namespace LexFlow.Application.Dtos;

/// <summary>
/// Data returned to API clients describing the running application.
/// </summary>
public sealed record AppInfoDto(
    string ApplicationName,
    string Version,
    string EnvironmentLabel,
    DateTimeOffset ServerTimeUtc);
