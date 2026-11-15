using LexFlow.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace LexFlow.Api.Controllers;

/// <summary>
/// Reference example (AI-owned): a minimal controller.
/// Liveness check used by the React shell, and later by the AWS load balancer.
/// </summary>
[ApiController]
[Route("api/health")]
public sealed class HealthController(TimeProvider timeProvider) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(new HealthResponse("Healthy", timeProvider.GetUtcNow()));
    }
}
