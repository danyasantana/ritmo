import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import { CalendarDays, ChevronLeft, ChevronRight, Save } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, EmptyState, PageHeader, Skeleton } from '../components/ui'
import type { ScheduleEntryDto, WorkoutPlanSummaryDto, WorkoutSessionSummaryDto } from '../types'

const DAY_NAMES = ['Domingo', 'Segunda', 'Terça', 'Quarta', 'Quinta', 'Sexta', 'Sábado']
const WEEKDAYS = ['D', 'S', 'T', 'Q', 'Q', 'S', 'S']

function sameDay(a: Date, b: Date): boolean {
  return a.getFullYear() === b.getFullYear() && a.getMonth() === b.getMonth() && a.getDate() === b.getDate()
}

function monthRange(cursor: Date): { from: string; to: string } {
  const first = new Date(cursor.getFullYear(), cursor.getMonth(), 1)
  const last = new Date(cursor.getFullYear(), cursor.getMonth() + 1, 0)
  return {
    from: new Date(first.getFullYear(), first.getMonth(), first.getDate(), 0, 0, 0).toISOString(),
    to: new Date(last.getFullYear(), last.getMonth(), last.getDate(), 23, 59, 59).toISOString(),
  }
}

export function Schedule() {
  const [plans, setPlans] = useState<WorkoutPlanSummaryDto[]>([])
  const [entries, setEntries] = useState<ScheduleEntryDto[]>([])
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [view, setView] = useState<'week' | 'month'>('week')
  const [cursor, setCursor] = useState(() => new Date(new Date().getFullYear(), new Date().getMonth(), 1))
  const [monthSessions, setMonthSessions] = useState<WorkoutSessionSummaryDto[]>([])
  const [selectedDay, setSelectedDay] = useState<number | null>(null)

  async function load() {
    setLoading(true)
    try {
      const [p, s] = await Promise.all([api.listWorkoutPlans(), api.getSchedule()])
      setPlans(p)
      setEntries(s)
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar planejamento.')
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

  useEffect(() => {
    if (view !== 'month') return
    void (async () => {
      try {
        const range = monthRange(cursor)
        setMonthSessions((await api.listWorkoutSessions({ ...range, pageSize: 100 })).items)
      } catch (err) {
        toast.error(err instanceof Error ? err.message : 'Falha ao carregar sessões do mês.')
      }
    })()
  }, [view, cursor])

  const monthCells = useMemo(() => {
    const year = cursor.getFullYear()
    const month = cursor.getMonth()
    const firstWeekday = new Date(year, month, 1).getDay()
    const days = new Date(year, month + 1, 0).getDate()
    const cells: (number | null)[] = Array.from({ length: firstWeekday }, () => null)
    for (let day = 1; day <= days; day += 1) cells.push(day)
    while (cells.length % 7 !== 0) cells.push(null)
    return cells
  }, [cursor])

  function setDay(dayOfWeek: number, workoutPlanId: string | null) {
    setEntries((prev) => prev.map((e) => (e.dayOfWeek === dayOfWeek ? { ...e, workoutPlanId, workoutPlanName: plans.find((p) => p.id === workoutPlanId)?.name ?? null } : e)))
  }

  async function handleSave() {
    setSaving(true)
    try {
      const saved = await api.updateSchedule(entries.map((e) => ({ dayOfWeek: e.dayOfWeek, workoutPlanId: e.workoutPlanId })))
      setEntries(saved)
      toast.success('Planejamento salvo.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao salvar planejamento.')
    } finally {
      setSaving(false)
    }
  }

  const sortedEntries = [...entries].sort((a, b) => a.dayOfWeek - b.dayOfWeek)
  const selectedDate = selectedDay ? new Date(cursor.getFullYear(), cursor.getMonth(), selectedDay) : null
  const selectedEntry = selectedDate ? entries.find((e) => e.dayOfWeek === selectedDate.getDay()) : null
  const selectedSessions = selectedDate
    ? monthSessions.filter((s) => sameDay(new Date(s.startedAt), selectedDate!))
    : []

  return (
    <div className="space-y-6">
      <PageHeader
        title="Calendário"
        subtitle="Associe fichas aos dias da semana e acompanhe os treinos realizados."
        action={
          <div className="flex items-center gap-2 rounded-xl border border-surface-700 bg-surface-900/60 p-1">
            <button
              type="button"
              onClick={() => setView('week')}
              className={`rounded-lg px-3 py-1.5 text-sm ${view === 'week' ? 'bg-pulse-500 text-white' : 'text-ink-400 hover:text-ink-100'}`}
            >
              Semanal
            </button>
            <button
              type="button"
              onClick={() => setView('month')}
              className={`rounded-lg px-3 py-1.5 text-sm ${view === 'month' ? 'bg-pulse-500 text-white' : 'text-ink-400 hover:text-ink-100'}`}
            >
              Mensal
            </button>
          </div>
        }
      />

      {view === 'week' ? (
        <Card className="space-y-3">
          <div className="mb-2 flex items-center justify-between gap-3">
            <h2 className="text-sm font-semibold text-ink-100">Planejamento semanal</h2>
            <Button type="button" onClick={handleSave} disabled={saving || loading}>
              <Save className="size-4" /> {saving ? 'Salvando...' : 'Salvar planejamento'}
            </Button>
          </div>
          {loading ? (
            <div className="space-y-2">{Array.from({ length: 7 }).map((_, i) => <Skeleton key={i} className="h-14" />)}</div>
          ) : plans.length === 0 ? (
            <EmptyState icon={<CalendarDays className="size-6" />} text="Crie pelo menos uma ficha para montar seu planejamento semanal." />
          ) : (
            sortedEntries.map((entry) => (
              <div key={entry.dayOfWeek} className="grid grid-cols-1 items-center gap-3 rounded-xl border border-surface-700/70 bg-surface-900/40 p-4 sm:grid-cols-[180px_1fr]">
                <div>
                  <p className="font-medium text-ink-100">{DAY_NAMES[entry.dayOfWeek]}</p>
                  <p className="text-xs text-ink-500">Treino planejado</p>
                </div>
                <select
                  value={entry.workoutPlanId ?? ''}
                  onChange={(e) => setDay(entry.dayOfWeek, e.target.value || null)}
                  className="w-full rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60"
                  aria-label={`Ficha para ${DAY_NAMES[entry.dayOfWeek]}`}
                >
                  <option value="">Descanso / sem ficha</option>
                  {plans.filter((p) => !p.isArchived).map((plan) => <option key={plan.id} value={plan.id}>{plan.name}</option>)}
                </select>
              </div>
            ))
          )}
        </Card>
      ) : (
        <>
          <Card>
            <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
              <div className="flex items-center gap-2">
                <Button variant="secondary" type="button" className="px-2.5 py-2" aria-label="Mês anterior" onClick={() => { setCursor(new Date(cursor.getFullYear(), cursor.getMonth() - 1, 1)); setSelectedDay(null) }}>
                  <ChevronLeft className="size-4" />
                </Button>
                <h2 className="min-w-44 text-center font-display text-lg font-semibold capitalize text-ink-50">
                  {cursor.toLocaleDateString('pt-BR', { month: 'long', year: 'numeric' })}
                </h2>
                <Button variant="secondary" type="button" className="px-2.5 py-2" aria-label="Próximo mês" onClick={() => { setCursor(new Date(cursor.getFullYear(), cursor.getMonth() + 1, 1)); setSelectedDay(null) }}>
                  <ChevronRight className="size-4" />
                </Button>
              </div>
              <Button variant="ghost" type="button" onClick={() => { setCursor(new Date(new Date().getFullYear(), new Date().getMonth(), 1)); setSelectedDay(null) }}>
                Ir para hoje
              </Button>
            </div>

            <div className="grid grid-cols-7 gap-1.5 text-center text-[11px] text-ink-500">
              {WEEKDAYS.map((day, index) => <span key={index} className="py-1">{day}</span>)}
            </div>
            <div className="mt-1 grid grid-cols-7 gap-1.5">
              {monthCells.map((day, index) => {
                if (!day) return <div key={`empty-${index}`} className="min-h-16 rounded-lg bg-surface-900/30" />
                const date = new Date(cursor.getFullYear(), cursor.getMonth(), day)
                const planName = entries.find((e) => e.dayOfWeek === date.getDay())?.workoutPlanName
                const done = monthSessions.filter((s) => s.status === 'Completed' && sameDay(new Date(s.startedAt), date)).length
                const isToday = sameDay(date, new Date())
                return (
                  <button
                    key={day}
                    type="button"
                    onClick={() => setSelectedDay(day)}
                    className={`flex min-h-16 flex-col items-start gap-1 rounded-lg border p-2 text-left transition ${
                      selectedDay === day ? 'border-pulse-400/60 bg-pulse-500/15' : isToday ? 'border-pulse-400/30 bg-pulse-500/10' : 'border-surface-700/70 bg-surface-900/40 hover:bg-surface-800'
                    }`}
                  >
                    <span className={`text-sm font-medium ${isToday ? 'text-pulse-300' : 'text-ink-200'}`}>{day}</span>
                    {planName && <span className="w-full truncate text-[10px] text-pulse-300/80">{planName}</span>}
                    {done > 0 && <span className="text-[10px] text-emerald-300">{done} concluído{done > 1 ? 's' : ''}</span>}
                  </button>
                )
              })}
            </div>
            <p className="mt-3 text-xs text-ink-500">Dias sem programação não são tratados como falha.</p>
          </Card>

          {selectedDay && selectedDate && (
            <Card>
              <div className="mb-3 flex items-center justify-between">
                <h2 className="font-display text-lg text-ink-50">{DAY_NAMES[selectedDate.getDay()]}, {selectedDay}</h2>
                <Badge tone={selectedEntry?.workoutPlanName ? 'accent' : 'default'}>
                  {selectedEntry?.workoutPlanName ?? 'Sem ficha planejada'}
                </Badge>
              </div>
              {selectedSessions.length === 0 ? (
                <p className="text-sm text-ink-400">Nenhuma sessão registrada neste dia.</p>
              ) : (
                <div className="space-y-2">
                  {selectedSessions.map((session) => (
                    <Link
                      key={session.id}
                      to={session.status === 'InProgress' || session.status === 'Paused' ? `/treino/${session.id}` : '/historico'}
                      className="flex flex-wrap items-center justify-between gap-2 rounded-xl bg-surface-900/40 px-3 py-2.5 text-sm text-ink-200 transition hover:bg-surface-800"
                    >
                      <span>{session.workoutPlanName} • {new Date(session.startedAt).toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })}</span>
                      <Badge tone={session.status === 'Completed' ? 'ok' : session.status === 'InProgress' || session.status === 'Paused' ? 'accent' : 'warn'}>
                        {session.status === 'Completed' ? 'Concluído' : session.status === 'InProgress' ? 'Em andamento' : session.status === 'Paused' ? 'Pausado' : 'Cancelado'}
                      </Badge>
                    </Link>
                  ))}
                </div>
              )}
            </Card>
          )}
        </>
      )}
    </div>
  )
}
