import { useState, useEffect } from 'react'
import { AlertCircle, Plus } from 'lucide-react'
import { SalonTabs } from '../components/mesas/SalonTabs'
import { MesasPlano } from '../components/mesas/MesasPlano'
import { MesaModal, type MesaModalData } from '../components/mesas/MesaModal'
import { SalonModal } from '../components/mesas/SalonModal'
import { ConfirmModal } from '../components/common/ConfirmModal'
import { salonesService } from '../services/salonesService'
import { mesasConfigService } from '../services/mesasConfigService'
import type { Salon, MesaConfig } from '../types/mesas'

const MesasConfigPage = () => {
  const [salones, setSalones] = useState<Salon[]>([])
  const [salonActivo, setSalonActivo] = useState<number | null>(null)
  const [mesas, setMesas] = useState<MesaConfig[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  // Modales
  const [mesaModal, setMesaModal] = useState<{
    isOpen: boolean
    mesa?: MesaConfig
    posicion?: number
  }>({ isOpen: false })

  const [salonModal, setSalonModal] = useState<{
    isOpen: boolean
    salon?: { id: number; nombre: string }
  }>({ isOpen: false })

  // Modales de confirmación
  const [confirmModal, setConfirmModal] = useState<{
    isOpen: boolean
    title: string
    message: string
    type: 'danger' | 'warning' | 'info'
    onConfirm: () => void
  }>({
    isOpen: false,
    title: '',
    message: '',
    type: 'warning',
    onConfirm: () => {}
  })

  // Cargar salones
  const loadSalones = async () => {
    try {
      const data = await salonesService.getAll()
      console.log('🔍 Salones cargados:', data)
      setSalones(data)
      // Seleccionar automáticamente el primer salón SOLO si no hay ninguno activo
      if (data.length > 0 && !salonActivo) {
        setSalonActivo(data[0].id)
      }
    } catch (err) {
      console.error('❌ Error al cargar salones:', err)
      setError('Error al cargar salones')
    }
  }

  // Cargar mesas del salón activo
  const loadMesas = async () => {
    if (!salonActivo) {
      console.log('⚠️ No hay salón activo, no se cargarán mesas')
      return
    }

    try {
      console.log(`📥 Cargando mesas del salón ${salonActivo}...`)
      setLoading(true)
      setError(null) // Limpiar error anterior
      const data = await mesasConfigService.getBySalon(salonActivo)
      console.log(`✅ Mesas del salón ${salonActivo} cargadas:`, data)
      console.log(`📊 Cantidad de mesas: ${data.length}`)
      setMesas(data)
    } catch (err: any) {
      console.error('❌ Error al cargar mesas:', err)
      const errorMsg = err.response?.data?.mensaje || err.message || 'Error al cargar mesas'
      console.error('Detalle del error:', {
        status: err.response?.status,
        statusText: err.response?.statusText,
        data: err.response?.data,
        message: err.message
      })
      setError(errorMsg)
      setMesas([]) // Limpiar mesas en caso de error
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadSalones()
  }, [])

  useEffect(() => {
    if (salonActivo) {
      loadMesas()
    }
  }, [salonActivo])

  // ==================== SALONES ====================

  const handleAddSalon = () => {
    setSalonModal({ isOpen: true })
  }

  const handleEditSalon = (salon: Salon) => {
    setSalonModal({ isOpen: true, salon: { id: salon.id, nombre: salon.nombre } })
  }

  const handleSaveSalon = async (nombre: string) => {
    try {
      if (salonModal.salon) {
        // Editar
        await salonesService.update(salonModal.salon.id, { nombre })
      } else {
        // Crear
        const result = await salonesService.create({ nombre })
        setSalonActivo(result.idSalon)
      }
      await loadSalones()
      setSalonModal({ isOpen: false })
    } catch (err) {
      console.error('Error al guardar salón:', err)
      alert('Error al guardar salón')
    }
  }

  const handleDeleteSalon = async (idSalon: number) => {
    try {
      await salonesService.delete(idSalon)
      await loadSalones()
      // Cambiar al primer salón disponible
      if (salonActivo === idSalon && salones.length > 0) {
        setSalonActivo(salones[0].id)
      }
    } catch (err) {
      console.error('Error al eliminar salón:', err)
      alert('Error al eliminar salón')
    }
  }

  // ==================== MESAS ====================

  const handleAddMesa = (posicion: number) => {
    setMesaModal({ isOpen: true, posicion })
  }

  const handleEditMesa = (mesa: MesaConfig) => {
    setMesaModal({ isOpen: true, mesa })
  }

  const handleSaveMesa = async (data: MesaModalData) => {
    try {
      if (mesaModal.mesa) {
        // Editar
        await mesasConfigService.update(mesaModal.mesa.idMesa, data)
      } else if (mesaModal.posicion !== undefined) {
        // Crear
        await mesasConfigService.create({
          ...data,
          idSalon: salonActivo!,
          posicion: mesaModal.posicion,
        })
      }
      await loadMesas()
      await loadSalones() // Actualizar contador de mesas
      setMesaModal({ isOpen: false })
    } catch (err: any) {
      console.error('Error al guardar mesa:', err)
      alert(err.response?.data?.mensaje || 'Error al guardar mesa')
    }
  }

  const handleDeleteMesa = async (idMesa: number) => {
    setConfirmModal({
      isOpen: true,
      title: 'Eliminar Mesa',
      message: '¿Está seguro de eliminar esta mesa?',
      type: 'danger',
      onConfirm: async () => {
        try {
          await mesasConfigService.delete(idMesa)
          await loadMesas()
          await loadSalones() // Actualizar contador
          setConfirmModal({ ...confirmModal, isOpen: false })
        } catch (err) {
          console.error('Error al eliminar mesa:', err)
          alert('Error al eliminar mesa')
          setConfirmModal({ ...confirmModal, isOpen: false })
        }
      }
    })
  }

  const handleOcultarMesa = async (idMesa: number) => {
    const mesa = mesas.find(m => m.idMesa === idMesa)
    const estaDeshabilitada = mesa?.estado === -1
    
    setConfirmModal({
      isOpen: true,
      title: estaDeshabilitada ? 'Habilitar Mesa' : 'Deshabilitar Mesa',
      message: estaDeshabilitada 
        ? '¿Está seguro de habilitar esta mesa?'
        : '¿Está seguro de deshabilitar esta mesa?',
      type: 'warning',
      onConfirm: async () => {
        try {
          await mesasConfigService.ocultar(idMesa)
          await loadMesas()
          setConfirmModal({ ...confirmModal, isOpen: false })
        } catch (err) {
          console.error('Error al cambiar estado de mesa:', err)
          alert('Error al cambiar estado de la mesa')
          setConfirmModal({ ...confirmModal, isOpen: false })
        }
      }
    })
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <div className="bg-white border-b sticky top-0 z-10">
        <div className="container mx-auto px-4 py-4">
          <div className="flex items-center justify-between">
            <div>
              <h1 className="text-2xl font-bold text-gray-900">Configuración de Mesas</h1>
              <p className="text-sm text-gray-500 mt-1">
                Administra los salones y diseña el plano de mesas
              </p>
            </div>
            <button
              onClick={handleAddSalon}
              className="px-4 py-2 flex items-center gap-2 bg-blue-600 text-white hover:bg-blue-700 rounded-lg transition-colors shadow-sm"
            >
              <Plus size={18} />
              <span className="text-sm font-medium">Agregar Salón</span>
            </button>
          </div>
        </div>
      </div>

      {/* Tabs de Salones */}
      <SalonTabs
        salones={salones}
        salonActivo={salonActivo}
        onSelectSalon={setSalonActivo}
        onEditSalon={handleEditSalon}
        onDeleteSalon={handleDeleteSalon}
      />

      {/* Contenido */}
      <div className="container mx-auto px-4 py-6">
        {error && (
          <div className="mb-4 bg-red-50 border border-red-200 rounded-lg p-4 flex items-start gap-3">
            <AlertCircle className="text-red-600 flex-shrink-0 mt-0.5" size={20} />
            <div className="flex-1">
              <p className="text-red-800 font-medium">Error</p>
              <p className="text-red-700 text-sm">{error}</p>
              <button
                onClick={loadMesas}
                className="mt-2 px-3 py-1 bg-red-600 text-white text-sm rounded hover:bg-red-700"
              >
                Reintentar
              </button>
            </div>
          </div>
        )}

        {loading ? (
          <div className="flex items-center justify-center py-12">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-blue-600"></div>
          </div>
        ) : (
          <div className="bg-white rounded-lg shadow-sm p-6">
            <MesasPlano
              idSalon={salonActivo!}
              mesas={mesas}
              onRefresh={loadMesas}
              onEditMesa={handleEditMesa}
              onDeleteMesa={handleDeleteMesa}
              onOcultarMesa={handleOcultarMesa}
              onAddMesa={handleAddMesa}
            />
          </div>
        )}
      </div>

      {/* Modales */}
      <MesaModal
        isOpen={mesaModal.isOpen}
        onClose={() => setMesaModal({ isOpen: false })}
        onSave={handleSaveMesa}
        mesa={mesaModal.mesa}
        posicion={mesaModal.posicion}
        idSalon={salonActivo!}
      />

      <SalonModal
        isOpen={salonModal.isOpen}
        onClose={() => setSalonModal({ isOpen: false })}
        onSave={handleSaveSalon}
        salon={salonModal.salon}
      />

      <ConfirmModal
        isOpen={confirmModal.isOpen}
        title={confirmModal.title}
        message={confirmModal.message}
        type={confirmModal.type}
        onConfirm={confirmModal.onConfirm}
        onCancel={() => setConfirmModal({ ...confirmModal, isOpen: false })}
      />
    </div>
  )
}

export default MesasConfigPage