using LexFlow.Application.Dtos;
using LexFlow.Application.Interfaces;
using LexFlow.Application.Options;
using Microsoft.Extensions.Options;

namespace LexFlow.Application.Services;

public sealed class AppInfoService(
    IOptions<AppInfoOptions> options,
    TimeProvider timeProvider) : IAppInfoService
{
    public AppInfoDto GetAppInfo()
    {
        var appInfoOptions = options.Value;
        var utcTime = timeProvider.GetUtcNow();

        var result = new AppInfoDto(
            appInfoOptions.ApplicationName,
            appInfoOptions.Version,
            appInfoOptions.EnvironmentLabel,
            utcTime
        );

        return result;
    }
}
