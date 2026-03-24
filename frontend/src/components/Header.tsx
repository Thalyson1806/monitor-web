import { useAuth } from '../contexts/AuthContext'
import { useTheme } from '../contexts/ThemeContext'
import { LogOut, User, Sun, Moon } from 'lucide-react'

export default function Header() {
  const { user, logout } = useAuth()
  const { theme, toggle } = useTheme()
  return (
    <header className="h-16 bg-white dark:bg-dark-800 border-b border-slate-200 dark:border-dark-600 flex items-center justify-between px-6">
      <div className="flex items-center gap-2">
        <div className="w-2 h-2 rounded-full bg-accent-green animate-pulse" />
        <span className="text-sm text-slate-500 dark:text-slate-400">Live Monitoring Active</span>
      </div>
      <div className="flex items-center gap-4">
        <div className="flex items-center gap-2 text-sm text-slate-600 dark:text-slate-300">
          <User className="w-4 h-4 text-slate-500 dark:text-slate-400" />
          <span>{user?.username}</span>
          <span className="text-xs bg-slate-100 dark:bg-dark-600 text-slate-500 dark:text-slate-400 px-2 py-0.5 rounded-full">{user?.role}</span>
        </div>
        <button
          onClick={toggle}
          className="p-2 rounded-lg text-slate-500 dark:text-slate-400 hover:text-slate-900 dark:hover:text-white hover:bg-slate-100 dark:hover:bg-dark-600 transition-colors"
          title={theme === 'dark' ? 'Switch to light mode' : 'Switch to dark mode'}
        >
          {theme === 'dark' ? <Sun className="w-4 h-4" /> : <Moon className="w-4 h-4" />}
        </button>
        <button
          onClick={logout}
          className="flex items-center gap-2 text-sm text-slate-500 dark:text-slate-400 hover:text-slate-900 dark:hover:text-white transition-colors px-3 py-1.5 rounded-lg hover:bg-slate-100 dark:hover:bg-dark-600"
        >
          <LogOut className="w-4 h-4" />
          Logout
        </button>
      </div>
    </header>
  )
}
