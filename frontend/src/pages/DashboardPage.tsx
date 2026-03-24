import { useState, useEffect, useCallback } from 'react'
import { DashboardDto, MetricDto, AlertDto, ServerDto } from '../types'
import { dashboardApi } from '../services/api'
import { signalRService } from '../services/signalr'
import ServerCard from '../components/ServerCard'
import { Server, Wifi, WifiOff, Bell, Cpu, MemoryStick, HardDrive } from 'lucide-react'
import { formatDistanceToNow } from 'date-fns'
import { AlertTypeBadge } from '../components/AlertBadge'

export default function DashboardPage() {
  const [dashboard, setDashboard] = useState<DashboardDto | null>(null)
  const [recentAlerts, setRecentAlerts] = useState<AlertDto[]>([])
  const [loading, setLoading] = useState(true)

  const loadDashboard = useCallback(async () => {
    try {
      const res = await dashboardApi.get()
      setDashboard(res.data)
    } catch (err) {
      console.error(err)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadDashboard()
    const unsubMetric = signalRService.onMetricUpdate((_: MetricDto) => loadDashboard())
    const unsubAlert = signalRService.onNewAlert((alert: AlertDto) => {
      setRecentAlerts(prev => [alert, ...prev].slice(0, 20))
      loadDashboard()
    })
    const unsubServer = signalRService.onServerStatusChange((_: ServerDto) => loadDashboard())
    return () => { unsubMetric(); unsubAlert(); unsubServer() }
  }, [loadDashboard])

  if (loading) return (
    <div className="flex items-center justify-center h-full">
      <div className="text-slate-400 text-sm">Carregando...</div>
    </div>
  )

  if (!dashboard) return null

  const stats = [
    { label: 'SERVIDORES', value: dashboard.totalServers, icon: Server, color: 'text-blue-500', bg: 'bg-blue-50 dark:bg-blue-900/20' },
    { label: 'ONLINE', value: dashboard.onlineServers, icon: Wifi, color: 'text-green-500', bg: 'bg-green-50 dark:bg-green-900/20' },
    { label: 'OFFLINE', value: dashboard.offlineServers, icon: WifiOff, color: 'text-red-500', bg: 'bg-red-50 dark:bg-red-900/20' },
    { label: 'ALERTAS', value: dashboard.activeAlerts, icon: Bell, color: 'text-yellow-500', bg: 'bg-yellow-50 dark:bg-yellow-900/20' },
  ]

  const avgMetrics = [
    { label: 'AVG CPU', value: dashboard.avgCpuUsage, icon: Cpu, color: '#f59e0b' },
    { label: 'AVG MEM', value: dashboard.avgRamUsage, icon: MemoryStick, color: '#a855f7' },
    { label: 'AVG DISK', value: dashboard.avgDiskUsage, icon: HardDrive, color: '#06b6d4' },
  ]

  return (
    <div className="space-y-4">
      {/* Top bar */}
      <div className="flex items-center justify-between">
        <h1 className="text-lg font-bold text-slate-900 dark:text-white tracking-wide">MONITOR WEB</h1>
        <span className="text-xs text-slate-400 dark:text-slate-600">atualizado em tempo real</span>
      </div>

      {/* Stats + Avg Metrics */}
      <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-7 gap-3">
        {stats.map(s => (
          <div key={s.label} className={`${s.bg} border border-slate-200 dark:border-slate-800 rounded-lg p-3 flex items-center gap-3`}>
            <s.icon className={`w-5 h-5 ${s.color} shrink-0`} />
            <div>
              <p className="text-xs text-slate-500 font-medium">{s.label}</p>
              <p className={`text-2xl font-bold ${s.color}`}>{s.value}</p>
            </div>
          </div>
        ))}
        {avgMetrics.map(a => (
          <div key={a.label} className="bg-slate-50 dark:bg-slate-900/50 border border-slate-200 dark:border-slate-800 rounded-lg p-3">
            <p className="text-xs text-slate-500 font-medium mb-1">{a.label}</p>
            <p className="text-xl font-bold" style={{ color: a.color }}>{a.value.toFixed(1)}%</p>
            <div className="h-1.5 bg-slate-200 dark:bg-slate-800 rounded-full mt-2 overflow-hidden">
              <div
                className="h-full rounded-full transition-all duration-500"
                style={{ width: `${Math.min(a.value, 100)}%`, backgroundColor: a.color }}
              />
            </div>
          </div>
        ))}
      </div>

      {/* Main grid */}
      <div className="grid grid-cols-1 xl:grid-cols-4 gap-4">
        {/* Server grid */}
        <div className="xl:col-span-3">
          <div className="flex items-center justify-between mb-3">
            <span className="text-xs font-semibold text-slate-500 dark:text-slate-400 tracking-widest uppercase">Servidores</span>
            <span className="text-xs text-slate-400 dark:text-slate-700">{dashboard.servers.length} registrados</span>
          </div>
          {dashboard.servers.length === 0 ? (
            <div className="border border-dashed border-slate-300 dark:border-slate-800 rounded-lg text-center py-16 text-slate-400 dark:text-slate-600 text-sm">
              Nenhum servidor registrado. Instale um agente para começar.
            </div>
          ) : (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-3 gap-3">
              {dashboard.servers.map(server => (
                <ServerCard key={server.id} server={server} />
              ))}
            </div>
          )}
        </div>

        {/* Alerts panel */}
        <div>
          <div className="flex items-center justify-between mb-3">
            <span className="text-xs font-semibold text-slate-500 dark:text-slate-400 tracking-widest uppercase">Alertas Recentes</span>
            {dashboard.activeAlerts > 0 && (
              <span className="bg-red-100 dark:bg-red-900/50 text-red-500 dark:text-red-400 text-xs px-2 py-0.5 rounded-full font-bold">
                {dashboard.activeAlerts}
              </span>
            )}
          </div>
          <div className="bg-slate-50 dark:bg-[#0a0f1e] border border-slate-200 dark:border-slate-800 rounded-lg overflow-hidden">
            {recentAlerts.length === 0 ? (
              <div className="text-center py-10 text-slate-400 dark:text-slate-700 text-xs">Sem alertas recentes</div>
            ) : (
              <div className="divide-y divide-slate-200 dark:divide-slate-800/50 max-h-[600px] overflow-y-auto">
                {recentAlerts.map(alert => (
                  <div key={alert.id} className="p-3 hover:bg-slate-100 dark:hover:bg-slate-900/50 transition-colors">
                    <div className="flex items-center justify-between mb-1">
                      <AlertTypeBadge type={alert.type} />
                      <span className="text-xs text-slate-400 dark:text-slate-600">
                        {formatDistanceToNow(new Date(alert.createdAt), { addSuffix: true })}
                      </span>
                    </div>
                    <p className="text-xs text-slate-500 dark:text-slate-400 mt-1 leading-relaxed">{alert.message}</p>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  )
}
