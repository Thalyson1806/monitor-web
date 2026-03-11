import axios from 'axios'

const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' }
})

api.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(
  res => res,
  err => {
    if (err.response?.status === 401) {
      localStorage.removeItem('token')
      localStorage.removeItem('user')
      window.location.href = '/login'
    }
    return Promise.reject(err)
  }
)

export default api

export const authApi = {
  login: (username: string, password: string) =>
    api.post('/auth/login', { username, password }),
  register: (username: string, email: string, password: string) =>
    api.post('/auth/register', { username, email, password }),
  initAdmin: (username: string, password: string) =>
    api.post('/auth/init-admin', { username, password }),
}

export const dashboardApi = {
  get: () => api.get('/dashboard'),
}

export const serversApi = {
  getAll: () => api.get('/servers'),
  getById: (id: string) => api.get(`/servers/${id}`),
  updateNickname: (id: string, nickname: string) =>
    api.put(`/servers/${id}/nickname`, { nickname }),
}

export const metricsApi = {
  getByServer: (serverId: string, limit = 60) =>
    api.get(`/metrics/${serverId}?limit=${limit}`),
}

export const alertsApi = {
  getAll: (activeOnly = false) =>
    api.get(`/alerts?activeOnly=${activeOnly}`),
  getByServer: (serverId: string) =>
    api.get(`/alerts/server/${serverId}`),
}
