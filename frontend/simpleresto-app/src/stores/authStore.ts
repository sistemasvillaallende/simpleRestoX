import { create } from 'zustand'

interface User {
  idUsuario: number
  nombreUsuario: string
  nombreCompleto: string
  cuit?: string
  idEmpresa: number
  nombreEmpresa: string
  idSucursal: number
  nombreSucursal: string
  idPerfil: number
  activo: boolean
}

interface AuthState {
  user: User | null
  token: string | null
  isAuthenticated: boolean
  login: (user: User, token: string) => void
  logout: () => void
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  token: null,
  isAuthenticated: false,
  login: (user, token) => {
    set({ user, token, isAuthenticated: true })
    localStorage.setItem('auth-storage', JSON.stringify({ user, token, isAuthenticated: true }))
  },
  logout: () => {
    set({ user: null, token: null, isAuthenticated: false })
    localStorage.removeItem('auth-storage')
  },
}))

// Load persisted state on initialization
const stored = localStorage.getItem('auth-storage')
if (stored) {
  try {
    const { user, token, isAuthenticated } = JSON.parse(stored)
    useAuthStore.setState({ user, token, isAuthenticated })
  } catch (e) {
    localStorage.removeItem('auth-storage')
  }
}
