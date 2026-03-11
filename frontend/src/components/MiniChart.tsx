import { AreaChart, Area, ResponsiveContainer, Tooltip } from 'recharts'
import { MetricDto } from '../types'

interface MiniChartProps {
  data: MetricDto[]
  dataKey: keyof MetricDto
  color?: string
  label?: string
}

export default function MiniChart({ data, dataKey, color = '#3b82f6', label }: MiniChartProps) {
  const chartData = [...data].reverse().map((m, i) => ({
    name: i,
    value: typeof m[dataKey] === 'number' ? m[dataKey] as number : 0
  }))

  return (
    <div>
      {label && <p className="text-xs text-slate-400 mb-1">{label}</p>}
      <ResponsiveContainer width="100%" height={60}>
        <AreaChart data={chartData}>
          <defs>
            <linearGradient id={`grad-${dataKey}`} x1="0" y1="0" x2="0" y2="1">
              <stop offset="5%" stopColor={color} stopOpacity={0.3} />
              <stop offset="95%" stopColor={color} stopOpacity={0} />
            </linearGradient>
          </defs>
          <Area
            type="monotone"
            dataKey="value"
            stroke={color}
            strokeWidth={1.5}
            fill={`url(#grad-${dataKey})`}
            dot={false}
          />
          <Tooltip
            contentStyle={{ background: '#151d35', border: '1px solid #2d3a5e', borderRadius: '8px' }}
            labelStyle={{ display: 'none' }}
            itemStyle={{ color: '#e2e8f0', fontSize: '12px' }}
            formatter={(v: number) => [`${v.toFixed(1)}%`, '']}
          />
        </AreaChart>
      </ResponsiveContainer>
    </div>
  )
}
