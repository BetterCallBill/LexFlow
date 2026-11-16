import type { AppInfo } from '../types/system'
import { getJson } from './http'

export function getAppInfo(signal?: AbortSignal): Promise<AppInfo> {
  return getJson<AppInfo>('/api/app-info', signal)
}
