using LexFlow.Application.Dtos;

namespace LexFlow.Application.Interfaces;

/// <summary>
/// Provides information about the running application.
/// </summary>
public interface IAppInfoService
{
    AppInfoDto GetAppInfo();
}
