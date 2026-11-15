import { AppShell } from './components/AppShell'
import { SystemStatusPage } from './pages/SystemStatusPage'

// Routing (React Router) is introduced in Chapter 5; for now there is a single page.
export default function App() {
  return (
    <AppShell>
      <SystemStatusPage />
    </AppShell>
  )
}
