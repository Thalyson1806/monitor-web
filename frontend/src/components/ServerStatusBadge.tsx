import { ServerStatus } from '../types'

export default function ServerStatusBadge({ status }: { status: ServerStatus | number }) {
  const map: Record<string | number, { dot: string; text: string; label: string; bg: string }> = {
    0: { dot: 'bg-accent-green', text: 'text-accent-green', label: 'Online', bg: 'bg-green-500/10' },
    1: { dot: 'bg-red-500', text: 'text-red-400', label: 'Offline', bg: 'bg-red-500/10' },
    2: { dot: 'bg-yellow-500', text: 'text-yellow-400', label: 'Unknown', bg: 'bg-yellow-500/10' },
    Online: { dot: 'bg-accent-green', text: 'text-accent-green', label: 'Online', bg: 'bg-green-500/10' },
    Offline: { dot: 'bg-red-500', text: 'text-red-400', label: 'Offline', bg: 'bg-red-500/10' },
    Unknown: { dot: 'bg-yellow-500', text: 'text-yellow-400', label: 'Unknown', bg: 'bg-yellow-500/10' },
  }
  const config = map[status] ?? map[2]

  return (
    <span className={`inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium ${config.bg} ${config.text}`}>
      <span className={`w-1.5 h-1.5 rounded-full ${config.dot} ${status === 'Online' ? 'animate-pulse' : ''}`} />
      {config.label}
    </span>
  )
}
