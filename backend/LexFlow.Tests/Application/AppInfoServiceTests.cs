using LexFlow.Application.Options;
using LexFlow.Application.Services;

namespace LexFlow.Tests.Application;

/// <summary>
/// Unit test for Exercise 1 (AppInfoService.GetAppInfo).
/// PENDING until the developer implements the exercise — remove Skip to activate.
/// </summary>
public sealed class AppInfoServiceTests
{
    [Fact(Skip = "Pending: TODO(DEVELOPER) Exercise 1")]
    public void GetAppInfo_ReturnsConfiguredValuesAndCurrentUtcTime()
    {
        // Arrange — no web server, no DI container: plain objects only.
        var options = Microsoft.Extensions.Options.Options.Create(new AppInfoOptions
        {
            ApplicationName = "LexFlow",
            Version = "9.9.9",
            EnvironmentLabel = "Unit Test",
        });
        var fixedNow = new DateTimeOffset(2026, 1, 15, 9, 30, 0, TimeSpan.Zero);
        var service = new AppInfoService(options, new FixedTimeProvider(fixedNow));

        // Act
        var result = service.GetAppInfo();

        // Assert
        Assert.Equal("LexFlow", result.ApplicationName);
        Assert.Equal("9.9.9", result.Version);
        Assert.Equal("Unit Test", result.EnvironmentLabel);
        Assert.Equal(fixedNow, result.ServerTimeUtc);
    }

    /// <summary>A test double: a clock that always returns the same instant.</summary>
    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
