import { Link } from 'react-router-dom'
import { ServerDto } from '../types'
import RadialGauge from './RadialGauge'
import { AreaChart, Area, ResponsiveContainer } from 'recharts'
import { formatDistanceToNow } from 'date-fns'
import { Wifi, WifiOff, MonitorSmartphone } from 'lucide-react'
import { NETDESK_URL } from '../config'

interface ServerCardProps {
  server: ServerDto
}

export default function ServerCard({ server }: ServerCardProps) {
  const m = server.lastMetric
  const ramPct = m && m.ramTotal > 0 ? (m.ramUsage / m.ramTotal) * 100 : 0
  const diskPct = m && m.diskTotal > 0 ? (m.diskUsage / m.diskTotal) * 100 : 0
  const online = server.status === 0 || server.status === 'Online' || String(server.status).toLowerCase() === 'online'

  return (
    <Link to={`/servers/${server.id}`}>
      <div className={`bg-white dark:bg-[#0f172a] border rounded-lg p-4 hover:border-slate-400 dark:hover:border-slate-500 transition-all cursor-pointer ${online ? 'border-slate-200 dark:border-slate-700' : 'border-red-300 dark:border-red-900/50'}`}>
        <div className="flex items-center justify-between mb-3">
          <div className="min-w-0">
            <h3 className="font-semibold text-slate-900 dark:text-white text-sm truncate">{server.nickname}</h3>
            <p className="text-xs text-slate-500 truncate">{server.hostname} · {server.ipAddress}</p>
          </div>
          <div className={`flex items-center gap-1.5 px-2 py-0.5 rounded text-xs font-medium shrink-0 ml-2 ${online ? 'bg-green-100 dark:bg-green-900/40 text-green-600 dark:text-green-400' : 'bg-red-100 dark:bg-red-900/40 text-red-600 dark:text-red-400'}`}>
            {online ? <Wifi className="w-3 h-3" /> : <WifiOff className="w-3 h-3" />}
            {online ? 'ONLINE' : 'OFFLINE'}
          </div>
        </div>

        {m ? (
          <>
            <div className="flex justify-around mb-2">
              <RadialGauge value={m.cpuUsage} label="CPU" size={86} />
              <RadialGauge value={ramPct} label="MEM" size={86} />
              <RadialGauge value={diskPct} label="DISK" size={86} />
            </div>
            <div className="h-10 mt-1">
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart data={[{ v: m.cpuUsage }]}>
                  <defs>
                    <linearGradient id={`sg-${server.id}`} x1="0" y1="0" x2="0" y2="1">
                      <stop offset="5%" stopColor="#3b82f6" stopOpacity={0.3} />
                      <stop offset="95%" stopColor="#3b82f6" stopOpacity={0} />
                    </linearGradient>
                  </defs>
                  <Area type="monotone" dataKey="v" stroke="#3b82f6" strokeWidth={1.5} fill={`url(#sg-${server.id})`} dot={false} />
                </AreaChart>
              </ResponsiveContainer>
            </div>
          </>
        ) : (
          <div className="text-xs text-slate-400 dark:text-slate-600 text-center py-6">Aguardando métricas...</div>
        )}

        <div className="flex items-center justify-between mt-2 pt-2 border-t border-slate-200 dark:border-slate-800">
          <span className="text-xs text-slate-400 dark:text-slate-600">{server.operatingSystem.split(' ')[0]}</span>
          <span className="text-xs text-slate-400 dark:text-slate-600">
            {formatDistanceToNow(new Date(server.lastSeen), { addSuffix: true })}
          </span>
        </div>

        {NETDESK_URL && (
          <a
            href={`${NETDESK_URL}`}
            target="_blank"
            rel="noopener noreferrer"
            onClick={e => e.stopPropagation()}
            className="mt-2 flex items-center justify-center gap-1.5 w-full py-1.5 rounded text-xs font-medium bg-blue-50 dark:bg-blue-900/20 text-blue-600 dark:text-blue-400 hover:bg-blue-100 dark:hover:bg-blue-900/40 transition-colors"
          >
            <MonitorSmartphone className="w-3.5 h-3.5" />
            NetDesk
          </a>
        )}
      </div>
    </Link>
  )
}
