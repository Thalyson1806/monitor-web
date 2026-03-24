import { useState, useEffect, useCallback } from 'react'
import { DashboardDto, MetricDto, AlertDto, ServerDto } from '../types'
import { dashboardApi } from '../services/api'
import { signalRService } from '../services/signalr'
import RadialGauge from '../components/RadialGauge'
import { Wifi, WifiOff, Bell } from 'lucide-react'
import { formatDistanceToNow } from 'date-fns'

export default function WallPage() {
  const [dashboard, setDashboard] = useState<DashboardDto | null>(null)
  const [alerts, setAlerts] = useState<AlertDto[]>([])
  const [now, setNow] = useState(new Date())

  const load = useCallback(async () => {
    try {
      const res = await dashboardApi.get()
      setDashboard(res.data)
    } catch {}
  }, [])

  useEffect(() => {
    load()
    const unsubMetric = signalRService.onMetricUpdate((_: MetricDto) => load())
    const unsubAlert = signalRService.onNewAlert((alert: AlertDto) => {
      setAlerts(prev => [alert, ...prev].slice(0, 5))
      load()
    })
    const unsubServer = signalRService.onServerStatusChange((_: ServerDto) => load())
    const clock = setInterval(() => setNow(new Date()), 1000)
    return () => { unsubMetric(); unsubAlert(); unsubServer(); clearInterval(clock) }
  }, [load])

  if (!dashboard) return (
    <div className="min-h-screen bg-[#060b18] flex items-center justify-center text-slate-600">
      Conectando...
    </div>
  )

  const online = dashboard.servers.filter(s => s.status === 0 || s.status === 'Online' || String(s.status).toLowerCase() === 'online').length
  const offline = dashboard.servers.filter(s => s.status !== 0 && s.status !== 'Online').length

  return (
    <div className="min-h-screen bg-[#060b18] p-4 flex flex-col gap-4">
      {/* Header bar */}
      <div className="flex items-center justify-between border-b border-slate-800 pb-3">
        <div className="flex items-center gap-6">
          <h1 className="text-white font-bold text-lg tracking-widest uppercase">Monitor Web</h1>
          <div className="flex items-center gap-4 text-xs">
            <span className="flex items-center gap-1.5 text-green-400">
              <Wifi className="w-3.5 h-3.5" /> {online} online
            </span>
            {offline > 0 && (
              <span className="flex items-center gap-1.5 text-red-400">
                <WifiOff className="w-3.5 h-3.5" /> {offline} offline
              </span>
            )}
            {dashboard.activeAlerts > 0 && (
              <span className="flex items-center gap-1.5 text-yellow-400">
                <Bell className="w-3.5 h-3.5" /> {dashboard.activeAlerts} alertas
              </span>
            )}
          </div>
        </div>
        <div className="text-slate-400 text-sm font-mono">
          {now.toLocaleTimeString('pt-BR')} — {now.toLocaleDateString('pt-BR')}
        </div>
      </div>

      {/* Server grid — fills the screen */}
      <div className="flex-1 grid gap-3" style={{
        gridTemplateColumns: `repeat(auto-fill, minmax(220px, 1fr))`
      }}>
        {dashboard.servers.map(server => {
          const m = server.lastMetric
          const ramPct = m && m.ramTotal > 0 ? (m.ramUsage / m.ramTotal) * 100 : 0
          const diskPct = m && m.diskTotal > 0 ? (m.diskUsage / m.diskTotal) * 100 : 0
          const online = server.status === 0 || server.status === 'Online' || String(server.status).toLowerCase() === 'online'

          return (
            <div key={server.id} className={`bg-[#0a1020] border rounded-xl p-4 flex flex-col ${online ? 'border-slate-700' : 'border-red-800 shadow-red-900/20 shadow-lg'}`}>
              {/* Server header */}
              <div className="flex items-center justify-between mb-3">
                <div className="min-w-0">
                  <p className="text-white font-semibold text-sm truncate">{server.nickname}</p>
                  <p className="text-slate-600 text-xs truncate">{server.ipAddress}</p>
                </div>
                <span className={`text-xs font-bold px-2 py-0.5 rounded ${online ? 'text-green-400 bg-green-900/30' : 'text-red-400 bg-red-900/30'}`}>
                  {online ? '● ON' : '● OFF'}
                </span>
              </div>

              {/* Gauges */}
              {m ? (
                <>
                  <div className="flex justify-around flex-1">
                    <RadialGauge value={m.cpuUsage} label="CPU" size={90} />
                    <RadialGauge value={ramPct} label="MEM" size={90} />
                    <RadialGauge value={diskPct} label="DISK" size={90} />
                  </div>
                  <div className="mt-2 pt-2 border-t border-slate-800 flex justify-between text-xs text-slate-600">
                    <span>{server.operatingSystem.split(' ')[0]}</span>
                    <span>{formatDistanceToNow(new Date(server.lastSeen), { addSuffix: true })}</span>
                  </div>
                </>
              ) : (
                <div className="flex-1 flex items-center justify-center text-slate-700 text-xs">
                  Aguardando métricas...
                </div>
              )}
            </div>
          )
        })}
      </div>

      {/* Alert ticker */}
      {alerts.length > 0 && (
        <div className="border-t border-red-900/50 pt-2 flex items-center gap-3">
          <span className="text-red-400 text-xs font-bold shrink-0 flex items-center gap-1">
            <Bell className="w-3 h-3" /> ALERTA
          </span>
          <p className="text-red-300 text-xs truncate">{alerts[0].message}</p>
          <span className="text-slate-600 text-xs shrink-0">
            {formatDistanceToNow(new Date(alerts[0].createdAt), { addSuffix: true })}
          </span>
        </div>
      )}
    </div>
  )
}
