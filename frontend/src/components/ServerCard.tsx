import { Link } from 'react-router-dom'
import { ServerDto } from '../types'
import ServerStatusBadge from './ServerStatusBadge'
import GaugeBar from './GaugeBar'
import { Server, Clock } from 'lucide-react'
import { formatDistanceToNow } from 'date-fns'

interface ServerCardProps {
  server: ServerDto
}

export default function ServerCard({ server }: ServerCardProps) {
  const m = server.lastMetric
  const ramPct = m && m.ramTotal > 0 ? (m.ramUsage / m.ramTotal) * 100 : 0
  const diskPct = m && m.diskTotal > 0 ? (m.diskUsage / m.diskTotal) * 100 : 0

  return (
    <Link to={`/servers/${server.id}`}>
      <div className="bg-dark-800 border border-dark-600 rounded-xl p-5 hover:border-accent-blue/40 transition-all duration-150 cursor-pointer group">
        <div className="flex items-start justify-between mb-4">
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 rounded-lg bg-dark-600 flex items-center justify-center group-hover:bg-dark-500 transition-colors">
              <Server className="w-5 h-5 text-accent-blue" />
            </div>
            <div>
              <h3 className="font-semibold text-white text-sm">{server.nickname}</h3>
              <p className="text-xs text-slate-500">{server.hostname}</p>
            </div>
          </div>
          <ServerStatusBadge status={server.status} />
        </div>

        <div className="space-y-3">
          {m ? (
            <>
              <GaugeBar label="CPU" value={m.cpuUsage} />
              <GaugeBar label="RAM" value={ramPct} />
              <GaugeBar label="Disk" value={diskPct} />
            </>
          ) : (
            <p className="text-xs text-slate-500 text-center py-2">No metrics available</p>
          )}
        </div>

        <div className="flex items-center gap-2 mt-4 pt-4 border-t border-dark-600">
          <Clock className="w-3 h-3 text-slate-500" />
          <span className="text-xs text-slate-500">
            {formatDistanceToNow(new Date(server.lastSeen), { addSuffix: true })}
          </span>
          <span className="text-xs text-slate-600 ml-auto">{server.ipAddress}</span>
        </div>
      </div>
    </Link>
  )
}
