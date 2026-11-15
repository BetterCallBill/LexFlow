using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LexFlow.Tests.Api;

/// <summary>
/// Acceptance test for Exercises 2 + 3 (DI registration + AppInfoController).
/// PENDING until the developer implements the exercises — remove Skip to activate.
/// </summary>
public sealed class AppInfoEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact(Skip = "Pending: TODO(DEVELOPER) Exercises 1-3")]
    public async Task GetAppInfo_ReturnsOkWithCamelCaseJsonContract()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/app-info");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Assert on raw JSON property names: this is the contract the React app depends on.
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.Equal("LexFlow", root.GetProperty("applicationName").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("version").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("environmentLabel").GetString()));
        Assert.True(root.TryGetProperty("serverTimeUtc", out _));
    }
}
