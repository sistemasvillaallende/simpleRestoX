import { useMemo } from 'react'
import { Users, Clock, DollarSign } from 'lucide-react'
import type { Mesa } from '../../types/mesas'
import { MesaEstado, getMesaEstadoColor, calcularPosicion } from '../../types/mesas'

interface MesasPlanoOperacionalProps {
  mesas: Mesa[]
  onMesaClick: (mesa: Mesa) => void
  onCerrarMesa?: (mesa: Mesa) => void
  onCobrarMesa?: (mesa: Mesa) => void
}

export function MesasPlanoOperacional({ mesas, onMesaClick, onCerrarMesa, onCobrarMesa }: MesasPlanoOperacionalProps) {
  // Crear grilla 10x10
  const grilla = useMemo(() => {
    const cells: Array<{ posicion: number; mesa?: Mesa }> = []
    for (let fila = 0; fila < 10; fila++) {
      for (let col = 0; col < 10; col++) {
        const posicion = calcularPosicion(fila, col)
        const mesa = mesas.find((m) => m.posicion === posicion)
        cells.push({ posicion, mesa })
      }
    }
    return cells
  }, [mesas])

  return (
    <div className="space-y-4">
      {/* Mensaje informativo */}
      {mesas.length === 0 && (
        <div className="bg-blue-50 border border-blue-200 rounded-lg p-4 text-blue-800">
          <p className="font-semibold">Este salón no tiene mesas</p>
          <p className="text-sm mt-1">
            Configura las mesas desde el menú Configuración de Mesas
          </p>
        </div>
      )}

      {/* Grilla 10x10 */}
      <div className="grid grid-cols-10 gap-1 p-4 bg-gray-100 rounded-lg">
        {grilla.map(({ posicion, mesa }) => (
          <Celda
            key={posicion}
            posicion={posicion}
            mesa={mesa}
            onClick={onMesaClick}
            onCerrarMesa={onCerrarMesa}
            onCobrarMesa={onCobrarMesa}
          />
        ))}
      </div>
    </div>
  )
}

interface CeldaProps {
  posicion: number
  mesa?: Mesa
  onClick: (mesa: Mesa) => void
  onCerrarMesa?: (mesa: Mesa) => void
  onCobrarMesa?: (mesa: Mesa) => void
}

function Celda({ posicion, mesa, onClick, onCerrarMesa, onCobrarMesa }: CeldaProps) {
  if (!mesa) {
    // Celda vacía
    return (
      <div
        className="w-20 h-20 bg-gray-200 border border-gray-300 rounded"
        title={`Posición ${posicion}`}
      >
        <span className="text-gray-400 text-xs opacity-0">{posicion}</span>
      </div>
    )
  }

  // Celda con mesa
  return (
    <MesaItem mesa={mesa} onClick={onClick} onCerrarMesa={onCerrarMesa} onCobrarMesa={onCobrarMesa} />
  )
}

interface MesaItemProps {
  mesa: Mesa
  onClick: (mesa: Mesa) => void
  onCerrarMesa?: (mesa: Mesa) => void
  onCobrarMesa?: (mesa: Mesa) => void
}

function MesaItem({ mesa, onClick, onCerrarMesa, onCobrarMesa }: MesaItemProps) {
  const estadoColor = getMesaEstadoColor(mesa.idEstado as MesaEstado)
  const borderRadius = mesa.forma === 2 ? 'rounded-full' : 'rounded-lg'

  const handleClick = () => {
    onClick(mesa)
  }

  const handleRightClick = (e: React.MouseEvent) => {
    e.preventDefault()
    if (mesa.idEstado === MesaEstado.Ocupada && onCerrarMesa) {
      onCerrarMesa(mesa)
    } else if (mesa.idEstado === MesaEstado.EsperaFacturacion && onCobrarMesa) {
      onCobrarMesa(mesa)
    }
  }

  const getEstadoIcon = () => {
    switch (mesa.idEstado) {
      case MesaEstado.Ocupada:
        return <Users size={14} className="text-white" />
      case MesaEstado.EsperaFacturacion:
        return <DollarSign size={14} className="text-white" />
      case MesaEstado.Libre:
        return <Users size={14} className="text-white opacity-50" />
      default:
        return null
    }
  }

  return (
    <div
      onClick={handleClick}
      onContextMenu={handleRightClick}
      className={`w-20 h-20 ${estadoColor} border-2 ${borderRadius} flex flex-col items-center justify-center shadow-sm hover:shadow-lg hover:scale-105 cursor-pointer transition-all relative`}
      title={`Mesa ${mesa.descripcionMesa || mesa.numeroMesa}${mesa.idEstado === MesaEstado.Ocupada ? '\nClick derecho para cerrar' : mesa.idEstado === MesaEstado.EsperaFacturacion ? '\nClick para cobrar' : ''}`}
    >
      {/* Número de mesa */}
      <div className="text-xl font-bold text-white">{mesa.numeroMesa}</div>

      {/* Línea divisoria */}
      <div className="w-full h-px bg-white opacity-30 my-1" />

      {/* Info y estado */}
      <div className="flex items-center gap-1">
        {getEstadoIcon()}
        <span className="text-xs text-white font-medium">
          {mesa.cantidadPersonas}
        </span>
      </div>

      {/* Badge de comanda (si está ocupada) */}
      {mesa.idEstado === MesaEstado.Ocupada && mesa.idComanda && (
        <div className="absolute -top-1 -right-1 bg-white rounded-full px-1.5 py-0.5 text-xs font-bold text-gray-800 shadow-md flex items-center gap-0.5">
          <Clock size={10} />
          {mesa.idComanda}
        </div>
      )}

      {/* Indicador de facturación */}
      {mesa.idEstado === MesaEstado.EsperaFacturacion && (
        <div className="absolute -top-1 -right-1 bg-yellow-400 rounded-full p-1 shadow-md animate-pulse">
          <DollarSign size={12} className="text-yellow-900" />
        </div>
      )}
    </div>
  )
}
