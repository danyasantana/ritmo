import type { LastExerciseRecordDto, WorkoutSessionStatus } from '../types'

export function clockNow(): number {
  return Date.now()
}

export function fmtClock(totalSeconds: number): string {
  const s = Math.max(0, Math.floor(totalSeconds))
  const mm = Math.floor(s / 60).toString().padStart(2, '0')
  const ss = (s % 60).toString().padStart(2, '0')
  return `${mm}:${ss}`
}

export function statusLabel(status: WorkoutSessionStatus): string {
  return status === 'InProgress'
    ? 'Em andamento'
    : status === 'Paused'
      ? 'Pausado'
      : status === 'Completed'
        ? 'Concluído'
        : 'Cancelado'
}

export function formatLastRecord(record: LastExerciseRecordDto, unit: string): string {
  const date = new Date(record.startedAt).toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' })
  const sets = record.sets.filter((s) => s.status === 'Completed' && s.reps != null)
  if (sets.length === 0) return `${date} (sem séries concluídas)`
  const summary = sets.map((s) => `${s.reps}${s.load != null ? `×${s.load} ${unit}` : ''}`).join(', ')
  return `${date} • ${summary}`
}

export function sessionTotals<T extends { status: string; reps?: number | null; load?: number | null }>(sets: T[]) {
  const completed = sets.filter((s) => s.status === 'Completed')
  return {
    completedSets: completed.length,
    totalSets: sets.length,
    totalVolume: completed.reduce((sum, s) => sum + (s.reps ?? 0) * (s.load ?? 0), 0),
  }
}

export function elapsedFromAnchor(anchorSeconds: number, anchorAtMs: number, nowMs: number, running: boolean): number {
  const base = Math.max(0, Math.floor(anchorSeconds))
  if (!running) return base
  return base + Math.max(0, Math.floor((nowMs - anchorAtMs) / 1000))
}

export function restRemainingFromEndsAt(endsAtMs: number | null, nowMs: number): number {
  if (endsAtMs === null) return 0
  return Math.max(0, Math.ceil((endsAtMs - nowMs) / 1000))
}
