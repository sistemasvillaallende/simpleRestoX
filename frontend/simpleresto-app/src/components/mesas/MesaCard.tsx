import { Users, Clock, DollarSign } from 'lucide-react'
import type { Mesa } from '../../types/mesas'
import { MesaEstado, getMesaEstadoColor } from '../../types/mesas'

interface MesaCardProps {
  mesa: Mesa
  onClick: () => void
  onCerrarMesa?: (mesa: Mesa) => void
  onCobrarMesa?: (mesa: Mesa) => void
}

export function MesaCard({ mesa, onClick, onCerrarMesa, onCobrarMesa }: MesaCardProps) {
  const estadoColor = getMesaEstadoColor(mesa.idEstado as MesaEstado)

  const handleCerrarClick = (e: React.MouseEvent) => {
    e.stopPropagation()
    if (onCerrarMesa) onCerrarMesa(mesa)
  }

  const handleCobrarClick = (e: React.MouseEvent) => {
    e.stopPropagation()
    if (onCobrarMesa) onCobrarMesa(mesa)
  }

  const getEstadoLabel = () => {
    switch (mesa.idEstado) {
      case MesaEstado.Libre:
        return 'Libre'
      case MesaEstado.Ocupada:
        return 'Ocupada'
      case MesaEstado.EsperaFacturacion:
        return 'Por Facturar'
      case MesaEstado.Deshabilitada:
        return 'Deshabilitada'
      default:
        return 'Desconocido'
    }
  }

  const getEstadoIcon = () => {
    switch (mesa.idEstado) {
      case MesaEstado.Ocupada:
        return <Users size={16} />
      case MesaEstado.EsperaFacturacion:
        return <DollarSign size={16} />
      default:
        return null
    }
  }

  return (
    <div
      onClick={onClick}
      className={`${estadoColor} rounded-lg p-3 cursor-pointer transition-all hover:scale-105 hover:shadow-lg border-2 ${
        mesa.idEstado === MesaEstado.Deshabilitada ? 'opacity-50' : ''
      } relative`}
    >
      {/* Botón cerrar mesa (ocupada) */}
      {mesa.idEstado === MesaEstado.Ocupada && onCerrarMesa && (
        <button
          onClick={handleCerrarClick}
          className="absolute -top-2 -right-2 bg-yellow-500 hover:bg-yellow-600 text-white rounded-full p-1.5 shadow-lg transition-colors z-10"
          title="Cerrar mesa"
        >
          <DollarSign size={14} />
        </button>
      )}

      {/* Botón cobrar (en espera de facturación) */}
      {mesa.idEstado === MesaEstado.EsperaFacturacion && onCobrarMesa && (
        <button
          onClick={handleCobrarClick}
          className="absolute -top-2 -right-2 bg-green-600 hover:bg-green-700 text-white rounded-full p-1.5 shadow-lg transition-colors z-10"
          title="Cobrar"
        >
          <DollarSign size={14} />
        </button>
      )}

      <div className="flex items-start justify-between mb-2">
        <div className="flex items-center gap-1">
          <h3 className="text-base font-bold">
            Mesa {mesa.descripcionMesa || mesa.numeroMesa}
          </h3>
        </div>
        <div className="flex items-center gap-1 text-xs px-2 py-0.5 bg-white bg-opacity-30 rounded-full">
          {getEstadoIcon()}
          <span className="font-medium">{getEstadoLabel()}</span>
        </div>
      </div>

      <div className="space-y-1.5 text-sm">
        <div className="flex items-center gap-1.5">
          <Users size={12} className="opacity-70" />
          <span className="text-xs">{mesa.cantidadPersonas} pers.</span>
        </div>

        {mesa.idEstado === MesaEstado.Ocupada && mesa.idComanda && (
          <div className="flex items-center gap-1.5">
            <Clock size={12} className="opacity-70" />
            <span className="text-xs">Cmd #{mesa.idComanda}</span>
          </div>
        )}

        {mesa.idEstado === MesaEstado.EsperaFacturacion && (
          <div className="mt-1.5 pt-1.5 border-t border-white border-opacity-30">
            <p className="text-xs font-medium">¡Lista para facturar!</p>
          </div>
        )}
      </div>
    </div>
  )
}
