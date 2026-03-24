import { useState, useEffect } from 'react'
import { AlertDto } from '../types'
import { alertsApi } from '../services/api'
import { signalRService } from '../services/signalr'
import { AlertTypeBadge, AlertStatusBadge } from '../components/AlertBadge'
import { Bell, Filter } from 'lucide-react'
import { formatDistanceToNow } from 'date-fns'

export default function AlertsPage() {
  const [alerts, setAlerts] = useState<AlertDto[]>([])
  const [activeOnly, setActiveOnly] = useState(false)
  const [loading, setLoading] = useState(true)

  const load = async () => {
    try {
      const res = await alertsApi.getAll(activeOnly)
      setAlerts(res.data)
    } catch (err) {
      console.error(err)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    load()
    const unsub = signalRService.onNewAlert(() => load())
    return unsub
  }, [activeOnly])

  const activeCount = alerts.filter(a => a.status === 'Active').length

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">Alerts</h1>
          <p className="text-slate-500 dark:text-slate-400 mt-1">
            {activeCount > 0 ? (
              <span className="text-red-500 dark:text-red-400">{activeCount} active alert{activeCount !== 1 ? 's' : ''}</span>
            ) : (
              <span className="text-accent-green">All clear — no active alerts</span>
            )}
          </p>
        </div>
        <button
          onClick={() => setActiveOnly(!activeOnly)}
          className={`flex items-center gap-2 px-4 py-2 rounded-lg border text-sm font-medium transition-colors ${
            activeOnly
              ? 'bg-accent-blue/20 border-accent-blue/50 text-accent-blue'
              : 'bg-white dark:bg-dark-800 border-slate-300 dark:border-dark-600 text-slate-500 dark:text-slate-400 hover:text-slate-900 dark:hover:text-white'
          }`}
        >
          <Filter className="w-4 h-4" />
          {activeOnly ? 'Showing Active' : 'Show Active Only'}
        </button>
      </div>

      <div className="bg-white dark:bg-dark-800 border border-slate-200 dark:border-dark-600 rounded-xl overflow-hidden">
        {loading ? (
          <div className="text-slate-500 dark:text-slate-400 text-center py-12">Loading alerts...</div>
        ) : alerts.length === 0 ? (
          <div className="text-center py-12">
            <Bell className="w-12 h-12 text-slate-300 dark:text-slate-600 mx-auto mb-3" />
            <p className="text-slate-500 dark:text-slate-400">No alerts found</p>
          </div>
        ) : (
          <table className="w-full">
            <thead>
              <tr className="border-b border-slate-200 dark:border-dark-600">
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Server</th>
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Type</th>
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Message</th>
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Value</th>
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Status</th>
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Created</th>
                <th className="text-left text-xs font-medium text-slate-500 dark:text-slate-400 px-4 py-3">Resolved</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 dark:divide-dark-600">
              {alerts.map(alert => (
                <tr key={alert.id} className="hover:bg-slate-50 dark:hover:bg-dark-700 transition-colors">
                  <td className="px-4 py-3 text-sm font-medium text-slate-900 dark:text-white">{alert.serverName}</td>
                  <td className="px-4 py-3"><AlertTypeBadge type={alert.type} /></td>
                  <td className="px-4 py-3 text-sm text-slate-600 dark:text-slate-300 max-w-xs truncate">{alert.message}</td>
                  <td className="px-4 py-3 text-sm text-slate-500 dark:text-slate-400">{alert.value.toFixed(1)}%</td>
                  <td className="px-4 py-3"><AlertStatusBadge status={alert.status} /></td>
                  <td className="px-4 py-3 text-xs text-slate-400 dark:text-slate-500">
                    {formatDistanceToNow(new Date(alert.createdAt), { addSuffix: true })}
                  </td>
                  <td className="px-4 py-3 text-xs text-slate-400 dark:text-slate-500">
                    {alert.resolvedAt
                      ? formatDistanceToNow(new Date(alert.resolvedAt), { addSuffix: true })
                      : '—'}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  )
}
