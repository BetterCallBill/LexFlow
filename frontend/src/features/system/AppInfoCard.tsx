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
        <dl className="text-xs grid grid-cols-[auto_1fr] gap-x-4 gap-y-1">
          <dt className="text-slate-500">Name</dt>
          <dd>{state.data.applicationName}</dd>

          <dt className="text-slate-500">Version</dt>
          <dd>{state.data.version}</dd>

          <dt className="text-slate-500">Environment</dt>
          <dd>{state.data.environmentLabel}</dd>

          <dt className="text-slate-500">Server Time</dt>
          <dd>{new Date(state.data.serverTimeUtc).toLocaleString()}</dd>
        </dl>
      )}
    </Card>
  )
}
