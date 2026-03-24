import { AlertType, AlertStatus } from '../types'
import { Cpu, MemoryStick, HardDrive, WifiOff } from 'lucide-react'

const typeConfig: Record<AlertType, { icon: any, label: string, color: string, bg: string }> = {
  CpuHigh: { icon: Cpu, label: 'CPU High', color: 'text-orange-400', bg: 'bg-orange-500/10' },
  RamHigh: { icon: MemoryStick, label: 'RAM High', color: 'text-purple-400', bg: 'bg-purple-500/10' },
  DiskHigh: { icon: HardDrive, label: 'Disk High', color: 'text-yellow-400', bg: 'bg-yellow-500/10' },
  ServerOffline: { icon: WifiOff, label: 'Server Offline', color: 'text-red-400', bg: 'bg-red-500/10' },
}

export function AlertTypeBadge({ type }: { type: AlertType }) {
  const config = typeConfig[type] ?? { icon: WifiOff, label: String(type), color: 'text-slate-400', bg: 'bg-slate-500/10' }
  const { icon: Icon, label, color, bg } = config
  return (
    <span className={`inline-flex items-center gap-1 px-2.5 py-1 rounded-full text-xs font-medium ${bg} ${color}`}>
      <Icon className="w-3 h-3" />
      {label}
    </span>
  )
}

export function AlertStatusBadge({ status }: { status: AlertStatus }) {
  return (
    <span className={`inline-flex items-center gap-1 px-2.5 py-1 rounded-full text-xs font-medium ${
      status === 'Active' ? 'bg-red-500/10 text-red-400' : 'bg-green-500/10 text-green-400'
    }`}>
      <span className={`w-1.5 h-1.5 rounded-full ${status === 'Active' ? 'bg-red-400 animate-pulse' : 'bg-green-400'}`} />
      {status}
    </span>
  )
}
