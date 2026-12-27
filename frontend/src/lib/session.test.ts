import { describe, expect, it } from 'vitest'
import { elapsedFromAnchor, fmtClock, formatLastRecord, restRemainingFromEndsAt, sessionTotals, statusLabel } from './session'

describe('session helpers', () => {
  it('formata tempo decorrido e restante', () => {
    expect(fmtClock(0)).toBe('00:00')
    expect(fmtClock(65)).toBe('01:05')
    expect(fmtClock(3661)).toBe('61:01')
    expect(fmtClock(-5)).toBe('00:00')
  })

  it('traduz status da sessão', () => {
    expect(statusLabel('InProgress')).toBe('Em andamento')
    expect(statusLabel('Paused')).toBe('Pausado')
    expect(statusLabel('Completed')).toBe('Concluído')
    expect(statusLabel('Canceled')).toBe('Cancelado')
  })

  it('formata o último registro do exercício', () => {
    const record = {
      startedAt: '2026-12-20T12:00:00Z',
      workoutPlanName: 'Treino A',
      sets: [
        { order: 0, reps: 10, load: 40, status: 'Completed' as const },
        { order: 1, reps: 8, load: 42.5, status: 'Completed' as const },
        { order: 2, reps: 8, load: null, status: 'Skipped' as const },
      ],
    }
    const text = formatLastRecord(record, 'kg')
    expect(text).toContain('10×40 kg')
    expect(text).toContain('8×42.5 kg')
    expect(text).not.toContain('Skipped')
  })

  it('informa quando não há séries concluídas', () => {
    const text = formatLastRecord({
      startedAt: '2026-12-20T12:00:00Z',
      workoutPlanName: 'Treino A',
      sets: [{ order: 0, reps: null, load: null, status: 'Planned' }],
    }, 'kg')
    expect(text).toContain('sem séries concluídas')
  })

  it('soma volume apenas das séries concluídas', () => {
    expect(sessionTotals([
      { status: 'Completed', reps: 10, load: 40 },
      { status: 'Skipped', reps: 10, load: 40 },
      { status: 'Planned', reps: 8, load: 50 },
      { status: 'Completed', reps: 8, load: 42.5 },
    ])).toEqual({ completedSets: 2, totalSets: 4, totalVolume: 740 })
  })

  it('calcula tempo decorrido a partir do âncora sem acumular ticks', () => {
    const anchorAt = 1_000_000
    expect(elapsedFromAnchor(120, anchorAt, anchorAt + 95_000, true)).toBe(215)
    expect(elapsedFromAnchor(120, anchorAt, anchorAt + 600_000, true)).toBe(720)
    expect(elapsedFromAnchor(120, anchorAt, anchorAt + 600_000, false)).toBe(120)
    expect(elapsedFromAnchor(0, anchorAt, anchorAt - 5_000, true)).toBe(0)
  })

  it('calcula descanso restante a partir do instante final', () => {
    expect(restRemainingFromEndsAt(10_000, 2_500)).toBe(8)
    expect(restRemainingFromEndsAt(10_000, 9_999)).toBe(1)
    expect(restRemainingFromEndsAt(10_000, 10_000)).toBe(0)
    expect(restRemainingFromEndsAt(10_000, 25_000)).toBe(0)
    expect(restRemainingFromEndsAt(null, 2_500)).toBe(0)
  })
})
