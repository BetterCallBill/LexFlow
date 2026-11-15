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
        // TODO(DEVELOPER): Exercise 1
        // 1. Read the configured values from `options`.
        // 2. Get the current UTC time from `timeProvider` (not DateTime.UtcNow — why?).
        // 3. Return a new AppInfoDto built from those values.
        //
        // Verify: remove the Skip from AppInfoServiceTests and run `dotnet test`.

        throw new NotImplementedException();
    }
}
