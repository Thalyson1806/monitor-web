import { useState, useEffect } from 'react'
import { serversApi } from '../services/api'
import { ServerDto } from '../types'
import ServerCard from '../components/ServerCard'
import { Search, Server } from 'lucide-react'
import { signalRService } from '../services/signalr'

export default function ServersPage() {
  const [servers, setServers] = useState<ServerDto[]>([])
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)

  const loadServers = async () => {
    try {
      const res = await serversApi.getAll()
      setServers(res.data)
    } catch (err) {
      console.error(err)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadServers()
    const unsub = signalRService.onServerStatusChange(() => loadServers())
    return unsub
  }, [])

  const filtered = servers.filter(s =>
    s.hostname.toLowerCase().includes(search.toLowerCase()) ||
    s.nickname.toLowerCase().includes(search.toLowerCase()) ||
    s.ipAddress.includes(search)
  )

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">Servers</h1>
          <p className="text-slate-500 dark:text-slate-400 mt-1">{servers.length} registered servers</p>
        </div>
      </div>

      <div className="relative">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
        <input
          type="text"
          placeholder="Search servers by hostname, nickname or IP..."
          value={search}
          onChange={e => setSearch(e.target.value)}
          className="w-full bg-white dark:bg-dark-800 border border-slate-300 dark:border-dark-600 text-slate-900 dark:text-white rounded-xl pl-10 pr-4 py-3 text-sm focus:outline-none focus:border-accent-blue placeholder-slate-400 dark:placeholder-slate-500"
        />
      </div>

      {loading ? (
        <div className="text-slate-500 dark:text-slate-400 text-center py-12">Loading servers...</div>
      ) : filtered.length === 0 ? (
        <div className="text-center py-12">
          <Server className="w-12 h-12 text-slate-300 dark:text-slate-600 mx-auto mb-3" />
          <p className="text-slate-500 dark:text-slate-400">No servers found</p>
          <p className="text-slate-400 dark:text-slate-500 text-sm mt-1">Install the agent on your servers to get started</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-4">
          {filtered.map(server => (
            <ServerCard key={server.id} server={server} />
          ))}
        </div>
      )}
    </div>
  )
}
