using System.Net;
using System.Net.Http.Json;
using LexFlow.Api.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LexFlow.Tests.Api;

/// <summary>
/// Integration test: boots the real ASP.NET Core pipeline in memory
/// (no network port) and sends HTTP requests to it.
/// </summary>
public sealed class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GetHealth_ReturnsOkWithHealthyStatus()
    {
        // Arrange
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HealthResponse>();
        Assert.NotNull(body);
        Assert.Equal("Healthy", body.Status);
    }
}
