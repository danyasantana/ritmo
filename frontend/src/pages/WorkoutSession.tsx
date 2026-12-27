import { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { CheckCircle2, ChevronLeft, Clock3, Pause, Play, RotateCcw, Square, TimerReset, Volume2, VolumeX } from 'lucide-react'
import { toast } from 'sonner'
import { api } from '../api/client'
import { Badge, Button, Card, ConfirmDialog, EmptyState, Input, Label, PageHeader, Skeleton, Textarea } from '../components/ui'
import { clockNow, elapsedFromAnchor, fmtClock, formatLastRecord, restRemainingFromEndsAt, sessionTotals, statusLabel } from '../lib/session'
import type { LastExerciseRecordDto, UserProfileDto, WorkoutSessionDetailDto, WorkoutSessionExerciseDto, WorkoutSetDto, WorkoutSetStatus } from '../types'

function playBeep(enabled: boolean) {
  if (!enabled) return
  try {
    const AudioCtx = window.AudioContext || (window as unknown as { webkitAudioContext?: typeof AudioContext }).webkitAudioContext
    if (!AudioCtx) return
    const ctx = new AudioCtx()
    const osc = ctx.createOscillator()
    const gain = ctx.createGain()
    osc.type = 'sine'
    osc.frequency.value = 880
    gain.gain.value = 0.0001
    osc.connect(gain)
    gain.connect(ctx.destination)
    const now = ctx.currentTime
    gain.gain.exponentialRampToValueAtTime(0.08, now + 0.01)
    gain.gain.exponentialRampToValueAtTime(0.0001, now + 0.35)
    osc.start(now)
    osc.stop(now + 0.38)
    osc.onended = () => { void ctx.close() }
  } catch {
    // som opcional: ignora falhas do navegador
  }
}

function vibrate(enabled: boolean) {
  if (!enabled) return
  try {
    if ('vibrate' in navigator) navigator.vibrate([180, 80, 180])
  } catch {
    // vibração opcional
  }
}

type LocalSet = WorkoutSetDto
type LocalExercise = Omit<WorkoutSessionExerciseDto, 'sets'> & { sets: LocalSet[]; saving?: boolean }

export function WorkoutSession() {
  const { sessionId } = useParams()
  const navigate = useNavigate()
  const [session, setSession] = useState<WorkoutSessionDetailDto | null>(null)
  const [exercises, setExercises] = useState<LocalExercise[]>([])
  const [profile, setProfile] = useState<UserProfileDto | null>(null)
  const [lastRecords, setLastRecords] = useState<Record<string, LastExerciseRecordDto | null>>({})
  const [loading, setLoading] = useState(true)
  const [finishing, setFinishing] = useState(false)
  const [togglingPause, setTogglingPause] = useState(false)
  const [cancelOpen, setCancelOpen] = useState(false)
  const [sessionNotes, setSessionNotes] = useState('')
  const [savingNotes, setSavingNotes] = useState(false)
  const [elapsedAnchor, setElapsedAnchor] = useState({ seconds: 0, atMs: 0 })
  const [nowMs, setNowMs] = useState(0)

  const [restSecondsDefault, setRestSecondsDefault] = useState(60)
  const [restEndsAt, setRestEndsAt] = useState<number | null>(null)
  const [restPausedRemaining, setRestPausedRemaining] = useState(0)
  const [restLabel, setRestLabel] = useState<string | null>(null)

  function applySession(updated: WorkoutSessionDetailDto) {
    const receivedAt = clockNow()
    setSession(updated)
    setElapsedAnchor({ seconds: updated.elapsedSeconds, atMs: receivedAt })
    setNowMs(receivedAt)
  }

  function pauseRest() {
    if (restEndsAt === null) return
    setRestPausedRemaining(restRemainingFromEndsAt(restEndsAt, clockNow()))
    setRestEndsAt(null)
  }

  useEffect(() => {
    void (async () => {
      if (!sessionId) return
      setLoading(true)
      try {
        const [s, p] = await Promise.all([api.getWorkoutSession(sessionId), api.getProfile().catch(() => null)])
        applySession(s)
        setExercises(s.exercises.map((e) => ({ ...e, sets: e.sets.map((x) => ({ ...x })) })))
        setSessionNotes(s.sessionNotes ?? '')
        setProfile(p)

        const records = await Promise.all(
          s.exercises.map((e) => api.getLastExerciseRecord(s.id, e.id).catch(() => null)),
        )
        setLastRecords(Object.fromEntries(s.exercises.map((e, i) => [e.id, records[i]])))
      } catch (err) {
        toast.error(err instanceof Error ? err.message : 'Falha ao carregar sessão.')
      } finally {
        setLoading(false)
      }
    })()
  }, [sessionId])

  useEffect(() => {
    if (session?.status !== 'InProgress' && restEndsAt === null) return
    const tick = () => setNowMs(clockNow())
    const id = window.setInterval(tick, 250)
    window.addEventListener('visibilitychange', tick)
    window.addEventListener('focus', tick)
    return () => {
      window.clearInterval(id)
      window.removeEventListener('visibilitychange', tick)
      window.removeEventListener('focus', tick)
    }
  }, [session?.status, restEndsAt])

  const restRemaining = restEndsAt !== null
    ? restRemainingFromEndsAt(restEndsAt, nowMs)
    : restPausedRemaining

  useEffect(() => {
    if (restEndsAt === null) return
    const id = window.setTimeout(() => {
      setRestEndsAt(null)
      setRestPausedRemaining(0)
      playBeep(profile?.restTimerSoundEnabled ?? true)
      vibrate(profile?.restTimerVibrationEnabled ?? true)
      toast.success('Descanso concluído.')
    }, Math.max(0, restEndsAt - clockNow()))
    return () => window.clearTimeout(id)
  }, [restEndsAt, profile])

  const canEdit = session?.status === 'InProgress'
  const isPaused = session?.status === 'Paused'
  const allSets = useMemo(() => exercises.flatMap((e) => e.sets), [exercises])
  const totals = useMemo(() => sessionTotals(allSets), [allSets])
  const elapsedSeconds = elapsedFromAnchor(elapsedAnchor.seconds, elapsedAnchor.atMs, nowMs, session?.status === 'InProgress')
  const weightUnit = profile?.weightUnit ?? 'kg'

  function updateSet(exerciseId: string, setId: string, patch: Partial<LocalSet>) {
    setExercises((prev) => prev.map((ex) => ex.id !== exerciseId ? ex : ({
      ...ex,
      sets: ex.sets.map((s) => s.id === setId ? { ...s, ...patch } : s),
    })))
  }

  function startRest(seconds: number, label: string) {
    const value = Math.max(5, Math.min(3600, Math.floor(seconds || 60)))
    const startedAt = clockNow()
    setRestSecondsDefault(value)
    setRestPausedRemaining(0)
    setRestLabel(label)
    setRestEndsAt(startedAt + value * 1000)
    setNowMs(startedAt)
  }

  function toggleRest() {
    if (restEndsAt !== null) {
      pauseRest()
      return
    }
    const remaining = Math.max(5, restPausedRemaining > 0 ? restPausedRemaining : restSecondsDefault)
    const startedAt = clockNow()
    setRestLabel((prev) => prev ?? 'Descanso manual')
    setRestPausedRemaining(0)
    setRestEndsAt(startedAt + remaining * 1000)
    setNowMs(startedAt)
  }

  async function saveExercise(exercise: LocalExercise, silent = false) {
    if (!sessionId || !canEdit) return
    setExercises((prev) => prev.map((e) => e.id === exercise.id ? { ...e, saving: true } : e))
    try {
      const updated = await api.updateWorkoutSessionExerciseSets(sessionId, exercise.id, {
        notes: exercise.notes ?? null,
        sets: exercise.sets.map((s) => ({
          id: s.id,
          reps: s.reps ?? null,
          load: s.load ?? null,
          status: s.status,
          notes: s.notes ?? null,
        })),
      })
      applySession(updated)
      if (!silent) toast.success('Séries salvas.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao salvar séries.')
    } finally {
      setExercises((prev) => prev.map((e) => e.id === exercise.id ? { ...e, saving: false } : e))
    }
  }

  async function saveSessionNotes() {
    if (!sessionId) return
    setSavingNotes(true)
    try {
      const updated = await api.updateWorkoutSession(sessionId, sessionNotes.trim() || null)
      applySession(updated)
      toast.success('Observação da sessão salva.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao salvar observação.')
    } finally {
      setSavingNotes(false)
    }
  }

  async function togglePause() {
    if (!sessionId) return
    setTogglingPause(true)
    try {
      const updated = isPaused
        ? await api.resumeWorkoutSession(sessionId)
        : await api.pauseWorkoutSession(sessionId)
      applySession(updated)
      if (!isPaused) pauseRest()
      toast.success(isPaused ? 'Sessão retomada.' : 'Sessão pausada.')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao atualizar sessão.')
    } finally {
      setTogglingPause(false)
    }
  }

  async function finishSession() {
    if (!sessionId) return
    setFinishing(true)
    try {
      await api.finishWorkoutSession(sessionId, sessionNotes.trim() || null)
      toast.success('Treino concluído!')
      navigate('/historico')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao concluir treino.')
    } finally {
      setFinishing(false)
    }
  }

  async function cancelSession() {
    if (!sessionId) return
    try {
      await api.cancelWorkoutSession(sessionId)
      toast.success('Sessão cancelada.')
      navigate('/treinos')
    } catch (err) {
      toast.error(err instanceof Error ? err.message : 'Falha ao cancelar sessão.')
    }
  }

  if (loading) {
    return <div className="space-y-4"><Skeleton className="h-10 w-64" /><Skeleton className="h-40" /><Skeleton className="h-40" /></div>
  }

  if (!session) {
    return <Card><EmptyState icon={<TimerReset className="size-6" />} text="Sessão não encontrada." action={<Link to="/treinos" className="text-sm font-medium text-pulse-400 hover:text-pulse-300">Voltar aos treinos</Link>} /></Card>
  }

  return (
    <div className="space-y-6">
      <div>
        <button type="button" onClick={() => navigate(-1)} className="mb-2 inline-flex items-center gap-1 text-sm text-ink-400 hover:text-ink-200">
          <ChevronLeft className="size-4" /> Voltar
        </button>
        <PageHeader
          title={session.workoutPlanName}
          subtitle={canEdit ? 'Registre suas séries e marque o descanso entre elas.' : isPaused ? 'Sessão pausada. Retome para continuar registrando.' : 'Sessão finalizada (visualização).'}
          action={
            canEdit || isPaused ? (
              <div className="flex flex-wrap items-center gap-2">
                <Button variant="secondary" type="button" onClick={() => void togglePause()} disabled={togglingPause}>
                  {isPaused ? <Play className="size-4" /> : <Pause className="size-4" />}
                  {isPaused ? 'Retomar sessão' : 'Pausar sessão'}
                </Button>
                <Button variant="secondary" type="button" onClick={() => setCancelOpen(true)}>Cancelar sessão</Button>
                <Button type="button" onClick={() => void finishSession()} disabled={finishing}><CheckCircle2 className="size-4" /> {finishing ? 'Concluindo...' : 'Concluir treino'}</Button>
              </div>
            ) : (
              <Badge tone={session.status === 'Completed' ? 'ok' : 'default'}>{statusLabel(session.status)}</Badge>
            )
          }
        />
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-[1fr_320px]">
        <div className="space-y-4">
          <Card className="flex flex-wrap items-center gap-4">
            <div><p className="text-xs text-ink-500">Progresso</p><p className="font-display text-xl font-semibold text-ink-50">{totals.completedSets}/{totals.totalSets} séries</p></div>
            <div><p className="text-xs text-ink-500">Volume</p><p className="font-display text-xl font-semibold text-ink-50">{totals.totalVolume > 0 ? `${totals.totalVolume.toLocaleString('pt-BR')} ${weightUnit}` : '—'}</p></div>
            <div><p className="text-xs text-ink-500">Tempo decorrido</p><p className="font-display text-xl font-semibold text-ink-50">{fmtClock(elapsedSeconds)}</p></div>
            <div><p className="text-xs text-ink-500">Status</p><p className="text-sm text-ink-200">{statusLabel(session.status)}</p></div>
          </Card>

          {exercises.map((exercise, exIndex) => {
            const last = lastRecords[exercise.id]
            const suggestedRest = exercise.restSeconds ?? restSecondsDefault
            return (
              <Card key={exercise.id}>
                <div className="mb-4 flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
                  <div>
                    <div className="flex items-center gap-2">
                      <h2 className="font-display text-lg font-semibold text-ink-50">{exIndex + 1}. {exercise.exerciseName}</h2>
                      {exercise.muscleGroup && <Badge tone="accent">{exercise.muscleGroup}</Badge>}
                    </div>
                    <p className="mt-1 text-sm text-ink-400">
                      {exercise.sets.length} séries planejadas{suggestedRest ? ` • descanso sugerido: ${suggestedRest}s` : ''}
                    </p>
                    <p className="mt-1 text-xs text-ink-500">
                      {last ? `Último registro: ${formatLastRecord(last, weightUnit)}` : 'Sem registro anterior deste exercício.'}
                    </p>
                  </div>
                  {canEdit && (
                    <div className="flex items-center gap-2">
                      <Button type="button" variant="secondary" className="px-3 py-2" onClick={() => startRest(suggestedRest, exercise.exerciseName)}>
                        <Clock3 className="size-4" /> Descanso
                      </Button>
                      <Button type="button" variant="ghost" className="px-3 py-2" onClick={() => void saveExercise(exercise)} disabled={exercise.saving}>
                        {exercise.saving ? 'Salvando...' : 'Salvar séries'}
                      </Button>
                    </div>
                  )}
                </div>

                <div className="space-y-2">
                  {exercise.sets.map((set, setIndex) => (
                    <div key={set.id} className={`grid grid-cols-1 gap-2 rounded-xl border p-3 sm:grid-cols-[72px_1fr_1fr_140px_1fr] sm:items-end ${set.status === 'Completed' ? 'border-emerald-500/20 bg-emerald-500/5' : set.status === 'Skipped' ? 'border-amber-500/20 bg-amber-500/5' : 'border-surface-700/70 bg-surface-900/40'}`}>
                      <div>
                        <p className="text-xs text-ink-500">Série</p>
                        <p className="mt-1 text-sm font-medium text-ink-100">{setIndex + 1}</p>
                        {set.plannedReps && <p className="text-[11px] text-ink-500">Meta: {set.plannedReps}</p>}
                      </div>
                      <div>
                        <Label htmlFor={`reps-${set.id}`}>Reps</Label>
                        <Input id={`reps-${set.id}`} type="number" min={0} value={set.reps ?? ''} disabled={!canEdit} onChange={(e) => updateSet(exercise.id, set.id, { reps: e.target.value === '' ? null : Number(e.target.value) })} onBlur={() => void saveExercise(exercise, true)} />
                      </div>
                      <div>
                        <Label htmlFor={`load-${set.id}`}>Carga ({weightUnit})</Label>
                        <Input id={`load-${set.id}`} type="number" min={0} step="0.5" value={set.load ?? ''} disabled={!canEdit} onChange={(e) => updateSet(exercise.id, set.id, { load: e.target.value === '' ? null : Number(e.target.value) })} onBlur={() => void saveExercise(exercise, true)} />
                      </div>
                      <div>
                        <Label htmlFor={`status-${set.id}`}>Status</Label>
                        <select
                          id={`status-${set.id}`}
                          value={set.status}
                          disabled={!canEdit}
                          onChange={(e) => {
                            const status = e.target.value as WorkoutSetStatus
                            const next = { ...exercise, sets: exercise.sets.map((s) => s.id === set.id ? { ...s, status } : s) }
                            updateSet(exercise.id, set.id, { status })
                            void saveExercise(next, true)
                            if (status === 'Completed') startRest(suggestedRest, exercise.exerciseName)
                          }}
                          className="w-full rounded-xl border border-surface-600 bg-surface-900/70 px-3.5 py-2.5 text-sm text-ink-100 outline-none focus:border-pulse-400/60 disabled:opacity-60"
                        >
                          <option value="Planned">Planejada</option>
                          <option value="Completed">Concluída</option>
                          <option value="Skipped">Pulada</option>
                        </select>
                      </div>
                      <div>
                        <Label htmlFor={`note-${set.id}`}>Obs. da série</Label>
                        <Input id={`note-${set.id}`} value={set.notes ?? ''} disabled={!canEdit} onChange={(e) => updateSet(exercise.id, set.id, { notes: e.target.value })} onBlur={() => void saveExercise(exercise, true)} placeholder="Opcional" />
                      </div>
                    </div>
                  ))}
                </div>

                <div className="mt-4">
                  <Label htmlFor={`exnote-${exercise.id}`}>Observação do exercício</Label>
                  <Textarea id={`exnote-${exercise.id}`} rows={2} value={exercise.notes ?? ''} disabled={!canEdit} onChange={(e) => setExercises((prev) => prev.map((x) => x.id === exercise.id ? { ...x, notes: e.target.value } : x))} onBlur={() => void saveExercise(exercise, true)} placeholder="Como foi a execução, ajustes, etc." />
                </div>
              </Card>
            )
          })}

          <Card>
            <div className="mb-3 flex items-center justify-between gap-3">
              <div>
                <h2 className="text-sm font-semibold text-ink-100">Observação da sessão</h2>
                <p className="text-xs text-ink-500">Anote como foi o treino no geral.</p>
              </div>
              {canEdit && <Button type="button" variant="secondary" onClick={() => void saveSessionNotes()} disabled={savingNotes}>{savingNotes ? 'Salvando...' : 'Salvar observação'}</Button>}
            </div>
            <Textarea rows={4} value={sessionNotes} onChange={(e) => setSessionNotes(e.target.value)} disabled={!canEdit} placeholder="Ex.: boa energia, aumentei carga no supino..." />
          </Card>
        </div>

        <div className="space-y-4">
          <Card className="border-pulse-500/20 bg-gradient-to-b from-pulse-600/15 to-surface-800">
            <div className="flex items-center justify-between gap-3">
              <div>
                <p className="text-sm text-pulse-200">Descanso</p>
                <p className="mt-1 font-display text-4xl font-semibold tracking-tight text-ink-50">{fmtClock(restRemaining)}</p>
                <p className="mt-1 text-xs text-ink-400">{restLabel ? `Após: ${restLabel}` : 'Pronto para iniciar.'}</p>
              </div>
              <div className="flex size-12 items-center justify-center rounded-2xl bg-pulse-500/15 text-pulse-300 ring-1 ring-pulse-400/20">
                <Clock3 className="size-6" />
              </div>
            </div>

            <div className="mt-4">
              <Label htmlFor="rest-seconds">Tempo (segundos)</Label>
              <Input id="rest-seconds" type="number" min={5} max={3600} value={restSecondsDefault} onChange={(e) => setRestSecondsDefault(Number(e.target.value || 60))} />
            </div>

            <div className="mt-4 flex flex-wrap gap-2">
              <Button type="button" onClick={toggleRest}>
                {restEndsAt !== null ? <Pause className="size-4" /> : <Play className="size-4" />}
                {restEndsAt !== null ? 'Pausar' : 'Iniciar'}
              </Button>
              <Button type="button" variant="ghost" onClick={() => { setRestEndsAt(null); setRestPausedRemaining(restSecondsDefault) }}>
                <RotateCcw className="size-4" /> Reiniciar
              </Button>
              <Button type="button" variant="ghost" onClick={() => { setRestEndsAt(null); setRestPausedRemaining(0); setRestLabel(null) }}>
                <Square className="size-4" /> Zerar
              </Button>
            </div>

            <div className="mt-4 flex items-center gap-2 text-xs text-ink-400">
              {(profile?.restTimerSoundEnabled ?? true) ? <Volume2 className="size-4" /> : <VolumeX className="size-4" />}
              <span>
                Aviso visual sempre ativo. Som {profile?.restTimerSoundEnabled ? 'ligado' : 'desligado'} e vibração {profile?.restTimerVibrationEnabled ? 'ligada' : 'desligada'} (ajuste no Perfil).
              </span>
            </div>
          </Card>

          <Card>
            <p className="text-sm font-semibold text-ink-100">Dicas rápidas</p>
            <ul className="mt-3 space-y-2 text-sm text-ink-400">
              <li>• Marque a série como <span className="text-ink-200">Concluída</span> para iniciar o descanso sugerido pela ficha.</li>
              <li>• As séries são salvas automaticamente ao sair do campo.</li>
              <li>• Você pode pausar a sessão, sair e voltar depois.</li>
            </ul>
          </Card>
        </div>
      </div>

      <ConfirmDialog
        open={cancelOpen}
        onOpenChange={setCancelOpen}
        title="Cancelar sessão"
        description="A sessão será marcada como cancelada. Você poderá iniciar outra ficha depois."
        confirmLabel="Cancelar sessão"
        onConfirm={cancelSession}
      />
    </div>
  )
}
