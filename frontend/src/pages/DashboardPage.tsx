import { useState, useEffect, useCallback } from 'react'
import { DashboardDto, MetricDto, AlertDto, ServerDto } from '../types'
import { dashboardApi } from '../services/api'
import { signalRService } from '../services/signalr'
import StatCard from '../components/StatCard'
import ServerCard from '../components/ServerCard'
import { Server, CheckCircle, XCircle, Cpu, MemoryStick, HardDrive, Bell } from 'lucide-react'
import { AlertTypeBadge, AlertStatusBadge } from '../components/AlertBadge'
import { formatDistanceToNow } from 'date-fns'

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

    const unsubMetric = signalRService.onMetricUpdate((_metric: MetricDto) => {
      loadDashboard()
    })

    const unsubAlert = signalRService.onNewAlert((alert: AlertDto) => {
      setRecentAlerts(prev => [alert, ...prev].slice(0, 10))
      loadDashboard()
    })

    const unsubServer = signalRService.onServerStatusChange((_server: ServerDto) => {
      loadDashboard()
    })

    return () => {
      unsubMetric()
      unsubAlert()
      unsubServer()
    }
  }, [loadDashboard])

  if (loading) {
    return (
      <div className="flex items-center justify-center h-full">
        <div className="text-slate-400">Loading dashboard...</div>
      </div>
    )
  }

  if (!dashboard) return null

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-white">Dashboard</h1>
        <p className="text-slate-400 mt-1">Infrastructure overview</p>
      </div>

      {/* Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <StatCard
          title="Total Servers"
          value={dashboard.totalServers}
          icon={Server}
          iconColor="text-accent-blue"
          subtitle="Registered agents"
        />
        <StatCard
          title="Online"
          value={dashboard.onlineServers}
          icon={CheckCircle}
          iconColor="text-accent-green"
          subtitle={`${dashboard.totalServers > 0 ? ((dashboard.onlineServers / dashboard.totalServers) * 100).toFixed(0) : 0}% uptime`}
        />
        <StatCard
          title="Offline"
          value={dashboard.offlineServers}
          icon={XCircle}
          iconColor="text-red-400"
          subtitle="Require attention"
        />
        <StatCard
          title="Active Alerts"
          value={dashboard.activeAlerts}
          icon={Bell}
          iconColor="text-yellow-400"
          subtitle="Unresolved issues"
        />
      </div>

      {/* Avg Metrics */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        {[
          { label: 'Avg CPU Usage', value: dashboard.avgCpuUsage, icon: Cpu, color: 'text-orange-400' },
          { label: 'Avg RAM Usage', value: dashboard.avgRamUsage, icon: MemoryStick, color: 'text-purple-400' },
          { label: 'Avg Disk Usage', value: dashboard.avgDiskUsage, icon: HardDrive, color: 'text-cyan-400' },
        ].map(({ label, value, icon: Icon, color }) => (
          <div key={label} className="bg-dark-800 border border-dark-600 rounded-xl p-5">
            <div className="flex items-center justify-between mb-3">
              <span className="text-sm text-slate-400">{label}</span>
              <Icon className={`w-4 h-4 ${color}`} />
            </div>
            <div className="text-2xl font-bold text-white mb-2">{value.toFixed(1)}%</div>
            <div className="h-2 bg-dark-600 rounded-full overflow-hidden">
              <div
                className={`h-full rounded-full transition-all duration-500 ${
                  value >= 90 ? 'bg-red-500' : value >= 70 ? 'bg-yellow-500' : 'bg-accent-blue'
                }`}
                style={{ width: `${Math.min(value, 100)}%` }}
              />
            </div>
          </div>
        ))}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Servers */}
        <div className="lg:col-span-2">
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-white">Servers</h2>
            <span className="text-xs text-slate-500">Real-time updates</span>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {dashboard.servers.map(server => (
              <ServerCard key={server.id} server={server} />
            ))}
            {dashboard.servers.length === 0 && (
              <div className="col-span-2 text-center py-12 text-slate-500">
                No servers registered. Install agents to start monitoring.
              </div>
            )}
          </div>
        </div>

        {/* Recent Alerts */}
        <div>
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-white">Recent Alerts</h2>
            <Bell className="w-4 h-4 text-slate-400" />
          </div>
          <div className="bg-dark-800 border border-dark-600 rounded-xl overflow-hidden">
            {recentAlerts.length === 0 ? (
              <div className="text-center py-8 text-slate-500 text-sm">No recent alerts</div>
            ) : (
              <div className="divide-y divide-dark-600">
                {recentAlerts.map(alert => (
                  <div key={alert.id} className="p-4">
                    <div className="flex items-start justify-between gap-2 mb-1">
                      <AlertTypeBadge type={alert.type} />
                      <AlertStatusBadge status={alert.status} />
                    </div>
                    <p className="text-sm text-slate-300 mt-2">{alert.message}</p>
                    <p className="text-xs text-slate-500 mt-1">
                      {formatDistanceToNow(new Date(alert.createdAt), { addSuffix: true })}
                    </p>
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
