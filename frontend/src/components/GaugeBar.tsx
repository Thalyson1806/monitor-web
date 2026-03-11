interface GaugeBarProps {
  label: string
  value: number
  max?: number
  unit?: string
}

function getColor(pct: number) {
  if (pct >= 90) return { bar: 'bg-red-500', text: 'text-red-400' }
  if (pct >= 70) return { bar: 'bg-yellow-500', text: 'text-yellow-400' }
  return { bar: 'bg-accent-blue', text: 'text-accent-blue' }
}

export default function GaugeBar({ label, value, max = 100, unit = '%' }: GaugeBarProps) {
  const pct = Math.min((value / max) * 100, 100)
  const color = getColor(pct)

  return (
    <div>
      <div className="flex justify-between items-center mb-1">
        <span className="text-xs text-slate-400">{label}</span>
        <span className={`text-xs font-semibold ${color.text}`}>
          {unit === '%' ? `${pct.toFixed(1)}%` : `${value.toFixed(1)} / ${max.toFixed(1)} ${unit}`}
        </span>
      </div>
      <div className="h-2 bg-dark-600 rounded-full overflow-hidden">
        <div
          className={`h-full rounded-full transition-all duration-500 ${color.bar}`}
          style={{ width: `${pct}%` }}
        />
      </div>
    </div>
  )
}
