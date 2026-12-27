import type { LastExerciseRecordDto, WorkoutSessionStatus } from '../types'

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
