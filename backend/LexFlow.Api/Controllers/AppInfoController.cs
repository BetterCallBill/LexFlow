using LexFlow.Application.Dtos;
using LexFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LexFlow.Api.Controllers;

[ApiController]
[Route("api/app-info")]
public sealed class AppInfoController(IAppInfoService appInfoService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<AppInfoDto>(StatusCodes.Status200OK)]
    public ActionResult<AppInfoDto> Get()
    {
        return Ok(appInfoService.GetAppInfo());
    }
}
