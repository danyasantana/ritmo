import type { FrequencyPeriodDto } from '../types'

export function FrequencyBars({ periods }: { periods: FrequencyPeriodDto[] }) {
  const max = Math.max(1, ...periods.map((p) => p.sessions))
  return (
    <div className="flex h-32 items-end gap-2">
      {periods.map((period) => (
        <div key={period.key} className="flex min-w-0 flex-1 flex-col items-center gap-1.5">
          <span className="text-[11px] text-ink-400">{period.sessions || ''}</span>
          <div
            className="w-full rounded-t-md bg-gradient-to-t from-pulse-600/60 to-pulse-400"
            style={{ height: `${Math.max(period.sessions > 0 ? 8 : 2, (period.sessions / max) * 100)}%` }}
            aria-label={`${period.label}: ${period.sessions} sessões`}
          />
          <span className="w-full truncate text-center text-[10px] text-ink-500">{period.label}</span>
        </div>
      ))}
    </div>
  )
}
