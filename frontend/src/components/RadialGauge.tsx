interface RadialGaugeProps {
  value: number
  label: string
  size?: number
}

function getColor(v: number) {
  if (v >= 90) return { stroke: '#ef4444', text: '#ef4444' }
  if (v >= 70) return { stroke: '#f59e0b', text: '#f59e0b' }
  return { stroke: '#22c55e', text: '#22c55e' }
}

export default function RadialGauge({ value, label, size = 90 }: RadialGaugeProps) {
  const pct = Math.min(Math.max(value, 0), 100)
  const color = getColor(pct)
  const r = 36
  const cx = size / 2
  const cy = size / 2 + 8
  const circumference = Math.PI * r
  const dashOffset = circumference * (1 - pct / 100)

  return (
    <div className="flex flex-col items-center">
      <svg width={size} height={size * 0.72} viewBox={`0 0 ${size} ${size * 0.72}`}>
        {/* Track */}
        <path
          d={`M ${cx - r} ${cy} A ${r} ${r} 0 0 1 ${cx + r} ${cy}`}
          fill="none"
          stroke="var(--gauge-track)"
          strokeWidth="7"
          strokeLinecap="round"
        />
        {/* Value arc */}
        <path
          d={`M ${cx - r} ${cy} A ${r} ${r} 0 0 1 ${cx + r} ${cy}`}
          fill="none"
          stroke={color.stroke}
          strokeWidth="7"
          strokeLinecap="round"
          strokeDasharray={circumference}
          strokeDashoffset={dashOffset}
          style={{ transition: 'stroke-dashoffset 0.5s ease' }}
        />
        {/* Value text */}
        <text
          x={cx}
          y={cy - 4}
          textAnchor="middle"
          fill={color.text}
          fontSize="14"
          fontWeight="700"
          fontFamily="monospace"
        >
          {pct.toFixed(0)}%
        </text>
      </svg>
      <span className="text-xs text-slate-500 dark:text-slate-400 -mt-1">{label}</span>
    </div>
  )
}
