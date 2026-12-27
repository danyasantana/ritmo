import { useEffect, useState } from 'react'
import { ChartColumnBig, Download, Printer, TrendingUp } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { FrequencyBars } from '../components/FrequencyBars'
import { Badge, Button, Card, EmptyState, PageHeader, Skeleton, StatCard } from '../components/ui'
import { downloadCsv } from '../lib/csv'
import type { ExerciseHistoryDto, ProgressSummaryDto, UserProfileDto } from '../types'

function decimal(value: number): string {
  return value.toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function dateLabel(iso: string): string {
  return new Date(iso).toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' })
}

export function Progress() {
  const [summary, setSummary] = useState<ProgressSummaryDto | null>(null)
  const [profile, setProfile] = useState<UserProfileDto | null>(null)
  const [loading, setLoading] = useState(true)
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [exercise, setExercise] = useState<ExerciseHistoryDto | null>(null)
  const [loadingExercise, setLoadingExercise] = useState(false)

  const unit = profile?.weightUnit === 'lb' ? 'lb' : 'kg'

  useEffect(() => {
    void (async () => {
      try {
        const [data, prefs] = await Promise.all([
          api.getProgressSummary(),
          api.getProfile().catch(() => null),
        ])
        setSummary(data)
        setProfile(prefs)
      } catch (err) {
        toast.error(err instanceof Error ? err.message : 'Falha ao carregar evolução.')
      } finally {
        setLoading(false)
      }
    })()
  }, [])

  async function selectExercise(id: string) {
    if (selectedId === id) return
    setSelectedId(id)
    setExercise(null)
    setLoadingExercise(true)
    try {
      setExercise(await api.getExerciseProgress(id))
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao carregar histórico do exercício.')
    } finally {
      setLoadingExercise(false)
    }
  }

  function exportCsv() {
    if (!summary) return
    downloadCsv('ritmo-evolucao.csv', [
      ['Indicador', 'Valor'],
      ['Sessões concluídas', summary.totalSessions],
      ['Sessões na semana', summary.sessionsThisWeek],
      ['Sessões no mês', summary.sessionsThisMonth],
      ['Séries concluídas', summary.completedSets],
      [`Volume total (${unit})`, summary.totalVolume.toFixed(2).replace('.', ',')],
      ['Comparação', `Últimos 28 dias: ${summary.comparison.currentSessions} sessões / ${decimal(summary.comparison.currentVolume)} ${unit}`],
      ['Comparação anterior', `28 dias anteriores: ${summary.comparison.previousSessions} sessões / ${decimal(summary.comparison.previousVolume)} ${unit}`],
      [],
      ['Frequência semanal', 'Sessões'],
      ...summary.weeklyFrequency.map((p) => [p.label, p.sessions]),
      [],
      ['Frequência mensal', 'Sessões'],
      ...summary.monthlyFrequency.map((p) => [p.label, p.sessions]),
      [],
      ['Exercício', 'Sessões', 'Séries', 'Volume', 'Melhor carga', 'Melhor reps'],
      ...summary.exercises.map((e) => [
        e.exerciseName,
        e.sessions,
        e.completedSets,
        e.totalVolume.toFixed(2).replace('.', ','),
        e.bestLoad?.toFixed(2).replace('.', ',') ?? '',
        e.bestReps ?? '',
      ]),
    ])
    toast.success('CSV exportado.')
  }

  const maxLoad = Math.max(1, ...(exercise?.points.map((p) => p.bestLoad ?? 0) ?? []))
  const maxReps = Math.max(1, ...(exercise?.points.map((p) => p.totalReps ?? 0) ?? []))

  return (
    <div className="space-y-6">
      <PageHeader
        title="Evolução"
        subtitle="Frequência, volume e desempenho dos seus treinos registrados."
        action={
          <div className="flex flex-wrap gap-2">
            <Button variant="secondary" type="button" onClick={exportCsv} disabled={!summary}><Download className="size-4" /> CSV</Button>
            <Button variant="secondary" type="button" onClick={() => window.print()} disabled={!summary}><Printer className="size-4" /> Imprimir</Button>
          </div>
        }
      />

      {loading ? (
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
          {Array.from({ length: 4 }).map((_, i) => <Skeleton key={i} className="h-28" />)}
        </div>
      ) : !summary || summary.totalSessions === 0 ? (
        <Card>
          <EmptyState
            icon={<ChartColumnBig className="size-6" />}
            text="Conclua sessões de treino para acompanhar sua evolução."
          />
        </Card>
      ) : (
        <>
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
            <StatCard label="Sessões concluídas" value={String(summary.totalSessions)} hint={`${summary.sessionsThisWeek} nesta semana`} accent />
            <StatCard label="Volume total" value={`${decimal(summary.totalVolume)} ${unit}`} hint="Soma de repetições × carga nas séries concluídas" />
            <StatCard label="Séries concluídas" value={String(summary.completedSets)} hint={`${summary.totalSets} séries planejadas`} />
            <StatCard label="Tempo médio" value={summary.averageDurationSeconds ? `${Math.round(summary.averageDurationSeconds / 60)} min` : '—'} hint="Por sessão concluída" />
          </div>

          <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
            <Card>
              <h2 className="mb-4 text-sm font-semibold text-ink-100">Frequência semanal (8 semanas)</h2>
              <FrequencyBars periods={summary.weeklyFrequency} />
            </Card>
            <Card>
              <h2 className="mb-4 text-sm font-semibold text-ink-100">Frequência mensal (6 meses)</h2>
              <FrequencyBars periods={summary.monthlyFrequency} />
            </Card>
          </div>

          <Card>
            <div className="flex items-start gap-3">
              <div className="flex size-10 items-center justify-center rounded-xl bg-pulse-500/15 text-pulse-300 ring-1 ring-pulse-400/20">
                <TrendingUp className="size-5" />
              </div>
              <div className="flex-1">
                <h2 className="text-sm font-semibold text-ink-100">Comparação entre períodos</h2>
                <div className="mt-3 grid grid-cols-1 gap-3 sm:grid-cols-2">
                  <div className="rounded-xl border border-pulse-500/20 bg-pulse-500/5 p-4">
                    <p className="text-xs text-ink-400">Últimos 28 dias</p>
                    <p className="mt-1 font-display text-xl text-ink-50">{summary.comparison.currentSessions} sessões</p>
                    <p className="mt-1 text-xs text-ink-400">{decimal(summary.comparison.currentVolume)} {unit} • {summary.comparison.currentSets} séries</p>
                  </div>
                  <div className="rounded-xl border border-surface-700/70 bg-surface-900/40 p-4">
                    <p className="text-xs text-ink-400">28 dias anteriores</p>
                    <p className="mt-1 font-display text-xl text-ink-50">{summary.comparison.previousSessions} sessões</p>
                    <p className="mt-1 text-xs text-ink-400">{decimal(summary.comparison.previousVolume)} {unit} • {summary.comparison.previousSets} séries</p>
                  </div>
                </div>
              </div>
            </div>
          </Card>

          <Card>
            <h2 className="mb-1 text-sm font-semibold text-ink-100">Desempenho por exercício</h2>
            <p className="mb-4 text-xs text-ink-500">Selecione um exercício para ver seu histórico de carga e repetições.</p>
            <div className="space-y-2">
              {summary.exercises.map((item) => (
                <button
                  key={item.exerciseId ?? item.exerciseName}
                  type="button"
                  onClick={() => item.exerciseId && void selectExercise(item.exerciseId)}
                  disabled={!item.exerciseId}
                  className={`flex w-full flex-col gap-2 rounded-xl border px-4 py-3 text-left transition sm:flex-row sm:items-center sm:justify-between ${
                    selectedId === item.exerciseId
                      ? 'border-pulse-400/40 bg-pulse-500/10'
                      : 'border-surface-700/70 bg-surface-900/40 hover:bg-surface-800'
                  } disabled:opacity-60`}
                >
                  <div>
                    <p className="font-medium text-ink-100">{item.exerciseName}</p>
                    <p className="mt-0.5 text-xs text-ink-500">{item.sessions} sessões • {item.completedSets} séries</p>
                  </div>
                  <div className="flex flex-wrap items-center gap-3 text-xs text-ink-400">
                    <span>{decimal(item.totalVolume)} {unit}</span>
                    <Badge tone="accent">{item.bestLoad ? `${decimal(item.bestLoad)} ${unit}` : 'sem carga'}</Badge>
                    <span>{item.bestReps ?? '—'} reps</span>
                  </div>
                </button>
              ))}
            </div>
          </Card>

          {selectedId && (
            <Card>
              {loadingExercise ? (
                <Skeleton className="h-48" />
              ) : !exercise ? (
                <p className="text-sm text-ink-400">Não foi possível carregar este exercício.</p>
              ) : (
                <>
                  <div className="mb-4 flex flex-wrap items-center justify-between gap-3">
                    <div>
                      <h2 className="font-display text-lg text-ink-50">{exercise.exerciseName}</h2>
                      <p className="mt-1 text-xs text-ink-500">{exercise.sessions} sessões • melhor carga {exercise.bestLoad ? `${decimal(exercise.bestLoad)} ${unit}` : '—'} • melhor {exercise.bestReps ?? '—'} reps</p>
                    </div>
                    <Badge tone="ok">{decimal(exercise.totalVolume)} {unit} acumulados</Badge>
                  </div>

                  <div className="grid gap-4 sm:grid-cols-2">
                    <div>
                      <p className="mb-2 text-xs font-medium text-ink-300">Melhor carga ({unit})</p>
                      <div className="flex h-28 items-end gap-2">
                        {exercise.points.map((point) => (
                          <div key={point.sessionId} className="flex min-w-0 flex-1 flex-col items-center gap-1">
                            <span className="text-[10px] text-ink-400">{point.bestLoad ?? ''}</span>
                            <div
                              className="w-full rounded-t bg-pulse-400"
                              style={{ height: `${Math.max(4, ((point.bestLoad ?? 0) / maxLoad) * 100)}%` }}
                              title={`${dateLabel(point.startedAt)}: ${point.bestLoad ?? 0} ${unit}`}
                            />
                            <span className="text-[10px] text-ink-500">{dateLabel(point.startedAt)}</span>
                          </div>
                        ))}
                      </div>
                    </div>
                    <div>
                      <p className="mb-2 text-xs font-medium text-ink-300">Repetições totais</p>
                      <div className="flex h-28 items-end gap-2">
                        {exercise.points.map((point) => (
                          <div key={point.sessionId} className="flex min-w-0 flex-1 flex-col items-center gap-1">
                            <span className="text-[10px] text-ink-400">{point.totalReps}</span>
                            <div
                              className="w-full rounded-t bg-emerald-400"
                              style={{ height: `${Math.max(4, (point.totalReps / maxReps) * 100)}%` }}
                              title={`${dateLabel(point.startedAt)}: ${point.totalReps} repetições`}
                            />
                            <span className="text-[10px] text-ink-500">{dateLabel(point.startedAt)}</span>
                          </div>
                        ))}
                      </div>
                    </div>
                  </div>

                  <div className="mt-4 space-y-2">
                    {exercise.points.slice().reverse().map((point) => (
                      <div key={point.sessionId} className="flex flex-wrap items-center justify-between gap-2 rounded-lg bg-surface-900/40 px-3 py-2 text-xs text-ink-400">
                        <span>{dateLabel(point.startedAt)} • {point.workoutPlanName}</span>
                        <span>{point.completedSets} séries • {point.totalReps} reps • {decimal(point.totalVolume)} {unit}</span>
                      </div>
                    ))}
                  </div>
                </>
              )}
            </Card>
          )}
        </>
      )}

      <div className="print-area">
        <h1>Ritmo Fitness — Evolução</h1>
        {summary && (
          <>
            <p className="print-muted">
              {summary.totalSessions} sessões concluídas • {summary.completedSets} séries • {decimal(summary.totalVolume)} {unit} de volume
            </p>
            <h2>Frequência semanal</h2>
            <table>
              <thead><tr><th>Semana</th><th>Sessões</th></tr></thead>
              <tbody>{summary.weeklyFrequency.map((p) => <tr key={p.key}><td>{p.label}</td><td>{p.sessions}</td></tr>)}</tbody>
            </table>
            <h2>Frequência mensal</h2>
            <table>
              <thead><tr><th>Mês</th><th>Sessões</th></tr></thead>
              <tbody>{summary.monthlyFrequency.map((p) => <tr key={p.key}><td>{p.label}</td><td>{p.sessions}</td></tr>)}</tbody>
            </table>
            <h2>Desempenho por exercício</h2>
            <table>
              <thead><tr><th>Exercício</th><th>Sessões</th><th>Séries</th><th>Volume ({unit})</th><th>Melhor carga</th><th>Melhor reps</th></tr></thead>
              <tbody>
                {summary.exercises.map((e) => (
                  <tr key={e.exerciseId ?? e.exerciseName}>
                    <td>{e.exerciseName}</td><td>{e.sessions}</td><td>{e.completedSets}</td>
                    <td>{decimal(e.totalVolume)}</td><td>{e.bestLoad ? decimal(e.bestLoad) : '—'}</td><td>{e.bestReps ?? '—'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
            {exercise && (
              <>
                <h2>Histórico: {exercise.exerciseName}</h2>
                <table>
                  <thead><tr><th>Data</th><th>Ficha</th><th>Séries</th><th>Reps</th><th>Volume ({unit})</th><th>Melhor carga</th></tr></thead>
                  <tbody>
                    {exercise.points.map((p) => (
                      <tr key={p.sessionId}>
                        <td>{dateLabel(p.startedAt)}</td><td>{p.workoutPlanName}</td><td>{p.completedSets}</td>
                        <td>{p.totalReps}</td><td>{decimal(p.totalVolume)}</td><td>{p.bestLoad ? decimal(p.bestLoad) : '—'}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </>
            )}
          </>
        )}
      </div>
    </div>
  )
}
