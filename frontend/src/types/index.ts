export type ServerStatus = 'Unknown' | 'Online' | 'Offline' | 0 | 1 | 2
export type AlertType = 'CpuHigh' | 'RamHigh' | 'DiskHigh' | 'ServerOffline'
export type AlertStatus = 'Active' | 'Resolved'

export interface MetricDto {
  id: string
  serverId: string
  cpuUsage: number
  ramUsage: number
  ramTotal: number
  diskUsage: number
  diskTotal: number
  networkIn: number
  networkOut: number
  uptime: number
  collectedAt: string
}

export interface ServerDto {
  id: string
  hostname: string
  nickname: string
  ipAddress: string
  operatingSystem: string
  status: ServerStatus
  lastSeen: string
  createdAt: string
  lastMetric: MetricDto | null
}

export interface AlertDto {
  id: string
  serverId: string
  serverName: string
  type: AlertType
  status: AlertStatus
  message: string
  value: number
  createdAt: string
  resolvedAt: string | null
}

export interface DashboardDto {
  totalServers: number
  onlineServers: number
  offlineServers: number
  avgCpuUsage: number
  avgRamUsage: number
  avgDiskUsage: number
  activeAlerts: number
  servers: ServerDto[]
}

export interface AuthResponse {
  token: string
  username: string
  role: string
}
