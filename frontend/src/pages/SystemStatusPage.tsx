import { AppInfoCard } from '../features/system/AppInfoCard'
import { HealthStatusCard } from '../features/system/HealthStatusCard'

export function SystemStatusPage() {
  return (
    <div className="mx-auto max-w-4xl">
      <h1 className="text-2xl font-semibold text-slate-900">System Status</h1>
      <p className="mt-1 mb-6 text-sm text-slate-600">
        Verifies the full request path: Browser → Vite proxy → ASP.NET Core → Controller → Service.
      </p>
      <div className="grid gap-4 md:grid-cols-2">
        <HealthStatusCard />
        <AppInfoCard />
      </div>
    </div>
  )
}
