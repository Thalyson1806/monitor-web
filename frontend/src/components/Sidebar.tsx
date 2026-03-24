import { NavLink } from 'react-router-dom'
import { LayoutDashboard, Server, Bell, Activity } from 'lucide-react'

const navItems = [
  { to: '/dashboard', icon: LayoutDashboard, label: 'Dashboard' },
  { to: '/servers', icon: Server, label: 'Servers' },
  { to: '/alerts', icon: Bell, label: 'Alerts' },
]

export default function Sidebar() {
  return (
    <aside className="w-64 bg-white dark:bg-dark-800 border-r border-slate-200 dark:border-dark-600 flex flex-col">
      <div className="p-6 border-b border-slate-200 dark:border-dark-600">
        <div className="flex items-center gap-3">
          <div className="w-8 h-8 rounded-lg bg-accent-blue flex items-center justify-center">
            <Activity className="w-5 h-5 text-white" />
          </div>
          <div>
            <h1 className="text-slate-900 dark:text-white font-bold text-lg leading-none">MonitorWeb</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400 mt-1">Infrastructure Monitoring</p>
          </div>
        </div>
      </div>
      <nav className="flex-1 p-4 space-y-1">
        {navItems.map(({ to, icon: Icon, label }) => (
          <NavLink
            key={to}
            to={to}
            className={({ isActive }) =>
              `flex items-center gap-3 px-4 py-3 rounded-lg transition-all duration-150 text-sm font-medium ${
                isActive
                  ? 'bg-accent-blue/20 text-accent-blue border border-accent-blue/30'
                  : 'text-slate-500 dark:text-slate-400 hover:bg-slate-100 dark:hover:bg-dark-600 hover:text-slate-900 dark:hover:text-white'
              }`
            }
          >
            <Icon className="w-4 h-4" />
            {label}
          </NavLink>
        ))}
      </nav>
      <div className="p-4 border-t border-slate-200 dark:border-dark-600">
        <p className="text-xs text-slate-400 dark:text-slate-500 text-center">v1.0.0</p>
      </div>
    </aside>
  )
}
