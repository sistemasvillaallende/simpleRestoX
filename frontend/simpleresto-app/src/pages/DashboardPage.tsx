import { useEffect, useState } from 'react'
import { LayoutDashboard, UtensilsCrossed, Receipt, Package, RefreshCw, AlertCircle } from 'lucide-react'
import { mesasService } from '../services/mesasService'
import { ventasService } from '../services/ventasService'
import { productosService } from '../services/productosService'
import type { VentaCobranza } from '../types'

interface DashboardStats {
  mesasOcupadas: number
  mesasPorFacturar: number
  totalPendienteCobro: number
  productosActivos: number
}

export default function DashboardPage() {
  const [stats, setStats] = useState<DashboardStats | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const cargar = async () => {
    setLoading(true)
    setError('')
    try {
      const [ocupadas, pendientes, productos] = await Promise.allSettled([
        mesasService.getOcupadas(),
        ventasService.getPendientesPago(),
        productosService.getAll(),
      ])

      const errores: string[] = []
      if (ocupadas.status === 'rejected') errores.push('mesas ocupadas')
      if (pendientes.status === 'rejected') errores.push('ventas pendientes')
      if (productos.status === 'rejected') errores.push('productos')

      if (errores.length) setError(`Error al cargar: ${errores.join(', ')}`)

      const ventasPendientes: VentaCobranza[] = pendientes.status === 'fulfilled' ? pendientes.value : []

      setStats({
        mesasOcupadas: ocupadas.status === 'fulfilled' ? ocupadas.value.length : 0,
        // getPendientesPago devuelve exactamente las mesas en espera de facturación
        mesasPorFacturar: ventasPendientes.length,
        totalPendienteCobro: ventasPendientes.reduce((s, v) => s + v.importeTotal, 0),
        productosActivos: productos.status === 'fulfilled' ? productos.value.length : 0,
      })
    } catch {
      setError('Error inesperado al cargar el dashboard')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    cargar()
  }, [])

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-3">
          <LayoutDashboard className="w-8 h-8 text-primary-600" />
          <h1 className="text-3xl font-bold text-gray-900">Dashboard</h1>
        </div>
        <button
          onClick={cargar}
          disabled={loading}
          className="flex items-center gap-2 px-4 py-2 bg-white border border-gray-300 rounded-lg text-sm text-gray-700 hover:bg-gray-50 disabled:opacity-50 transition-colors"
        >
          <RefreshCw size={15} className={loading ? 'animate-spin' : ''} />
          Actualizar
        </button>
      </div>

      {error && (
        <div className="mb-6 flex items-center gap-3 p-4 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">
          <AlertCircle size={18} className="flex-shrink-0" />
          {error}
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
        <div className="card">
          <div className="flex items-center gap-3 mb-3">
            <div className="w-9 h-9 bg-red-100 rounded-lg flex items-center justify-center">
              <UtensilsCrossed className="w-5 h-5 text-red-600" />
            </div>
            <p className="text-sm text-gray-600">Mesas Ocupadas</p>
          </div>
          {loading ? (
            <div className="h-9 bg-gray-100 animate-pulse rounded w-16" />
          ) : (
            <p className="text-3xl font-bold text-red-600">{stats?.mesasOcupadas ?? '—'}</p>
          )}
        </div>

        <div className="card">
          <div className="flex items-center gap-3 mb-3">
            <div className="w-9 h-9 bg-yellow-100 rounded-lg flex items-center justify-center">
              <UtensilsCrossed className="w-5 h-5 text-yellow-600" />
            </div>
            <p className="text-sm text-gray-600">Por Facturar</p>
          </div>
          {loading ? (
            <div className="h-9 bg-gray-100 animate-pulse rounded w-16" />
          ) : (
            <p className="text-3xl font-bold text-yellow-600">{stats?.mesasPorFacturar ?? '—'}</p>
          )}
        </div>

        <div className="card">
          <div className="flex items-center gap-3 mb-3">
            <div className="w-9 h-9 bg-green-100 rounded-lg flex items-center justify-center">
              <Receipt className="w-5 h-5 text-green-600" />
            </div>
            <p className="text-sm text-gray-600">Pendiente de Cobro</p>
          </div>
          {loading ? (
            <div className="h-9 bg-gray-100 animate-pulse rounded w-24" />
          ) : (
            <p className="text-3xl font-bold text-green-600">
              ${stats?.totalPendienteCobro.toLocaleString('es-AR', { minimumFractionDigits: 2 }) ?? '—'}
            </p>
          )}
        </div>

        <div className="card">
          <div className="flex items-center gap-3 mb-3">
            <div className="w-9 h-9 bg-purple-100 rounded-lg flex items-center justify-center">
              <Package className="w-5 h-5 text-purple-600" />
            </div>
            <p className="text-sm text-gray-600">Productos Activos</p>
          </div>
          {loading ? (
            <div className="h-9 bg-gray-100 animate-pulse rounded w-16" />
          ) : (
            <p className="text-3xl font-bold text-purple-600">{stats?.productosActivos ?? '—'}</p>
          )}
        </div>
      </div>

      <div className="card">
        <h2 className="text-xl font-semibold mb-2">Bienvenido a SimpleResto</h2>
        <p className="text-gray-600">
          Sistema de gestión gastronómica multi-tenant con arquitectura moderna.
        </p>
      </div>
    </div>
  )
}
