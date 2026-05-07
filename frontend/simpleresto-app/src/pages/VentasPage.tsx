import { useState, useEffect, useCallback } from 'react'
import { Receipt, RefreshCw, Clock, DollarSign } from 'lucide-react'
import { ventasService } from '../services/ventasService'
import { CobranzaModal } from '../components/ventas/CobranzaModal'
import type { VentaCobranza } from '../types'
import { useAuthStore } from '../stores/authStore'
import { canWritePath } from '../lib/permissions'

function tiempoTranscurrido(fecha: string): string {
  const mins = Math.floor((Date.now() - new Date(fecha).getTime()) / 60000)
  if (mins < 1) return 'ahora'
  if (mins < 60) return `hace ${mins} min`
  const hs = Math.floor(mins / 60)
  return `hace ${hs}h ${mins % 60}m`
}

export default function VentasPage() {
  const user = useAuthStore((s) => s.user)
  const puedeCobrar = canWritePath(user?.idPerfil, '/ventas')
  const [ventasPendientes, setVentasPendientes] = useState<VentaCobranza[]>([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [idVentaCobranza, setIdVentaCobranza] = useState<number | null>(null)

  const cargarPendientes = useCallback(async () => {
    setLoading(true)
    setError('')
    try {
      const data = await ventasService.getPendientesPago()
      data.sort((a, b) => new Date(a.fechaVenta).getTime() - new Date(b.fechaVenta).getTime())
      setVentasPendientes(data)
    } catch {
      setError('Error al cargar las ventas pendientes')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    cargarPendientes()
  }, [cargarPendientes])

  const totalACobrar = ventasPendientes.reduce((s, v) => s + v.importeTotal, 0)
  const ventasPorSalon = ventasPendientes.reduce((acc, v) => {
    const salon = v.nombreSalon?.trim() || 'Sin salon'
    if (!acc[salon]) acc[salon] = []
    acc[salon].push(v)
    return acc
  }, {} as Record<string, VentaCobranza[]>)

  return (
    <div>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-3">
          <div className="w-10 h-10 bg-amber-100 rounded-xl flex items-center justify-center">
            <Receipt className="w-6 h-6 text-amber-600" />
          </div>
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Facturar</h1>
            <p className="text-sm text-gray-500">Mesas pendientes de pago</p>
          </div>
        </div>
        <button
          onClick={cargarPendientes}
          disabled={loading}
          className="flex items-center gap-2 px-4 py-2 bg-white border border-gray-300 rounded-lg text-sm text-gray-700 hover:bg-gray-50 disabled:opacity-50 transition-colors"
        >
          <RefreshCw size={15} className={loading ? 'animate-spin' : ''} />
          Actualizar
        </button>
      </div>

      {error && (
        <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">
          {error}
        </div>
      )}
      {!puedeCobrar && (
        <div className="mb-4 p-3 bg-blue-50 border border-blue-200 rounded-lg text-blue-700 text-sm">
          Modo solo lectura: este perfil no puede facturar.
        </div>
      )}

      {loading ? (
        <div className="flex items-center justify-center py-20">
          <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-amber-500" />
          <span className="ml-3 text-gray-500">Cargando...</span>
        </div>
      ) : ventasPendientes.length === 0 ? (
        <div className="bg-white border border-gray-200 rounded-2xl text-center py-16 text-gray-400">
          <Receipt className="mx-auto mb-3 text-gray-300" size={48} />
          <p className="font-semibold text-gray-500">Sin mesas pendientes de cobro</p>
          <p className="text-sm mt-1">Cerra una mesa para que aparezca aca</p>
        </div>
      ) : (
        <>
          <div className="grid grid-cols-2 gap-3 mb-5">
            <div className="bg-amber-50 border border-amber-200 rounded-xl px-5 py-4">
              <p className="text-xs text-amber-600 font-semibold uppercase tracking-wide mb-1">Mesas pendientes</p>
              <p className="text-4xl font-bold text-amber-700">{ventasPendientes.length}</p>
            </div>
            <div className="bg-green-50 border border-green-200 rounded-xl px-5 py-4 text-right">
              <p className="text-xs text-green-600 font-semibold uppercase tracking-wide mb-1">Total a cobrar</p>
              <p className="text-4xl font-bold text-green-700">${totalACobrar.toFixed(2)}</p>
            </div>
          </div>

          <div className="space-y-5">
            {Object.entries(ventasPorSalon).map(([salon, ventas]) => (
              <div key={salon}>
                <h2 className="text-lg font-bold text-gray-900 mb-2">Salón {salon}</h2>
                <div className="space-y-3">
                  {ventas.map(v => (
                    <div
                      key={v.idVenta}
                      className="bg-white border border-gray-200 rounded-xl hover:border-amber-300 hover:shadow-sm transition-all flex items-center gap-4 p-4"
                    >
                      <div className="w-14 h-14 rounded-xl bg-amber-100 flex flex-col items-center justify-center flex-shrink-0">
                        <span className="text-[10px] text-amber-600 font-semibold uppercase leading-none">Mesa</span>
                        <span className="text-xl font-bold text-amber-800 leading-snug">{v.descripcionMesa}</span>
                      </div>

                      <div className="flex-1 min-w-0">
                        <div className="flex items-center gap-2 flex-wrap">
                          <span className="font-semibold text-gray-900">Mesa {v.descripcionMesa}</span>
                          <span className="text-xs bg-blue-100 text-blue-700 px-2 py-0.5 rounded-full font-medium">
                            {v.nombreSalon || 'Sin salon'}
                          </span>
                          <span className="text-xs bg-amber-100 text-amber-700 px-2 py-0.5 rounded-full font-medium">
                            Pendiente de cobro
                          </span>
                        </div>
                        <div className="flex items-center gap-3 text-sm text-gray-500 mt-1">
                          <span className="flex items-center gap-1">
                            <Clock size={12} />
                            {tiempoTranscurrido(v.fechaVenta)}
                          </span>
                          <span className="text-gray-300">-</span>
                          <span>Camarero: {v.nombreUsuario || 'Sin asignar'}</span>
                        </div>
                      </div>

                      <div className="flex items-center gap-4 flex-shrink-0">
                        <div className="text-right">
                          <p className="text-2xl font-bold text-gray-900">${v.importeTotal.toFixed(2)}</p>
                        </div>
                        <button
                          onClick={() => puedeCobrar && setIdVentaCobranza(v.idVenta)}
                          disabled={!puedeCobrar}
                          className="flex items-center gap-2 px-5 py-2.5 bg-green-600 text-white rounded-xl text-sm font-semibold hover:bg-green-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
                        >
                          <DollarSign size={15} />
                          {puedeCobrar ? 'Facturar' : 'Solo lectura'}
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            ))}
          </div>
        </>
      )}

      <CobranzaModal
        isOpen={puedeCobrar && idVentaCobranza !== null}
        idVenta={idVentaCobranza}
        onClose={() => setIdVentaCobranza(null)}
        onCobrado={cargarPendientes}
      />
    </div>
  )
}
