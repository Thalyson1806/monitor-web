import * as signalR from '@microsoft/signalr'
import { MetricDto, AlertDto, ServerDto } from '../types'

type MetricCallback = (metric: MetricDto) => void
type AlertCallback = (alert: AlertDto) => void
type ServerStatusCallback = (server: ServerDto) => void

class SignalRService {
  private connection: signalR.HubConnection | null = null
  private metricCallbacks: MetricCallback[] = []
  private alertCallbacks: AlertCallback[] = []
  private serverStatusCallbacks: ServerStatusCallback[] = []

  async connect(token: string) {
    if (this.connection?.state === signalR.HubConnectionState.Connected) return

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/monitor', { accessTokenFactory: () => token })
      .withAutomaticReconnect()
      .build()

    this.connection.on('MetricUpdate', (metric: MetricDto) => {
      this.metricCallbacks.forEach(cb => cb(metric))
    })

    this.connection.on('NewAlert', (alert: AlertDto) => {
      this.alertCallbacks.forEach(cb => cb(alert))
    })

    this.connection.on('ServerStatusChange', (server: ServerDto) => {
      this.serverStatusCallbacks.forEach(cb => cb(server))
    })

    try {
      await this.connection.start()
    } catch (err) {
      console.error('SignalR connection failed:', err)
    }
  }

  async disconnect() {
    await this.connection?.stop()
    this.connection = null
  }

  onMetricUpdate(callback: MetricCallback) {
    this.metricCallbacks.push(callback)
    return () => { this.metricCallbacks = this.metricCallbacks.filter(cb => cb !== callback) }
  }

  onNewAlert(callback: AlertCallback) {
    this.alertCallbacks.push(callback)
    return () => { this.alertCallbacks = this.alertCallbacks.filter(cb => cb !== callback) }
  }

  onServerStatusChange(callback: ServerStatusCallback) {
    this.serverStatusCallbacks.push(callback)
    return () => { this.serverStatusCallbacks = this.serverStatusCallbacks.filter(cb => cb !== callback) }
  }
}

export const signalRService = new SignalRService()
