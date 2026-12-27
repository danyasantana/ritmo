import { useEffect, useMemo, useState } from 'react'
import { CalendarDays, Dumbbell, Flame, History, Play, Plus } from 'lucide-react'
import { Link, useNavigate } from 'react-router-dom'
import { toast } from 'sonner'
import { api } from '../api/client'
import { useAuth } from '../auth/authHooks'
import { Badge, Button, Card, EmptyState, PageHeader, Skeleton } from '../components/ui'
import type { ScheduleEntryDto, WorkoutPlanSummaryDto, WorkoutSessionDetailDto, WorkoutSessionSummaryDto } from '../types'

const DAY_NAMES = ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado']

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit', hour: '2-digit', minute: '2-digit' })
}

function minutesLabel(seconds: number | null) {
  if (!seconds) return '—'
  const mins = Math.max(1, Math.round(seconds / 60))
  return `${mins} min`
}

export function Dashboard() {
  const { user } = useAuth()
  const navigate = useNavigate()
  const [loading, setLoading] = useState(true)
  const [active, setActive] = useState<WorkoutSessionDetailDto | null>(null)
  const [plans, setPlans] = useState<WorkoutPlanSummaryDto[]>([])
  const [schedule, setSchedule] = useState<ScheduleEntryDto[]>([])
  const [sessions, setSessions] = useState<WorkoutSessionSummaryDto[]>([])
  const [startingPlanId, setStartingPlanId] = useState<string | null>(null)

  const firstName = user?.fullName?.split(' ').filter(Boolean)[0] ?? 'você'
  const todayLabel = new Date().toLocaleDateString('pt-BR', { weekday: 'long', day: 'numeric', month: 'long' })
  const today = new Date().getDay()

  async function load() {
    setLoading(true)
    try {
      const [activeSession, planList, scheduleList, sessionList] = await Promise.all([
        api.getActiveWorkoutSession(),
        api.listWorkoutPlans(),
        api.getSchedule(),
        api.listWorkoutSessions({ pageSize: 100 }),
      ])
      setActive(activeSession)
      setPlans(planList)
      setSchedule(scheduleList)
      setSessions(sessionList.items)
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar dashboard.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void (async () => {
      await load()
    })()
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  const todayEntry = useMemo(() => schedule.find((s) => s.dayOfWeek === today) ?? null, [schedule, today])
  const todayPlan = useMemo(() => plans.find((p) => p.id === todayEntry?.workoutPlanId) ?? null, [plans, todayEntry])

  const weekStart = useMemo(() => {
    const d = new Date()
    const day = d.getDay()
    const diff = day === 0 ? 6 : day - 1 // segunda como início
    d.setHours(0, 0, 0, 0)
    d.setDate(d.getDate() - diff)
    return d
  }, [])

  const sessionsThisWeek = useMemo(
    () => sessions.filter((s) => s.status === 'Completed' && new Date(s.startedAt) >= weekStart).length,
    [sessions, weekStart],
  )

  const lastSession = useMemo(
    () => sessions.find((s) => s.status === 'Completed') ?? null,
    [sessions],
  )

  async function startPlan(planId: string) {
    setStartingPlanId(planId)
    try {
      const session = await api.startWorkoutSession(planId)
      navigate(`/treino/${session.id}`)
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Falha ao iniciar treino.'
      if (message.toLowerCase().includes('sessão em andamento')) {
        const current = await api.getActiveWorkoutSession().catch(() => null)
        if (current) {
          toast.info('Você já tem uma sessão em andamento.')
          navigate(`/treino/${current.id}`)
          return
        }
      }
      toast.error(message)
    } finally {
      setStartingPlanId(null)
    }
  }

  return (
    <div className="space-y-6">
      <PageHeader
        title={`Olá, ${firstName}`}
        subtitle={`${todayLabel}. Pronto para manter o ritmo hoje?`}
        action={
          <Link
            to="/treinos"
            className="inline-flex items-center gap-2 rounded-xl bg-pulse-500 px-4 py-2.5 text-sm font-medium text-white hover:bg-pulse-400"
          >
            <Plus className="size-4" />
            Ver treinos
          </Link>
        }
      />

      {loading ? (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
          {Array.from({ length: 3 }).map((_, i) => <Skeleton key={i} className="h-32" />)}
        </div>
      ) : (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
          <Card className="border-pulse-500/20 bg-gradient-to-br from-pulse-600/20 to-surface-800">
            <p className="text-sm text-pulse-200">Treino do dia</p>
            {active ? (
              <>
                <p className="mt-2 font-display text-xl font-semibold text-ink-50">Sessão em andamento</p>
                <p className="mt-1 text-sm text-ink-300">{active.workoutPlanName}</p>
                <Button type="button" className="mt-4" onClick={() => navigate(`/treino/${active.id}`)}>
                  <Play className="size-4" /> Continuar treino
                </Button>
              </>
            ) : todayPlan ? (
              <>
                <p className="mt-2 font-display text-xl font-semibold text-ink-50">{todayPlan.name}</p>
                <p className="mt-1 text-xs text-ink-400">{DAY_NAMES[today]} • {todayPlan.exerciseCount} exercícios</p>
                <Button type="button" className="mt-4" disabled={startingPlanId === todayPlan.id} onClick={() => void startPlan(todayPlan.id)}>
                  <Play className="size-4" /> {startingPlanId === todayPlan.id ? 'Iniciando...' : 'Iniciar sessão'}
                </Button>
              </>
            ) : (
              <>
                <p className="mt-2 font-display text-xl font-semibold text-ink-50">Sem ficha planejada</p>
                <p className="mt-1 text-xs text-ink-400">Escolha uma ficha em Meus treinos ou monte seu calendário.</p>
                <Link to="/calendario" className="mt-4 inline-flex text-sm font-medium text-pulse-300 hover:text-pulse-200">Planejar semana</Link>
              </>
            )}
          </Card>

          <Card>
            <p className="text-sm text-ink-400">Sessões na semana</p>
            <p className="mt-2 font-display text-2xl font-semibold text-ink-50">{sessionsThisWeek}</p>
            <p className="mt-1 text-xs text-ink-500">Sessões concluídas desde segunda-feira.</p>
          </Card>

          <Card>
            <p className="text-sm text-ink-400">Último treino</p>
            <p className="mt-2 font-display text-2xl font-semibold text-ink-50">{lastSession ? lastSession.workoutPlanName : '—'}</p>
            <p className="mt-1 text-xs text-ink-500">{lastSession ? formatDate(lastSession.startedAt) : 'Seu histórico aparecerá aqui.'}</p>
          </Card>
        </div>
      )}

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <Card>
          <div className="mb-4 flex items-center gap-2">
            <CalendarDays className="size-4 text-pulse-400" />
            <h2 className="text-sm font-semibold text-ink-100">Rotina da semana</h2>
          </div>
          {loading ? (
            <div className="space-y-2">{Array.from({ length: 4 }).map((_, i) => <Skeleton key={i} className="h-10" />)}</div>
          ) : schedule.length === 0 ? (
            <EmptyState icon={<CalendarDays className="size-6" />} text="Monte seu planejamento semanal." action={<Link to="/calendario" className="text-sm font-medium text-pulse-400 hover:text-pulse-300">Ir para calendário</Link>} />
          ) : (
            <div className="space-y-2">
              {schedule.map((entry) => (
                <div key={entry.dayOfWeek} className={`flex items-center justify-between rounded-lg px-3 py-2 ${entry.dayOfWeek === today ? 'bg-pulse-500/10 ring-1 ring-pulse-400/20' : 'bg-surface-900/40'}`}>
                  <span className={`text-sm ${entry.dayOfWeek === today ? 'font-medium text-pulse-200' : 'text-ink-300'}`}>{DAY_NAMES[entry.dayOfWeek]}</span>
                  <span className="text-sm text-ink-400">{entry.workoutPlanName ?? 'Descanso'}</span>
                </div>
              ))}
            </div>
          )}
        </Card>

        <Card>
          <div className="mb-4 flex items-center gap-2">
            <History className="size-4 text-pulse-400" />
            <h2 className="text-sm font-semibold text-ink-100">Últimas sessões</h2>
          </div>
          {loading ? (
            <div className="space-y-2">{Array.from({ length: 4 }).map((_, i) => <Skeleton key={i} className="h-12" />)}</div>
          ) : sessions.length === 0 ? (
            <EmptyState icon={<Dumbbell className="size-6" />} text="Quando você registrar treinos, eles aparecerão aqui." action={<Link to="/treinos" className="text-sm font-medium text-pulse-400 hover:text-pulse-300">Montar uma ficha</Link>} />
          ) : (
            <div className="space-y-2">
              {sessions.slice(0, 5).map((s) => (
                <Link key={s.id} to={s.status === 'InProgress' || s.status === 'Paused' ? `/treino/${s.id}` : '/historico'} className="flex items-center justify-between rounded-lg bg-surface-900/40 px-3 py-2.5 transition hover:bg-surface-800">
                  <div>
                    <p className="text-sm font-medium text-ink-100">{s.workoutPlanName}</p>
                    <p className="text-xs text-ink-500">{formatDate(s.startedAt)}</p>
                  </div>
                  <div className="flex items-center gap-2">
                    <span className="text-xs text-ink-400">{minutesLabel(s.durationSeconds)}</span>
                    <Badge tone={s.status === 'Completed' ? 'ok' : s.status === 'InProgress' || s.status === 'Paused' ? 'accent' : 'default'}>
                      {s.status === 'Completed' ? 'Concluído' : s.status === 'InProgress' ? 'Em andamento' : s.status === 'Paused' ? 'Pausado' : 'Cancelado'}
                    </Badge>
                  </div>
                </Link>
              ))}
            </div>
          )}
        </Card>
      </div>

      {!loading && plans.length > 0 && !active && (
        <Card>
          <div className="flex items-start gap-3">
            <div className="mt-0.5 flex size-10 items-center justify-center rounded-xl bg-pulse-500/15 text-pulse-300 ring-1 ring-pulse-400/20">
              <Flame className="size-5" />
            </div>
            <div className="flex-1">
              <h2 className="text-sm font-semibold text-ink-100">Começar outro treino</h2>
              <p className="mt-1 text-sm text-ink-400">Você pode iniciar qualquer ficha, mesmo fora do planejamento do dia.</p>
              <div className="mt-3 flex flex-wrap gap-2">
                {plans.filter((p) => !p.isArchived).slice(0, 4).map((plan) => (
                  <Button key={plan.id} variant="secondary" type="button" className="px-3 py-2" disabled={startingPlanId === plan.id} onClick={() => void startPlan(plan.id)}>
                    <Play className="size-4" /> {plan.name}
                  </Button>
                ))}
              </div>
            </div>
          </div>
        </Card>
      )}
    </div>
  )
}
