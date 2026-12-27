import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ArrowLeft, ChartColumnBig, Dumbbell, NotebookTabs } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, EmptyState, PageHeader, Skeleton } from '../components/ui'
import type { ExerciseDto, ExerciseHistoryDto, ExercisePlanUsageDto, UserProfileDto } from '../types'

function decimal(value: number): string {
  return value.toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })
}

function dateLabel(iso: string): string {
  return new Date(iso).toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit', year: '2-digit' })
}

export function ExerciseDetail() {
  const { exerciseId } = useParams()
  const [exercise, setExercise] = useState<ExerciseDto | null>(null)
  const [plans, setPlans] = useState<ExercisePlanUsageDto[]>([])
  const [history, setHistory] = useState<ExerciseHistoryDto | null>(null)
  const [profile, setProfile] = useState<UserProfileDto | null>(null)
  const [loading, setLoading] = useState(true)

  const unit = profile?.weightUnit === 'lb' ? 'lb' : 'kg'

  useEffect(() => {
    void (async () => {
      if (!exerciseId) return
      setLoading(true)
      try {
        const [item, usage, records, prefs] = await Promise.all([
          api.getExercise(exerciseId),
          api.getExercisePlans(exerciseId).catch(() => []),
          api.getExerciseProgress(exerciseId).catch(() => null),
          api.getProfile().catch(() => null),
        ])
        setExercise(item)
        setPlans(usage)
        setHistory(records)
        setProfile(prefs)
      } catch (err) {
        toast.error(err instanceof Error ? err.message : 'Falha ao carregar exercício.')
      } finally {
        setLoading(false)
      }
    })()
  }, [exerciseId])

  if (loading) {
    return <div className="space-y-4"><Skeleton className="h-10 w-64" /><Skeleton className="h-48" /><Skeleton className="h-48" /></div>
  }

  if (!exercise) {
    return (
      <Card>
        <EmptyState
          icon={<Dumbbell className="size-6" />}
          text="Exercício não encontrado."
          action={<Link to="/exercicios" className="text-sm font-medium text-pulse-400 hover:text-pulse-300">Voltar aos exercícios</Link>}
        />
      </Card>
    )
  }

  const maxLoad = Math.max(1, ...(history?.points.map((p) => p.bestLoad ?? 0) ?? []))
  const maxReps = Math.max(1, ...(history?.points.map((p) => p.totalReps ?? 0) ?? []))

  return (
    <div className="space-y-6">
      <div>
        <Link to="/exercicios" className="mb-2 inline-flex items-center gap-1 text-sm text-ink-400 hover:text-ink-200">
          <ArrowLeft className="size-4" /> Exercícios
        </Link>
        <PageHeader
          title={exercise.name}
          subtitle={`${exercise.primaryMuscleGroup}${exercise.equipment ? ` • ${exercise.equipment}` : ''}`}
          action={<Button type="button" variant="secondary" onClick={() => window.history.back()}>Voltar</Button>}
        />
      </div>

      <Card className="space-y-4">
        <div className="flex flex-wrap items-center gap-2">
          <Badge tone={exercise.source === 'Global' ? 'accent' : 'default'}>
            {exercise.source === 'Global' ? 'Catálogo' : 'Meu exercício'}
          </Badge>
          {exercise.isArchived && <Badge tone="warn">Arquivado</Badge>}
          {exercise.secondaryMuscleGroups && <span className="text-xs text-ink-400">Secundários: {exercise.secondaryMuscleGroups}</span>}
        </div>
        {exercise.description && (
          <div>
            <h2 className="text-sm font-semibold text-ink-100">Descrição</h2>
            <p className="mt-1 text-sm text-ink-400">{exercise.description}</p>
          </div>
        )}
        {exercise.instructions && (
          <div>
            <h2 className="text-sm font-semibold text-ink-100">Instruções</h2>
            <p className="mt-1 whitespace-pre-line text-sm text-ink-400">{exercise.instructions}</p>
          </div>
        )}
        {!exercise.description && !exercise.instructions && (
          <p className="text-sm text-ink-500">Sem descrição/instruções cadastradas.</p>
        )}
      </Card>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
        <Card>
          <div className="mb-4 flex items-center gap-2">
            <NotebookTabs className="size-4 text-pulse-400" />
            <h2 className="text-sm font-semibold text-ink-100">Fichas em que aparece</h2>
          </div>
          {plans.length === 0 ? (
            <EmptyState icon={<NotebookTabs className="size-6" />} text="Este exercício ainda não está em nenhuma ficha." />
          ) : (
            <div className="space-y-2">
              {plans.map((plan) => (
                <Link
                  key={plan.workoutPlanId}
                  to={`/treinos/${plan.workoutPlanId}`}
                  className="flex flex-wrap items-center justify-between gap-2 rounded-xl border border-surface-700/70 bg-surface-900/40 px-3 py-3 transition hover:bg-surface-800"
                >
                  <div>
                    <p className="text-sm font-medium text-ink-100">{plan.workoutPlanName}</p>
                    <p className="mt-0.5 text-xs text-ink-500">
                      {plan.plannedSets} séries • {plan.plannedReps || 'reps livre'}
                      {plan.restSeconds ? ` • ${plan.restSeconds}s` : ''}
                    </p>
                  </div>
                  {plan.isArchived && <Badge tone="warn">Arquivada</Badge>}
                </Link>
              ))}
            </div>
          )}
        </Card>

        <Card>
          <div className="mb-4 flex items-center gap-2">
            <ChartColumnBig className="size-4 text-pulse-400" />
            <h2 className="text-sm font-semibold text-ink-100">Últimos registros, carga e repetições</h2>
          </div>
          {!history || history.points.length === 0 ? (
            <EmptyState icon={<ChartColumnBig className="size-6" />} text="Ainda não há registros concluídos deste exercício." />
          ) : (
            <>
              <div className="mb-4 flex flex-wrap gap-3 text-xs text-ink-400">
                <span>{history.sessions} sessões</span>
                <span>{history.completedSets} séries</span>
                <span title="Volume = soma de repetições × carga nas séries concluídas">{decimal(history.totalVolume)} {unit} volume (reps × carga)</span>
                <span>Melhor: {history.bestLoad ? `${decimal(history.bestLoad)} ${unit}` : '—'} / {history.bestReps ?? '—'} reps</span>
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div>
                  <p className="mb-2 text-xs font-medium text-ink-300">Melhor carga ({unit})</p>
                  <div className="flex h-24 items-end gap-2">
                    {history.points.slice(-10).map((point) => (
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
                  <div className="flex h-24 items-end gap-2">
                    {history.points.slice(-10).map((point) => (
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
              <div className="mt-4 space-y-1">
                {history.points.slice(-5).reverse().map((point) => (
                  <div key={point.sessionId} className="flex flex-wrap items-center justify-between gap-2 rounded-lg bg-surface-900/40 px-3 py-2 text-xs text-ink-400">
                    <span>{dateLabel(point.startedAt)} • {point.workoutPlanName}</span>
                    <span>{point.completedSets} séries • {point.totalReps} reps • {point.bestLoad ? `${decimal(point.bestLoad)} ${unit}` : '—'}</span>
                  </div>
                ))}
              </div>
            </>
          )}
        </Card>
      </div>
    </div>
  )
}
