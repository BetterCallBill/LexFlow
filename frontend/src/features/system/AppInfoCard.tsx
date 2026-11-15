import { useEffect, useState } from 'react'
import { getAppInfo } from '../../api/appInfo'
import type { AppInfo } from '../../types/system'
import { Card } from '../../components/Card'

type State =
  { kind: 'loading' } | { kind: 'success'; data: AppInfo } | { kind: 'error'; message: string }

export function AppInfoCard() {
  const [state, setState] = useState<State>({ kind: 'loading' })

  // Same loading pattern as HealthStatusCard — deliberate duplication for now.
  // Chapter 5 replaces both with TanStack Query.
  useEffect(() => {
    const controller = new AbortController()

    getAppInfo(controller.signal)
      .then((data) => setState({ kind: 'success', data }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return
        setState({ kind: 'error', message: error instanceof Error ? error.message : String(error) })
      })

    return () => controller.abort()
  }, [])

  return (
    <Card title="Application Info" subtitle="GET /api/app-info">
      {state.kind === 'loading' && <p className="text-slate-500">Loading…</p>}
      {state.kind === 'error' && <p className="text-amber-700">{state.message}</p>}
      {state.kind === 'success' && (
        // TODO(DEVELOPER): Exercise 4b
        // Render applicationName, version, environmentLabel and serverTimeUtc
        // (show the time in the user's local time zone). A <dl> works well here.
        <pre className="text-xs">{JSON.stringify(state.data, null, 2)}</pre>
      )}
    </Card>
  )
}
