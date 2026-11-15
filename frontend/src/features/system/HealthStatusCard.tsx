import { useEffect, useState } from 'react'
import { getHealth } from '../../api/health'
import type { HealthResponse } from '../../types/system'
import { Card } from '../../components/Card'

type State =
  | { kind: 'loading' }
  | { kind: 'success'; data: HealthResponse }
  | { kind: 'error'; message: string }

/** Reference example (AI-owned): fetch on mount, with cancellation on unmount. */
export function HealthStatusCard() {
  const [state, setState] = useState<State>({ kind: 'loading' })

  useEffect(() => {
    const controller = new AbortController()

    getHealth(controller.signal)
      .then((data) => setState({ kind: 'success', data }))
      .catch((error: unknown) => {
        // StrictMode mounts → unmounts → remounts in dev; the first request is aborted on purpose.
        if (controller.signal.aborted) return
        setState({ kind: 'error', message: error instanceof Error ? error.message : String(error) })
      })

    return () => controller.abort()
  }, [])

  return (
    <Card title="API Health" subtitle="GET /api/health">
      {state.kind === 'loading' && <p className="text-slate-500">Checking…</p>}
      {state.kind === 'error' && (
        <p className="text-rose-700">
          API unreachable: {state.message}. Is the backend running on port 5080?
        </p>
      )}
      {state.kind === 'success' && (
        <div className="flex items-center gap-3">
          <span className="inline-block size-3 rounded-full bg-emerald-500" aria-hidden />
          <div>
            <p className="font-medium text-slate-900">{state.data.status}</p>
            <p className="text-sm text-slate-500">
              Checked at {new Date(state.data.timestampUtc).toLocaleTimeString()}
            </p>
          </div>
        </div>
      )}
    </Card>
  )
}
