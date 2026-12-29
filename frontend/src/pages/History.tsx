import { useEffect, useState } from 'react'
import { CalendarRange, ChevronDown, ChevronLeft, ChevronRight, ChevronUp, Download, History as HistoryIcon, Printer } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, EmptyState, Input, Label, PageHeader, Skeleton } from '../components/ui'
import { downloadCsv } from '../lib/csv'
import type { HistorySessionDto, PagedResult, UserProfileDto, WorkoutPlanSummaryDto, WorkoutSessionDetailDto } from '../types'

const PAGE_SIZE = 10

function dateTime(iso: string): string {
  return new Date(iso).toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })
}

function duration(seconds: number | null): string {
  if (!seconds) return '—'
  return `${Math.max(1, Math.round(seconds / 60))} min`
}

function decimal(value: number): string {
  return value.toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function statusLabel(status: HistorySessionDto['status']): string {
  return status === 'Completed' ? 'Concluído' : status === 'Canceled' ? 'Cancelado' : status === 'Paused' ? 'Pausado' : 'Em andamento'
}

function toIsoDate(value: string, endOfDay = false): string | undefined {
  if (!value) return undefined
  const [year, month, day] = value.split('-').map(Number)
  const date = endOfDay
    ? new Date(year, month - 1, day, 23, 59, 59, 999)
    : new Date(year, month - 1, day, 0, 0, 0, 0)
  return date.toISOString()
}

export function History() {
  const [result, setResult] = useState<PagedResult<HistorySessionDto> | null>(null)
  const [plans, setPlans] = useState<WorkoutPlanSummaryDto[]>([])
  const [profile, setProfile] = useState<UserProfileDto | null>(null)
  const [loading, setLoading] = useState(true)
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [planId, setPlanId] = useState('')
  const [page, setPage] = useState(1)
  const [detailId, setDetailId] = useState<string | null>(null)
  const [detail, setDetail] = useState<WorkoutSessionDetailDto | null>(null)
  const [reportRows, setReportRows] = useState<HistorySessionDto[]>([])

  const filters = { from: toIsoDate(from), to: toIsoDate(to, true), workoutPlanId: planId || undefined }
  const unit = profile?.weightUnit === 'lb' ? 'lb' : 'kg'

  async function load() {
    setLoading(true)
    try {
      const [data, list, prefs] = await Promise.all([
        api.getHistory({ ...filters, page, pageSize: PAGE_SIZE }),
        api.listWorkoutPlans(true),
        api.getProfile().catch(() => null),
      ])
      setResult(data)
      setPlans(list)
      setProfile(prefs)
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar histórico.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    void (async () => {
      await load()
    })()
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [page, from, to, planId])

  async function fetchAll(): Promise<HistorySessionDto[]> {
    const first = await api.getHistory({ ...filters, page: 1, pageSize: 100 })
    const pages = await Promise.all(
      Array.from({ length: Math.max(0, first.totalPages - 1) }, (_, i) =>
        api.getHistory({ ...filters, page: i + 2, pageSize: 100 })),
    )
    return [first, ...pages].flatMap((p) => p.items)
  }

  async function exportCsv() {
    try {
      const rows = await fetchAll()
      if (rows.length === 0) {
        toast.info('Nenhuma sessão para exportar.')
        return
      }
      downloadCsv('ritmo-historico.csv', [
        ['Data', 'Ficha', 'Status', 'Duração (min)', 'Exercícios', 'Séries concluídas', 'Total de séries', `Volume (${unit})`, 'Observação'],
        ...rows.map((s) => [
          dateTime(s.startedAt),
          s.workoutPlanName,
          statusLabel(s.status),
          s.durationSeconds ? Math.round(s.durationSeconds / 60) : '',
          s.exerciseCount,
          s.completedSets,
          s.totalSets,
          s.totalVolume.toFixed(2).replace('.', ','),
          s.sessionNotes ?? '',
        ]),
      ])
      toast.success('CSV exportado.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao exportar CSV.')
    }
  }

  async function printReport() {
    try {
      const rows = await fetchAll()
      if (rows.length === 0) {
        toast.info('Nenhuma sessão para imprimir.')
        return
      }
      setReportRows(rows)
      window.setTimeout(() => window.print(), 120)
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao preparar relatório.')
    }
  }

  async function toggleDetail(id: string) {
    if (detailId === id) {
      setDetailId(null)
      setDetail(null)
      return
    }
    setDetailId(id)
    setDetail(null)
    try {
      setDetail(await api.getWorkoutSession(id))
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar detalhe da sessão.')
    }
  }

  const items = result?.items ?? []

  return (
    <div className="space-y-6">
      <PageHeader
        title="Histórico"
        subtitle="Consulte suas sessões, filtre por período ou ficha e exporte seus registros."
        action={
          <div className="flex flex-wrap gap-2">
            <Button variant="secondary" type="button" onClick={() => void exportCsv()}><Download className="size-4" /> CSV</Button>
            <Button variant="secondary" type="button" onClick={() => void printReport()}><Printer className="size-4" /> Imprimir</Button>
          </div>
        }
      />

      <Card>
        <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-4">
          <div>
            <Label htmlFor="history-from">De</Label>
            <Input id="history-from" type="date" value={from} onChange={(e) => { setFrom(e.target.value); setPage(1) }} />
          </div>
          <div>
            <Label htmlFor="history-to">Até</Label>
            <Input id="history-to" type="date" value={to} onChange={(e) => { setTo(e.target.value); setPage(1) }} />
          </div>
          <div className="sm:col-span-2">
            <Label htmlFor="history-plan">Ficha</Label>
            <select
              id="history-plan"
              value={planId}
              onChange={(e) => { setPlanId(e.target.value); setPage(1) }}
              className="w-full rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60"
            >
              <option value="">Todas as fichas</option>
              {plans.map((plan) => <option key={plan.id} value={plan.id}>{plan.name}</option>)}
            </select>
          </div>
        </div>
      </Card>

      {loading ? (
        <Card className="space-y-3">{Array.from({ length: 5 }).map((_, i) => <Skeleton key={i} className="h-16" />)}</Card>
      ) : items.length === 0 ? (
        <Card>
          <EmptyState icon={<HistoryIcon className="size-6" />} text="Nenhuma sessão encontrada para este filtro." />
        </Card>
      ) : (
        <Card className="space-y-3">
          {items.map((session) => (
            <div key={session.id} className="rounded-xl border border-surface-700/70 bg-surface-900/40">
              <button
                type="button"
                onClick={() => void toggleDetail(session.id)}
                className="flex w-full flex-col gap-2 px-4 py-3 text-left sm:flex-row sm:items-center sm:justify-between"
                aria-expanded={detailId === session.id}
              >
                <div>
                  <p className="font-medium text-ink-100">{session.workoutPlanName}</p>
                  <p className="mt-0.5 text-xs text-ink-500">{dateTime(session.startedAt)} • {duration(session.durationSeconds)}</p>
                </div>
                <div className="flex flex-wrap items-center gap-3">
                  <span className="text-xs text-ink-400">{session.completedSets}/{session.totalSets} séries</span>
                  <span className="text-xs text-ink-400">{decimal(session.totalVolume)} {unit}</span>
                  <Badge tone={session.status === 'Completed' ? 'ok' : session.status === 'Canceled' ? 'warn' : 'default'}>
                    {statusLabel(session.status)}
                  </Badge>
                  {detailId === session.id ? <ChevronUp className="size-4 text-ink-400" /> : <ChevronDown className="size-4 text-ink-400" />}
                </div>
              </button>

              {detailId === session.id && (
                <div className="border-t border-surface-700/70 px-4 py-3">
                  {!detail ? (
                    <p className="text-sm text-ink-400">Carregando detalhe...</p>
                  ) : detail.exercises.length === 0 ? (
                    <p className="text-sm text-ink-400">Sem exercícios registrados.</p>
                  ) : (
                    <div className="space-y-3">
                      {detail.exercises.map((exercise) => (
                        <div key={exercise.id}>
                          <p className="text-sm font-medium text-ink-100">{exercise.exerciseName}</p>
                          <div className="mt-1 space-y-1">
                            {exercise.sets.map((set) => (
                              <div key={set.id} className="flex flex-wrap gap-3 text-xs text-ink-400">
                                <span>Série {set.order + 1}</span>
                                <span>{set.reps ?? '—'} reps</span>
                                <span>{set.load ?? '—'} {unit}</span>
                                <span>{set.status === 'Completed' ? 'Concluída' : set.status === 'Skipped' ? 'Pulada' : 'Planejada'}</span>
                                {set.notes && <span>{set.notes}</span>}
                              </div>
                            ))}
                          </div>
                          {exercise.notes && <p className="mt-1 text-xs text-ink-500">Obs.: {exercise.notes}</p>}
                        </div>
                      ))}
                      {detail.sessionNotes && <p className="pt-2 text-sm text-ink-300">Observação: {detail.sessionNotes}</p>}
                    </div>
                  )}
                </div>
              )}
            </div>
          ))}

          {result && result.totalPages > 1 && (
            <div className="flex items-center justify-between pt-2">
              <Button variant="secondary" type="button" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
                <ChevronLeft className="size-4" /> Anterior
              </Button>
              <span className="text-sm text-ink-400">Página {result.page} de {result.totalPages} ({result.totalCount} sessões)</span>
              <Button variant="secondary" type="button" disabled={page >= result.totalPages} onClick={() => setPage((p) => p + 1)}>
                Próxima <ChevronRight className="size-4" />
              </Button>
            </div>
          )}
        </Card>
      )}

      {!loading && result && (
        <p className="flex items-center gap-2 text-xs text-ink-500">
          <CalendarRange className="size-4" /> {result.totalCount} sessões no período filtrado.
        </p>
      )}

      <div className="print-area">
        <h1>Ritmo Fitness — Histórico de treinos</h1>
        <p className="print-muted">
          Período: {from || 'início'} a {to || 'hoje'}
          {plans.find((p) => p.id === planId) ? ` • Ficha: ${plans.find((p) => p.id === planId)?.name}` : ' • Todas as fichas'}
        </p>
        <h2>Sessões</h2>
        <table>
          <thead>
            <tr>
              <th>Data</th><th>Ficha</th><th>Status</th><th>Duração</th><th>Séries</th><th>Volume ({unit})</th>
            </tr>
          </thead>
          <tbody>
            {reportRows.map((session) => (
              <tr key={session.id}>
                <td>{dateTime(session.startedAt)}</td>
                <td>{session.workoutPlanName}</td>
                <td>{statusLabel(session.status)}</td>
                <td>{duration(session.durationSeconds)}</td>
                <td>{session.completedSets}/{session.totalSets}</td>
                <td>{decimal(session.totalVolume)}</td>
              </tr>
            ))}
          </tbody>
        </table>
        {reportRows.some((s) => s.sessionNotes) && (
          <>
            <h2>Observações</h2>
            {reportRows.filter((s) => s.sessionNotes).map((s) => (
              <p key={s.id}><strong>{dateTime(s.startedAt)} — {s.workoutPlanName}:</strong> {s.sessionNotes}</p>
            ))}
          </>
        )}
      </div>
    </div>
  )
}
