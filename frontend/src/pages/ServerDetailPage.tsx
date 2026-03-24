import { useState, useEffect, useCallback } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { ServerDto, MetricDto, AlertDto } from '../types'
import { serversApi, metricsApi, alertsApi } from '../services/api'
import { signalRService } from '../services/signalr'
import ServerStatusBadge from '../components/ServerStatusBadge'
import RadialGauge from '../components/RadialGauge'
import { AlertTypeBadge, AlertStatusBadge } from '../components/AlertBadge'
import {
  AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer
} from 'recharts'
import {
  ArrowLeft, Pencil, Check, X, Globe, Monitor, Clock, Activity
} from 'lucide-react'
import { formatDistanceToNow, format } from 'date-fns'

function formatUptime(seconds: number): string {
  const d = Math.floor(seconds / 86400)
  const h = Math.floor((seconds % 86400) / 3600)
  const m = Math.floor((seconds % 3600) / 60)
  const parts = []
  if (d > 0) parts.push(`${d}d`)
  if (h > 0) parts.push(`${h}h`)
  parts.push(`${m}m`)
  return parts.join(' ')
}

export default function ServerDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [server, setServer] = useState<ServerDto | null>(null)
  const [metrics, setMetrics] = useState<MetricDto[]>([])
  const [alerts, setAlerts] = useState<AlertDto[]>([])
  const [editing, setEditing] = useState(false)
  const [nickname, setNickname] = useState('')
  const [loading, setLoading] = useState(true)

  const load = useCallback(async () => {
    if (!id) return
    try {
      const [sRes, mRes, aRes] = await Promise.all([
        serversApi.getById(id),
        metricsApi.getByServer(id, 60),
        alertsApi.getByServer(id),
      ])
      setServer(sRes.data)
      setNickname(sRes.data.nickname)
      setMetrics(mRes.data)
      setAlerts(aRes.data)
    } catch {
      navigate('/servers')
    } finally {
      setLoading(false)
    }
  }, [id, navigate])

  useEffect(() => {
    load()
    const unsub = signalRService.onMetricUpdate((metric: MetricDto) => {
      if (metric.serverId === id) {
        setMetrics(prev => [metric, ...prev].slice(0, 60))
        serversApi.getById(id!).then(r => setServer(r.data)).catch(() => {})
      }
    })
    return unsub
  }, [id, load])

  const saveNickname = async () => {
    if (!id || !server) return
    try {
      await serversApi.updateNickname(id, nickname)
      setServer(prev => prev ? { ...prev, nickname } : null)
      setEditing(false)
    } catch { }
  }

  if (loading) return <div className="text-slate-400 text-center py-12">Loading...</div>
  if (!server) return null

  const latest = metrics[0]
  const ramPct = latest && latest.ramTotal > 0 ? (latest.ramUsage / latest.ramTotal) * 100 : 0
  const diskPct = latest && latest.diskTotal > 0 ? (latest.diskUsage / latest.diskTotal) * 100 : 0

  const chartData = [...metrics].reverse().map(m => ({
    time: format(new Date(m.collectedAt), 'HH:mm:ss'),
    cpu: m.cpuUsage,
    ram: m.ramTotal > 0 ? (m.ramUsage / m.ramTotal) * 100 : 0,
    disk: m.diskTotal > 0 ? (m.diskUsage / m.diskTotal) * 100 : 0,
    netIn: m.networkIn / 1024,
    netOut: m.networkOut / 1024,
  }))

  const metricCharts = [
    { key: 'cpu', label: 'CPU Usage', color: '#f59e0b', unit: '%' },
    { key: 'ram', label: 'RAM Usage', color: '#a855f7', unit: '%' },
    { key: 'disk', label: 'Disk Usage', color: '#06b6d4', unit: '%' },
    { key: 'netIn', label: 'Network In (KB/s)', color: '#22c55e', unit: 'KB/s' },
  ]

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center gap-4">
        <button
          onClick={() => navigate(-1)}
          className="p-2 rounded-lg text-slate-500 dark:text-slate-400 hover:text-slate-900 dark:hover:text-white hover:bg-slate-100 dark:hover:bg-dark-700 transition-colors"
        >
          <ArrowLeft className="w-5 h-5" />
        </button>
        <div className="flex-1">
          {editing ? (
            <div className="flex items-center gap-2">
              <input
                value={nickname}
                onChange={e => setNickname(e.target.value)}
                onKeyDown={e => {
                  if (e.key === 'Enter') saveNickname()
                  if (e.key === 'Escape') setEditing(false)
                }}
                autoFocus
                className="bg-slate-50 dark:bg-dark-700 border border-accent-blue text-slate-900 dark:text-white rounded-lg px-3 py-1 text-xl font-bold focus:outline-none"
              />
              <button
                onClick={saveNickname}
                className="p-1.5 rounded-lg bg-accent-green/20 text-accent-green hover:bg-accent-green/30"
              >
                <Check className="w-4 h-4" />
              </button>
              <button
                onClick={() => { setEditing(false); setNickname(server.nickname) }}
                className="p-1.5 rounded-lg bg-red-500/20 text-red-400 hover:bg-red-500/30"
              >
                <X className="w-4 h-4" />
              </button>
            </div>
          ) : (
            <div className="flex items-center gap-2">
              <h1 className="text-2xl font-bold text-slate-900 dark:text-white">{server.nickname}</h1>
              <button
                onClick={() => setEditing(true)}
                className="p-1.5 rounded-lg text-slate-400 hover:text-slate-900 dark:hover:text-white hover:bg-slate-100 dark:hover:bg-dark-700 transition-colors"
              >
                <Pencil className="w-4 h-4" />
              </button>
            </div>
          )}
          <p className="text-slate-500 dark:text-slate-400 mt-1">{server.hostname}</p>
        </div>
        <ServerStatusBadge status={server.status} />
      </div>

      {/* Info Cards */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
        {[
          { icon: Globe, label: 'IP Address', value: server.ipAddress },
          { icon: Monitor, label: 'Operating System', value: server.operatingSystem },
          { icon: Clock, label: 'Uptime', value: latest ? formatUptime(latest.uptime) : 'N/A' },
          {
            icon: Activity,
            label: 'Last Seen',
            value: formatDistanceToNow(new Date(server.lastSeen), { addSuffix: true })
          },
        ].map(({ icon: Icon, label, value }) => (
          <div key={label} className="bg-white dark:bg-dark-800 border border-slate-200 dark:border-dark-600 rounded-xl p-4">
            <div className="flex items-center gap-2 mb-2">
              <Icon className="w-4 h-4 text-slate-400" />
              <span className="text-xs text-slate-500 dark:text-slate-400">{label}</span>
            </div>
            <p className="text-sm font-medium text-slate-900 dark:text-white">{value}</p>
          </div>
        ))}
      </div>

      {/* Current Metrics */}
      {latest && (
        <div className="bg-white dark:bg-dark-800 border border-slate-200 dark:border-dark-600 rounded-xl p-5">
          <h2 className="text-sm font-semibold text-slate-600 dark:text-slate-300 mb-4">Current Metrics</h2>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div className="flex justify-around"><RadialGauge value={latest.cpuUsage} label="CPU" size={100} />
            <RadialGauge value={ramPct} label="MEM" size={100} />
            <RadialGauge value={diskPct} label="DISK" size={100} /></div>
          </div>
        </div>
      )}

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {metricCharts.map(({ key, label, color, unit }) => (
          <div key={key} className="bg-white dark:bg-dark-800 border border-slate-200 dark:border-dark-600 rounded-xl p-5">
            <h3 className="text-sm font-semibold text-slate-600 dark:text-slate-300 mb-4">{label}</h3>
            <ResponsiveContainer width="100%" height={200}>
              <AreaChart data={chartData}>
                <defs>
                  <linearGradient id={`g-${key}`} x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor={color} stopOpacity={0.3} />
                    <stop offset="95%" stopColor={color} stopOpacity={0} />
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke="#e2e8f0" className="dark:[stroke:#1c2642]" />
                <XAxis
                  dataKey="time"
                  tick={{ fill: '#94a3b8', fontSize: 10 }}
                  tickLine={false}
                  interval="preserveStartEnd"
                />
                <YAxis
                  tick={{ fill: '#94a3b8', fontSize: 10 }}
                  tickLine={false}
                  axisLine={false}
                  unit={unit}
                  width={45}
                />
                <Tooltip
                  contentStyle={{ background: '#151d35', border: '1px solid #2d3a5e', borderRadius: '8px' }}
                  labelStyle={{ color: '#94a3b8', fontSize: '11px' }}
                  itemStyle={{ color: '#e2e8f0', fontSize: '12px' }}
                  formatter={(v: number) => [`${v.toFixed(2)} ${unit}`, label]}
                />
                <Area
                  type="monotone"
                  dataKey={key}
                  stroke={color}
                  strokeWidth={2}
                  fill={`url(#g-${key})`}
                  dot={false}
                />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        ))}
      </div>

      {/* Alerts */}
      <div>
        <h2 className="text-lg font-semibold text-slate-900 dark:text-white mb-4">Server Alerts</h2>
        <div className="bg-white dark:bg-dark-800 border border-slate-200 dark:border-dark-600 rounded-xl overflow-hidden">
          {alerts.length === 0 ? (
            <div className="text-center py-8 text-slate-400 dark:text-slate-500 text-sm">No alerts for this server</div>
          ) : (
            <table className="w-full">
              <thead>
                <tr className="border-b border-slate-200 dark:border-dark-600">
                  <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Type</th>
                  <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Message</th>
                  <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Value</th>
                  <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Status</th>
                  <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Time</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 dark:divide-dark-600">
                {alerts.map(alert => (
                  <tr key={alert.id} className="hover:bg-slate-50 dark:hover:bg-dark-700 transition-colors">
                    <td className="px-4 py-3"><AlertTypeBadge type={alert.type} /></td>
                    <td className="px-4 py-3 text-sm text-slate-600 dark:text-slate-300">{alert.message}</td>
                    <td className="px-4 py-3 text-sm text-slate-500 dark:text-slate-400">{alert.value.toFixed(1)}%</td>
                    <td className="px-4 py-3"><AlertStatusBadge status={alert.status} /></td>
                    <td className="px-4 py-3 text-xs text-slate-400 dark:text-slate-500">
                      {formatDistanceToNow(new Date(alert.createdAt), { addSuffix: true })}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  )
}
