import type { AppInfo } from '../types/system'

export function getAppInfo(_signal?: AbortSignal): Promise<AppInfo> {
  // TODO(DEVELOPER): Exercise 4a
  // Call GET /api/app-info and return the typed result.
  // Reuse the shared helper in ./http.ts (see ./health.ts for the pattern)
  // and pass the AbortSignal through. Rename `_signal` once you use it.

  return Promise.reject(new Error('TODO(DEVELOPER): getAppInfo() is not implemented yet'))
}
