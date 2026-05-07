import { useState, useEffect } from 'react'
import { Grid3x3, Map, RefreshCw, AlertCircle } from 'lucide-react'
import { SalonTabs } from '../components/mesas/SalonTabs'
import { MesaCard } from '../components/mesas/MesaCard'
import { MesasPlanoOperacional } from '../components/mesas/MesasPlanoOperacional'
import { AbrirMesaModal } from '../components/mesas/AbrirMesaModal'
import { CambioMesaModal } from '../components/mesas/CambioMesaModal'
import { CerrarMesaModal } from '../components/mesas/CerrarMesaModal'
import { OpcionesMesaModal } from '../components/mesas/OpcionesMesaModal'
import { TomarPedidoModal } from '../components/mesas/TomarPedidoModal'
import SuccessModal from '../components/mesas/SuccessModal'
import { CobranzaModal } from '../components/ventas/CobranzaModal'
import { salonesService } from '../services/salonesService'
import { mesasService } from '../services/mesasService'
import { comandasService } from '../services/comandasService'
import { ventasService } from '../services/ventasService'
import type { Salon, Mesa } from '../types/mesas'
import type { Comanda } from '../services/comandasService'
import { MesaEstado } from '../types/mesas'
import { useAuthStore } from '../stores/authStore'
import { canWritePath } from '../lib/permissions'

type VistaMode = 'grid' | 'plano'
type FiltroEstado = 'todas' | 'libres' | 'ocupadas' | 'por-facturar'

