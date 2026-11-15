using System.ComponentModel.DataAnnotations;

namespace LexFlow.Application.Options;

/// <summary>
/// Strongly typed view of the "AppInfo" configuration section.
/// Values can come from appsettings.json, appsettings.{Environment}.json,
/// user secrets or environment variables (e.g. AppInfo__EnvironmentLabel).
/// </summary>
public sealed class AppInfoOptions
{
    public const string SectionName = "AppInfo";

    [Required]
    public string ApplicationName { get; init; } = string.Empty;

    [Required]
    public string Version { get; init; } = string.Empty;

    [Required]
    public string EnvironmentLabel { get; init; } = string.Empty;
}
