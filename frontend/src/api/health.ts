import type { HealthResponse } from '../types/system'
import { getJson } from './http'

export function getHealth(signal?: AbortSignal): Promise<HealthResponse> {
  return getJson<HealthResponse>('/api/health', signal)
}
