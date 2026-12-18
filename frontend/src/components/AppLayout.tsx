import { CalendarDays, ChartColumnBig, Dumbbell, History, LayoutDashboard, LogOut, NotebookTabs, UserRound } from 'lucide-react'
import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/authHooks'
import { initials } from '../lib/format'

const nav = [
  { to: '/', label: 'Dashboard', short: 'Início', icon: LayoutDashboard, end: true },
  { to: '/treinos', label: 'Meus treinos', short: 'Treinos', icon: NotebookTabs, end: false },
  { to: '/exercicios', label: 'Exercícios', short: 'Exerc.', icon: Dumbbell, end: false, central: true },
  { to: '/calendario', label: 'Calendário', short: 'Agenda', icon: CalendarDays, end: false },
  { to: '/historico', label: 'Histórico', short: 'Hist.', icon: History, end: false },
  { to: '/evolucao', label: 'Evolução', short: 'Evol.', icon: ChartColumnBig, end: false },
  { to: '/perfil', label: 'Perfil', short: 'Perfil', icon: UserRound, end: false },
]

function LogoMark({ className = 'size-9' }: { className?: string }) {
  return (
    <div
      className={`${className} relative flex items-center justify-center rounded-xl bg-pulse-500/15 text-pulse-400 ring-1 ring-pulse-400/25`}
      aria-hidden="true"
    >
      <svg viewBox="0 0 24 24" className="size-5" fill="none" stroke="currentColor" strokeWidth="2">
        <path d="M3 12h3l2-5 4 10 2-5h5" strokeLinecap="round" strokeLinejoin="round" />
      </svg>
    </div>
  )
}

export function AppLayout() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  function handleLogout() {
    logout()
    navigate('/login')
  }

  const mobileNav = nav.filter((item) => ['/', '/treinos', '/exercicios', '/historico', '/perfil'].includes(item.to))

  return (
    <div className="min-h-screen bg-surface-950 text-ink-100">
      <a href="#conteudo-principal" className="sr-only focus:not-sr-only focus:fixed focus:left-4 focus:top-4 focus:z-50 focus:rounded-xl focus:bg-pulse-500 focus:px-4 focus:py-2 focus:text-sm focus:font-medium focus:text-white">
        Pular para o conteúdo
      </a>
      <aside className="fixed inset-y-0 left-0 hidden w-64 flex-col border-r border-surface-700/70 bg-surface-900/80 backdrop-blur lg:flex">
        <div className="flex items-center gap-3 px-5 py-6">
          <LogoMark />
          <div>
            <span className="font-display text-xl font-semibold tracking-tight text-ink-50">Ritmo</span>
            <p className="text-[11px] text-ink-400">Treine no seu ritmo.</p>
          </div>
        </div>

        <nav className="flex flex-1 flex-col gap-1 px-3" aria-label="Principal">
          {nav.map((item) => {
            const Icon = item.icon
            return (
              <NavLink
                key={item.to}
                to={item.to}
                end={item.end}
                className={({ isActive }) =>
                  `group flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm font-medium transition ${
                    isActive
                      ? 'bg-pulse-500/12 text-pulse-300 ring-1 ring-pulse-400/20'
                      : 'text-ink-400 hover:bg-surface-800 hover:text-ink-100'
                  }`
                }
              >
                {({ isActive }) => (
                  <>
                    <Icon className={`size-[18px] ${isActive ? 'text-pulse-400' : 'text-ink-500 group-hover:text-ink-300'}`} />
                    <span>{item.label}</span>
                  </>
                )}
              </NavLink>
            )
          })}
        </nav>

        <div className="border-t border-surface-700/70 p-4">
          <div className="flex items-center gap-3 rounded-xl px-2 py-2">
            <div className="flex size-9 items-center justify-center rounded-full bg-pulse-500/20 text-sm font-semibold text-pulse-300 ring-1 ring-pulse-400/20">
              {initials(user?.fullName ?? '?')}
            </div>
            <div className="min-w-0 flex-1">
              <p className="truncate text-sm font-medium text-ink-100">{user?.fullName}</p>
              <p className="truncate text-xs text-ink-400">{user?.email}</p>
            </div>
            <button
              onClick={handleLogout}
              className="rounded-lg p-2 text-ink-400 transition hover:bg-surface-800 hover:text-ink-100"
              aria-label="Sair"
              title="Sair"
            >
              <LogOut className="size-4" />
            </button>
          </div>
        </div>
      </aside>

      <header className="sticky top-0 z-20 flex items-center justify-between border-b border-surface-700/70 bg-surface-950/90 px-4 py-3 backdrop-blur lg:hidden">
        <div className="flex items-center gap-2.5">
          <LogoMark className="size-8" />
          <span className="font-display text-lg font-semibold tracking-tight text-ink-50">Ritmo</span>
        </div>
        <div className="flex items-center gap-2">
          <div className="flex size-8 items-center justify-center rounded-full bg-pulse-500/20 text-xs font-semibold text-pulse-300 ring-1 ring-pulse-400/20">
            {initials(user?.fullName ?? '?')}
          </div>
          <button onClick={handleLogout} className="rounded-lg p-2 text-ink-400 transition hover:bg-surface-800 hover:text-ink-100" aria-label="Sair">
            <LogOut className="size-4" />
          </button>
        </div>
      </header>

      <main id="conteudo-principal" className="px-4 py-6 pb-28 sm:px-6 lg:ml-64 lg:pb-8 xl:px-10">
        <Outlet />
      </main>

      <nav
        className="fixed inset-x-0 bottom-0 z-20 flex items-end border-t border-surface-700/70 bg-surface-950/95 px-2 pb-[max(0.5rem,env(safe-area-inset-bottom))] pt-2 backdrop-blur lg:hidden"
        aria-label="Principal"
      >
        {mobileNav.map((item) => {
          const Icon = item.icon
          const central = item.to === '/exercicios'
          return (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.end}
              className={({ isActive }) =>
                `flex flex-1 flex-col items-center gap-1 rounded-xl py-2 text-[11px] font-medium transition ${
                  central ? (isActive ? 'text-pulse-300' : 'text-pulse-400') : isActive ? 'text-pulse-300' : 'text-ink-400'
                }`
              }
            >
              {({ isActive }) => (
                <>
                  <span
                    className={`relative flex items-center justify-center rounded-xl transition ${
                      central
                        ? `-mt-5 size-12 ${isActive ? 'bg-pulse-500 text-surface-950 shadow-lg shadow-pulse-500/25' : 'bg-pulse-500/20 text-pulse-300 ring-1 ring-pulse-400/30'}`
                        : `size-8 ${isActive ? 'bg-pulse-500/15 text-pulse-400' : 'text-ink-400'}`
                    }`}
                  >
                    <Icon className={central ? 'size-5' : 'size-[18px]'} />
                  </span>
                  <span>{item.short}</span>
                </>
              )}
            </NavLink>
          )
        })}
      </nav>
    </div>
  )
}
