// TypeScript mirrors of backend response contracts.
// ASP.NET Core serialises C# PascalCase properties to camelCase JSON by default.

/** GET /api/health — mirrors LexFlow.Api.Contracts.HealthResponse */
export interface HealthResponse {
  status: string
  /** ISO 8601 string, e.g. "2026-11-15T12:00:00+00:00" (JSON has no Date type) */
  timestampUtc: string
}

/** GET /api/app-info — mirrors LexFlow.Application.Dtos.AppInfoDto */
export interface AppInfo {
  applicationName: string
  version: string
  environmentLabel: string
  /** ISO 8601 string */
  serverTimeUtc: string
}
