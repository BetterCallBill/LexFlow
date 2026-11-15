import type { ReactNode } from 'react'

interface NavItem {
  label: string
  /** Chapter in PROJECT_PLAN.md where this screen is built; undefined = available now. */
  comingInChapter?: number
}

const navItems: NavItem[] = [
  { label: 'System Status' },
  { label: 'Dashboard', comingInChapter: 5 },
  { label: 'Matters', comingInChapter: 5 },
  { label: 'Tasks', comingInChapter: 6 },
  { label: 'Deadlines', comingInChapter: 6 },
]

/** Application layout: top bar + side navigation (stacks vertically on small screens). */
export function AppShell({ children }: { children: ReactNode }) {
  return (
    <div className="flex min-h-screen flex-col">
      <header className="border-b border-slate-800 bg-slate-900 px-4 py-3 text-white sm:px-6">
        <div className="flex items-baseline gap-3">
          <span className="text-lg font-semibold tracking-tight">LexFlow</span>
          <span className="text-sm text-slate-400">Matter &amp; Deadline Management</span>
        </div>
      </header>

      <div className="flex flex-1 flex-col md:flex-row">
        <nav
          aria-label="Main"
          className="border-b border-slate-200 bg-white md:w-56 md:border-r md:border-b-0"
        >
          <ul className="flex gap-1 overflow-x-auto p-2 md:flex-col md:p-3">
            {navItems.map((item) => {
              const isActive = item.comingInChapter === undefined
              return (
                <li key={item.label} className="shrink-0">
                  <span
                    aria-current={isActive ? 'page' : undefined}
                    aria-disabled={!isActive || undefined}
                    title={isActive ? undefined : `Coming in Chapter ${item.comingInChapter}`}
                    className={
                      isActive
                        ? 'block rounded-md bg-slate-100 px-3 py-2 text-sm font-medium text-slate-900'
                        : 'block cursor-not-allowed rounded-md px-3 py-2 text-sm text-slate-400'
                    }
                  >
                    {item.label}
                  </span>
                </li>
              )
            })}
          </ul>
        </nav>

        <main className="flex-1 px-4 py-6 sm:px-8">{children}</main>
      </div>
    </div>
  )
}
