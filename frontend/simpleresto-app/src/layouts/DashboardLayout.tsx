import { Outlet, Link, useLocation } from 'react-router-dom'
import {
  LayoutDashboard,
  Utensils,
  ShoppingBag,
  Receipt,
  LogOut,
  User,
  Store,
  Menu,
  X,
  Settings,
  Users,
  Building2
} from 'lucide-react'
import { useState, useEffect } from 'react'
import { useAuthStore } from '../stores/authStore'
import { ventasService } from '../services/ventasService'
import { canAccessPath } from '../lib/permissions'

export default function DashboardLayout() {
  const location = useLocation()
  const { user, logout } = useAuthStore()
  const roleId = user?.idPerfil
  const [sidebarOpen, setSidebarOpen] = useState(false)
  const [pendientesCobro, setPendientesCobro] = useState(0)

  useEffect(() => {
    const fetchPendientes = async () => {
      try {
        const data = await ventasService.getPendientesPago()
        setPendientesCobro(data.length)
      } catch { /* silently fail */ }
    }
    fetchPendientes()
    const interval = setInterval(fetchPendientes, 30000)
    return () => clearInterval(interval)
  }, [])

  const navigation = [
    { name: 'Dashboard', href: '/', icon: LayoutDashboard, badge: 0 },
    { name: 'Mesas', href: '/mesas', icon: Utensils, badge: 0 },
    { name: 'Por Facturar', href: '/ventas', icon: Receipt, badge: pendientesCobro },
    { name: 'Config. Mesas', href: '/mesas/configuracion', icon: Settings, badge: 0 },
    { name: 'Comandas', href: '/comandas', icon: ShoppingBag, badge: 0 },
    { name: 'Productos', href: '/productos', icon: Store, badge: 0 },
    { name: 'Organizacion', href: '/organizacion', icon: Building2, badge: 0 },
    { name: 'Usuarios', href: '/usuarios', icon: Users, badge: 0, sub: true },
  ].filter((item) => canAccessPath(roleId, item.href))

  const isActive = (href: string) => {
    if (href === '/') return location.pathname === '/'
    return location.pathname.startsWith(href)
  }

  const roleName =
    roleId === 1 ? 'Admin' :
    roleId === 2 ? 'Caja' :
    roleId === 3 ? 'Mozo' :
    roleId === 4 ? 'Cocina' :
    roleId === 5 ? 'Consulta' :
    'Sin rol'

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Top Bar */}
      <header className="bg-white shadow-sm border-b border-gray-200 fixed w-full top-0 z-30">
        <div className="px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center h-16">
            <div className="flex items-center">
              <button
                onClick={() => setSidebarOpen(!sidebarOpen)}
                className="lg:hidden p-2 rounded-md text-gray-600 hover:bg-gray-100"
              >
                {sidebarOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
              </button>
              <div className="flex items-center gap-3 ml-2 lg:ml-0">
                <div className="w-10 h-10 bg-primary-100 rounded-lg flex items-center justify-center">
                  <Store className="w-6 h-6 text-primary-600" />
                </div>
                <div>
                  <h1 className="text-xl font-bold text-gray-900">SimpleResto</h1>
                  <p className="text-xs text-gray-600">
                    {user?.nombreEmpresa} - {user?.nombreSucursal}
                    {user?.cuit ? ` | CUIT: ${user.cuit}` : ''}
                  </p>
                </div>
              </div>
            </div>

            <div className="flex items-center gap-4">
              <div className="hidden sm:flex items-center gap-2 px-3 py-2 bg-gray-100 rounded-lg">
                <User className="w-4 h-4 text-gray-600" />
                <span className="text-sm font-medium text-gray-700">{user?.nombreCompleto}</span>
                <span className="text-xs px-2 py-0.5 rounded-full bg-indigo-100 text-indigo-700 font-semibold">
                  {roleName}
                </span>
              </div>
              <button
                onClick={logout}
                className="p-2 text-gray-600 hover:bg-gray-100 rounded-lg transition-colors"
                title="Cerrar Sesión"
              >
                <LogOut className="w-5 h-5" />
              </button>
            </div>
          </div>
        </div>
      </header>

      {/* Sidebar */}
      <aside
        className={`fixed top-16 left-0 z-20 h-[calc(100vh-4rem)] w-64 bg-white border-r border-gray-200 transition-transform duration-300 ${
          sidebarOpen ? 'translate-x-0' : '-translate-x-full lg:translate-x-0'
        }`}
      >
        <nav className="p-4 space-y-1">
          {navigation.map((item) => {
            const Icon = item.icon
            const active = isActive(item.href)
            return (
              <Link
                key={item.name}
                to={item.href}
                onClick={() => setSidebarOpen(false)}
                className={`flex items-center justify-between rounded-lg transition-colors ${'sub' in item && item.sub ? 'px-4 py-2 ml-4 text-sm' : 'px-4 py-3'} ${
                  active
                    ? 'bg-primary-50 text-primary-700 font-medium'
                    : 'text-gray-700 hover:bg-gray-100'
                }`}
              >
                <div className="flex items-center gap-3">
                  <Icon className={'sub' in item && item.sub ? 'w-4 h-4' : 'w-5 h-5'} />
                  {item.name}
                </div>
                {item.badge > 0 && (
                  <span className="ml-auto min-w-[20px] h-5 px-1.5 bg-amber-500 text-white text-xs font-bold rounded-full flex items-center justify-center">
                    {item.badge > 99 ? '99+' : item.badge}
                  </span>
                )}
              </Link>
            )
          })}
        </nav>
      </aside>

      {/* Overlay for mobile */}
      {sidebarOpen && (
        <div
          className="fixed inset-0 bg-black bg-opacity-50 z-10 lg:hidden top-16"
          onClick={() => setSidebarOpen(false)}
        />
      )}

      {/* Main Content */}
      <main className="lg:pl-64 pt-16">
        <div className="p-4 sm:p-6 lg:p-8">
          <Outlet />
        </div>
      </main>
    </div>
  )
}
