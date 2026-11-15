// Minimal fetch wrapper shared by all API modules.
// Chapter 5 will layer TanStack Query on top of functions like these.

export class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

/**
 * GET a JSON resource from the API.
 * Paths are relative (e.g. "/api/health") — in development the Vite proxy
 * forwards them to ASP.NET Core.
 */
export async function getJson<T>(path: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(path, {
    headers: { Accept: 'application/json' },
    signal,
  })

  // fetch() only rejects on network failure — HTTP 4xx/5xx must be checked manually.
  if (!response.ok) {
    throw new ApiError(response.status, `GET ${path} failed with HTTP ${response.status}`)
  }

  return (await response.json()) as T
}
