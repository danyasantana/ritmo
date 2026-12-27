import { describe, expect, it } from 'vitest'
import { fmtClock, formatLastRecord, statusLabel } from './session'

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
})