export default function MesasPage() {
  const user = useAuthStore((state) => state.user)
  const puedeOperarMesas = canWritePath(user?.idPerfil, '/mesas')

  const [salones, setSalones] = useState<Salon[]>([])
  const [salonActivo, setSalonActivo] = useState<number>(1)
  const [mesas, setMesas] = useState<Mesa[]>([])
  const [mesasLibres, setMesasLibres] = useState<Mesa[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [vista, setVista] = useState<VistaMode>('plano')
  const [filtroEstado, setFiltroEstado] = useState<FiltroEstado>('todas')

  // Modales
  const [abrirMesaModal, setAbrirMesaModal] = useState<{
    isOpen: boolean
    mesa?: Mesa
  }>({ isOpen: false })

  const [opcionesMesaModal, setOpcionesMesaModal] = useState<{
    isOpen: boolean
    mesa?: Mesa
  }>({ isOpen: false })

  const [cambioMesaModal, setCambioMesaModal] = useState<{
    isOpen: boolean
    mesa?: Mesa
  }>({ isOpen: false })

  const [cerrarMesaModal, setCerrarMesaModal] = useState<{
    isOpen: boolean
    mesa?: Mesa
    comanda?: Comanda
  }>({ isOpen: false })

  const [tomarPedidoModal, setTomarPedidoModal] = useState<{
    isOpen: boolean
    idComanda?: number
    numeroMesa?: number | string
  }>({ isOpen: false })

  const [successModal, setSuccessModal] = useState<{
    isOpen: boolean
    message: string
  }>({ isOpen: false, message: '' })

  const [cobranzaModal, setCobranzaModal] = useState<{
    isOpen: boolean
    idVenta: number | null
  }>({ isOpen: false, idVenta: null })

  // Cargar salones
  const loadSalones = async () => {
    try {
      const data = await salonesService.getAll()
      setSalones(data)
      if (data.length > 0 && !salonActivo) {
        setSalonActivo(data[0].id)
      }
    } catch (err) {
      console.error('Error al cargar salones:', err)
      setError('Error al cargar salones')
    }
  }

  // Cargar mesas del salón activo
  const loadMesas = async () => {
    if (!salonActivo) return

    try {
      setLoading(true)
      let data: Mesa[] = []

      // Si el filtro está en 'por-facturar' usamos el endpoint específico
      // (el backend devuelve todas las mesas en espera de facturación,
      // filtramos por salón en el cliente)
      if (filtroEstado === 'por-facturar') {
        const all = await mesasService.getEsperaFacturacion()
        data = all.filter((m) => m.idSalon === salonActivo)
      } else {
        data = await mesasService.getBySalon(salonActivo)
      }

      setMesas(data)
      setError(null)
    } catch (err) {
      console.error('Error al cargar mesas:', err)
      setError('Error al cargar mesas')
    } finally {
      setLoading(false)
    }
  }

  // Cargar mesas libres para cambio de mesa
  const loadMesasLibres = async () => {
    if (!salonActivo) return

    try {
      const data = await mesasService.getLibres(salonActivo)
      setMesasLibres(data)
    } catch (err) {
      console.error('Error al cargar mesas libres:', err)
    }
  }

  useEffect(() => {
    loadSalones()
  }, [])

  useEffect(() => {
    if (salonActivo) {
      loadMesas()
      loadMesasLibres()
    }
  }, [salonActivo, filtroEstado])

  // Filtrar mesas según el estado seleccionado
  const mesasFiltradas = mesas.filter((mesa) => {
    if (filtroEstado === 'todas') return true
    if (filtroEstado === 'libres') return mesa.idEstado === MesaEstado.Libre
    if (filtroEstado === 'ocupadas') return mesa.idEstado === MesaEstado.Ocupada
    if (filtroEstado === 'por-facturar') return mesa.idEstado === MesaEstado.EsperaFacturacion
    return true
  })

  // Estadísticas
  const stats = {
    total: mesas.length,
    libres: mesas.filter((m) => m.idEstado === MesaEstado.Libre).length,
    ocupadas: mesas.filter((m) => m.idEstado === MesaEstado.Ocupada).length,
    porFacturar: mesas.filter((m) => m.idEstado === MesaEstado.EsperaFacturacion).length,
  }

  // ==================== HANDLERS ====================

  const handleRefresh = () => {
    loadMesas()
    loadMesasLibres()
  }

  const openCerrarMesaModal = async (mesa: Mesa) => {
    if (!mesa.idComanda) {
      setCerrarMesaModal({ isOpen: true, mesa })
      return
    }

    try {
      const comanda = await comandasService.getById(mesa.idComanda)
      setCerrarMesaModal({ isOpen: true, mesa, comanda })
    } catch (err) {
      console.error('Error al cargar comanda al abrir modal CerrarMesa:', err)
      setCerrarMesaModal({ isOpen: true, mesa })
    }
  }

  const handleCobrarMesa = (mesa: Mesa) => {
    if (!mesa.idVenta) {
      alert(`Mesa ${mesa.descripcionMesa || mesa.numeroMesa}: no se encontró la venta asociada`)
      return
    }
    setCobranzaModal({ isOpen: true, idVenta: mesa.idVenta })
  }

  const handleMesaClick = (mesa: Mesa) => {
    if (!puedeOperarMesas) return

    if (mesa.idEstado === MesaEstado.Libre) {
      // Abrir mesa
      setAbrirMesaModal({ isOpen: true, mesa })
    } else if (mesa.idEstado === MesaEstado.Ocupada) {
      // Mostrar opciones: Cerrar, Cambiar o Volver
      setOpcionesMesaModal({ isOpen: true, mesa })
    } else if (mesa.idEstado === MesaEstado.EsperaFacturacion) {
      handleCobrarMesa(mesa)
    }
  }

  const handleAbrirMesa = async (cantidadComensales: number) => {
    if (!abrirMesaModal.mesa) return

    try {
      // Crear comanda y abrir mesa
      const comanda = await comandasService.abrirMesa({
        idMesa: abrirMesaModal.mesa.idMesa,
        cantidadPersonas: cantidadComensales
      })

      await loadMesas()
      setAbrirMesaModal({ isOpen: false })
      
      // Abrir modal de tomar pedido
      setTomarPedidoModal({
        isOpen: true,
        idComanda: comanda.idComanda,
        numeroMesa: abrirMesaModal.mesa.descripcionMesa || abrirMesaModal.mesa.numeroMesa
      })
    } catch (err: any) {
      console.error('Error al abrir mesa:', err)
      alert(err.response?.data?.error || 'Error al abrir mesa')
    }
  }

  const handleCambioMesa = async (idMesaDestino: number) => {
    if (!cambioMesaModal.mesa || !cambioMesaModal.mesa.idComanda) return

    try {
      await mesasService.cambioMesa({
        idComanda: cambioMesaModal.mesa.idComanda,
        idMesaLiberar: cambioMesaModal.mesa.idMesa,
        idMesaOcupar: idMesaDestino
      })
      await loadMesas()
      await loadMesasLibres()
      setCambioMesaModal({ isOpen: false })
      setSuccessModal({
        isOpen: true,
        message: 'Cambio de mesa realizado exitosamente'
      })
    } catch (err: any) {
      console.error('Error al cambiar mesa:', err)
      alert(err.response?.data?.mensaje || 'Error al cambiar mesa')
    }
  }

  const handleCerrarMesa = async (comandaParam: Comanda | null) => {
    const comanda = comandaParam ?? cerrarMesaModal.comanda
    if (!cerrarMesaModal.mesa || !comanda) return;
    try {
      const venta = {
        // Backend aceptará FechaVenta vacío y asignará DateTime.Now si es default
        FechaVenta: new Date().toISOString(),
        IdCamarero: 0,
        IdCliente: 0,
        IdMesa: cerrarMesaModal.mesa.idMesa,
        ImporteTotal: comanda.importeTotal,
        IdComanda: comanda.idComanda,
      }

      const detalles = (comanda.detalles || []).map(d => ({
        IdProducto: d.idProducto,
        Cantidad: d.cantidad,
        Importe: d.importe,
        Observaciones: undefined
      }))

      const result = await ventasService.cerrarMesa({
        idMesa: cerrarMesaModal.mesa.idMesa,
        idComanda: comanda.idComanda,
        venta,
        detalles,
      });
      // Manejar resultado
      setCerrarMesaModal({ isOpen: false });
      setSuccessModal({ isOpen: true, message: `Mesa cerrada. Venta #${result.idVenta}` });
    } catch (err: any) {
      alert(err.response?.data?.error || 'Error al cerrar mesa');
    }
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <div className="bg-white border-b sticky top-0 z-10">
        <div className="container mx-auto px-4 py-4">
          <div className="flex items-center justify-between">
            <div>
              <h1 className="text-2xl font-bold text-gray-900">Gestión de Mesas</h1>
              <p className="text-sm text-gray-500 mt-1">
                {puedeOperarMesas ? 'Vista operacional para mozos y cajeros' : 'Modo solo lectura'}
              </p>
            </div>
            <button
              onClick={handleRefresh}
              className="flex items-center gap-2 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors"
            >
              <RefreshCw size={18} />
              Actualizar
            </button>
          </div>
        </div>
      </div>

      {/* Tabs de Salones */}
      <SalonTabs
        salones={salones}
        salonActivo={salonActivo}
        onSelectSalon={setSalonActivo}
        onEditSalon={() => {}}
        onDeleteSalon={() => {}}
      />

      {/* Controles y Estadísticas */}
      <div className="container mx-auto px-4 py-4">
        {/* Estadísticas */}
        {!puedeOperarMesas && (
          <div className="mb-4 rounded-lg border border-blue-200 bg-blue-50 px-4 py-3 text-sm text-blue-800">
            EstÃ¡s en modo solo lectura. PodÃ©s visualizar mesas y estados, pero no abrir, cerrar, mover ni cobrar.
          </div>
        )}
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
          <div className="bg-white rounded-lg shadow-sm p-4 border-l-4 border-gray-400">
            <p className="text-gray-600 text-sm">Total Mesas</p>
            <p className="text-2xl font-bold text-gray-900">{stats.total}</p>
          </div>
          <div className="bg-white rounded-lg shadow-sm p-4 border-l-4 border-green-500">
            <p className="text-gray-600 text-sm">Libres</p>
            <p className="text-2xl font-bold text-green-600">{stats.libres}</p>
          </div>
          <div className="bg-white rounded-lg shadow-sm p-4 border-l-4 border-red-500">
            <p className="text-gray-600 text-sm">Ocupadas</p>
            <p className="text-2xl font-bold text-red-600">{stats.ocupadas}</p>
          </div>
          <div className="bg-white rounded-lg shadow-sm p-4 border-l-4 border-yellow-500">
            <p className="text-gray-600 text-sm">Por Facturar</p>
            <p className="text-2xl font-bold text-yellow-600">{stats.porFacturar}</p>
          </div>
        </div>

        {/* Filtros y Vistas */}
        <div className="bg-white rounded-lg shadow-sm p-4 mb-6">
          <div className="flex flex-wrap items-center justify-between gap-4">
            <div className="flex gap-2">
              <button
                onClick={() => setFiltroEstado('todas')}
                className={`px-4 py-2 rounded-lg font-medium transition-colors ${
                  filtroEstado === 'todas'
                    ? 'bg-gray-900 text-white'
                    : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
                }`}
              >
                Todas ({stats.total})
              </button>
              <button
                onClick={() => setFiltroEstado('libres')}
                className={`px-4 py-2 rounded-lg font-medium transition-colors ${
                  filtroEstado === 'libres'
                    ? 'bg-green-600 text-white'
                    : 'bg-green-100 text-green-800 hover:bg-green-200'
                }`}
              >
                Libres ({stats.libres})
              </button>
              <button
                onClick={() => setFiltroEstado('ocupadas')}
                className={`px-4 py-2 rounded-lg font-medium transition-colors ${
                  filtroEstado === 'ocupadas'
                    ? 'bg-red-600 text-white'
                    : 'bg-red-100 text-red-800 hover:bg-red-200'
                }`}
              >
                Ocupadas ({stats.ocupadas})
              </button>
              <button
                onClick={() => setFiltroEstado('por-facturar')}
                className={`px-4 py-2 rounded-lg font-medium transition-colors ${
                  filtroEstado === 'por-facturar'
                    ? 'bg-yellow-600 text-white'
                    : 'bg-yellow-100 text-yellow-800 hover:bg-yellow-200'
                }`}
              >
                Por Facturar ({stats.porFacturar})
              </button>
            </div>

            <div className="flex gap-2">
              <button
                onClick={() => setVista('plano')}
                className={`p-2 rounded-lg transition-colors ${
                  vista === 'plano'
                    ? 'bg-blue-600 text-white'
                    : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
                }`}
                title="Vista de plano"
              >
                <Map size={20} />
              </button>
              <button
                onClick={() => setVista('grid')}
                className={`p-2 rounded-lg transition-colors ${
                  vista === 'grid'
                    ? 'bg-blue-600 text-white'
                    : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
                }`}
                title="Vista en tarjetas"
              >
                <Grid3x3 size={20} />
              </button>
            </div>
          </div>
        </div>

        {/* Contenido */}
        {error && mesasFiltradas.length === 0 && (
          <div className="mb-4 bg-red-50 border border-red-200 rounded-lg p-4 flex items-start gap-3">
            <AlertCircle className="text-red-600 flex-shrink-0 mt-0.5" size={20} />
            <div className="flex-1">
              <p className="text-red-800 font-medium">Error</p>
              <p className="text-red-700 text-sm">{error}</p>
            </div>
          </div>
        )}

        {loading ? (
          <div className="flex items-center justify-center py-12">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
          </div>
        ) : mesasFiltradas.length === 0 ? (
          <div className="bg-white rounded-lg shadow-sm p-12 text-center">
            <p className="text-gray-500 text-lg">No hay mesas que coincidan con el filtro</p>
          </div>
        ) : vista === 'plano' ? (
          <MesasPlanoOperacional
            mesas={mesasFiltradas}
            onMesaClick={(mesa) => {
              if (!puedeOperarMesas) return
              handleMesaClick(mesa)
            }}
            onCerrarMesa={(mesa) => {
              if (!puedeOperarMesas) return
              openCerrarMesaModal(mesa)
            }}
            onCobrarMesa={(mesa) => {
              if (!puedeOperarMesas) return
              handleCobrarMesa(mesa)
            }}
          />
        ) : (
          <div className="grid grid-cols-3 md:grid-cols-5 lg:grid-cols-6 xl:grid-cols-8 gap-3">
            {mesasFiltradas.map((mesa) => (
              <MesaCard
                key={mesa.idMesa}
                mesa={mesa}
                onClick={() => {
                  if (!puedeOperarMesas) return
                  handleMesaClick(mesa)
                }}
                onCerrarMesa={(mesa) => {
                  if (!puedeOperarMesas) return
                  openCerrarMesaModal(mesa)
                }}
                onCobrarMesa={(mesa) => {
                  if (!puedeOperarMesas) return
                  handleCobrarMesa(mesa)
                }}
              />
            ))}
          </div>
        )}
      </div>

      {/* Modales */}
      {abrirMesaModal.mesa && (
        <AbrirMesaModal
          isOpen={abrirMesaModal.isOpen}
          onClose={() => setAbrirMesaModal({ isOpen: false })}
          onConfirm={handleAbrirMesa}
          mesa={{
            numeroMesa: abrirMesaModal.mesa.numeroMesa,
            descripcionMesa: abrirMesaModal.mesa.descripcionMesa || '',
            cantSillas: 4, // valor por defecto; ajustar si se dispone de la configuración real
          }}
        />
      )}

      {opcionesMesaModal.mesa && (
        <OpcionesMesaModal
          isOpen={opcionesMesaModal.isOpen}
          onClose={() => setOpcionesMesaModal({ isOpen: false })}
          onCerrarMesa={() => {
            if (opcionesMesaModal.mesa) openCerrarMesaModal(opcionesMesaModal.mesa)
            setOpcionesMesaModal({ isOpen: false })
          }}
          onCambiarMesa={() => {
            setCambioMesaModal({ isOpen: true, mesa: opcionesMesaModal.mesa })
            setOpcionesMesaModal({ isOpen: false })
          }}
          mesa={opcionesMesaModal.mesa}
        />
      )}

      {cambioMesaModal.mesa && (
        <CambioMesaModal
          isOpen={cambioMesaModal.isOpen}
          onClose={() => setCambioMesaModal({ isOpen: false })}
          onConfirm={handleCambioMesa}
          mesaOrigen={cambioMesaModal.mesa}
          mesasLibres={mesasLibres}
        />
      )}

      {cerrarMesaModal.mesa && (
        <CerrarMesaModal
          isOpen={cerrarMesaModal.isOpen}
          onClose={() => setCerrarMesaModal({ isOpen: false })}
          onConfirm={handleCerrarMesa}
          mesa={cerrarMesaModal.mesa}
          onAgregarProductos={() => {
            if (cerrarMesaModal.mesa?.idComanda && cerrarMesaModal.mesa?.numeroMesa) {
              setTomarPedidoModal({
                isOpen: true,
                idComanda: cerrarMesaModal.mesa.idComanda,
                numeroMesa: cerrarMesaModal.mesa.numeroMesa
              });
              setCerrarMesaModal({ isOpen: false });
            }
          }}
        />
      )}

      {tomarPedidoModal.idComanda && (
        <TomarPedidoModal
          isOpen={tomarPedidoModal.isOpen}
          onClose={() => {
            setTomarPedidoModal({ isOpen: false })
            loadMesas()
          }}
          onSuccess={() => {
            setSuccessModal({
              isOpen: true,
              message: 'Pedido registrado exitosamente'
            })
          }}
          idComanda={tomarPedidoModal.idComanda}
          numeroMesa={tomarPedidoModal.numeroMesa || ''}
        />
      )}

      <SuccessModal
        isOpen={successModal.isOpen}
        message={successModal.message}
        onClose={() => setSuccessModal({ isOpen: false, message: '' })}
        autoCloseDelay={2500}
      />

      <CobranzaModal
        isOpen={cobranzaModal.isOpen}
        idVenta={cobranzaModal.idVenta}
        onClose={() => setCobranzaModal({ isOpen: false, idVenta: null })}
        onCobrado={() => {
          setCobranzaModal({ isOpen: false, idVenta: null })
          loadMesas()
          setSuccessModal({ isOpen: true, message: 'Cobro registrado correctamente' })
        }}
      />
    </div>
  )
}

