// TODO(DEVELOPER): Exercise 3 — implement this controller yourself.
//
// Specification:
//   - Namespace:  LexFlow.Api.Controllers
//   - Route:      GET /api/app-info
//   - Depends on: IAppInfoService (via constructor injection)
//   - Returns:    200 OK with the AppInfoDto from IAppInfoService.GetAppInfo()
//   - Documents its response type for OpenAPI (see HealthController for the pattern).
//
// Rules:
//   - The controller must stay thin: HTTP concerns only, no business logic.
//   - Do not construct AppInfoService with `new` — let DI provide it.
//
// Verify:
//   - Remove the Skip from AppInfoEndpointTests and run `dotnet test`.
//   - Call it from /scalar or with: curl http://localhost:5080/api/app-info
