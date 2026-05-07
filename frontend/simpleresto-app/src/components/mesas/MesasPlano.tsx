import { useState, useMemo } from 'react'
import { DndContext, DragEndEvent, DragOverlay, DragStartEvent, useDraggable, useDroppable } from '@dnd-kit/core'
import { Plus, Edit2, Trash2, Lock, Unlock } from 'lucide-react'
import type { MesaConfig } from '../../types/mesas'
import { getMesaColor, calcularPosicion } from '../../types/mesas'
import { mesasConfigService } from '../../services/mesasConfigService'

interface MesasPlanoProps {
  idSalon: number | null
  mesas: MesaConfig[]
  onRefresh: () => void
  onEditMesa: (mesa: MesaConfig) => void
  onDeleteMesa: (idMesa: number) => void
  onOcultarMesa: (idMesa: number) => void
  onAddMesa: (posicion: number) => void
}

export function MesasPlano({
  mesas,
  onRefresh,
  onEditMesa,
  onDeleteMesa,
  onOcultarMesa,
  onAddMesa,
}: MesasPlanoProps) {
  console.log('🎨 MesasPlano renderizado con:', { 
    cantidadMesas: mesas.length, 
    mesas: mesas 
  })
  
  const [activeMesa, setActiveMesa] = useState<MesaConfig | null>(null)
  const [isDraggingAddButton, setIsDraggingAddButton] = useState(false)

  const handleDragStart = (event: DragStartEvent) => {
    // Si es el botón de agregar (id 'add-button'), no seteamos activeMesa
    if (event.active.id === 'add-button') {
      setIsDraggingAddButton(true)
      return
    }
    
    const mesa = mesas.find((m) => m.idMesa === event.active.id)
    if (mesa) {
      setActiveMesa(mesa)
    }
  }

  const handleDragEnd = async (event: DragEndEvent) => {
    const { active, over } = event
    setActiveMesa(null)
    setIsDraggingAddButton(false)

    if (!over || active.id === over.id) {
      return
    }

    // Si estamos arrastrando el botón de agregar
    if (active.id === 'add-button') {
      const nuevaPosicion = Number(over.id)
      onAddMesa(nuevaPosicion)
      return
    }

    // Si estamos moviendo una mesa existente
    const idMesa = Number(active.id)
    const nuevaPosicion = Number(over.id)

    try {
      await mesasConfigService.updatePosicion(idMesa, { nuevaPosicion })
      onRefresh()
    } catch (error) {
      console.error('Error al mover mesa:', error)
      alert('Error al mover la mesa')
    }
  }

  // Crear grilla 10x10
  const grilla = useMemo(() => {
    console.log('🔨 Generando grilla con mesas:', mesas)
    const cells: Array<{ posicion: number; mesa?: MesaConfig }> = []
    for (let fila = 0; fila < 10; fila++) {
      for (let col = 0; col < 10; col++) {
        const posicion = calcularPosicion(fila, col)
        const mesa = mesas.find((m) => m.posicion === posicion)
        if (mesa) {
          console.log(`✓ Mesa encontrada en posición ${posicion}:`, mesa)
        }
        cells.push({ posicion, mesa })
      }
    }
    console.log(`📋 Grilla generada con ${cells.length} celdas, ${cells.filter(c => c.mesa).length} con mesas`)
    return cells
  }, [mesas])

  return (
    <DndContext onDragStart={handleDragStart} onDragEnd={handleDragEnd}>
      <div className="space-y-4">
        {/* Mensaje informativo */}
        {mesas.length === 0 && (
          <div className="bg-blue-50 border border-blue-200 rounded-lg p-4 text-blue-800">
            <p className="font-semibold">Este salón no tiene mesas configuradas</p>
            <p className="text-sm mt-1">
              Haz clic en una celda vacía o arrastra el botón + para agregar tu primera mesa
            </p>
          </div>
        )}

        {/* Botón agregar */}
        <div className="flex items-center gap-2 p-4 bg-gray-50 rounded-lg border-2 border-dashed border-gray-300">
          <AddButton />
          <div className="text-sm text-gray-600">
            <p className="font-semibold">Arrastra el botón + a una celda vacía para agregar una mesa</p>
            <p>O arrastra una mesa existente para moverla</p>
          </div>
        </div>

        {/* Grilla 10x10 */}
        <div className="grid grid-cols-10 gap-1 p-4 bg-gray-100 rounded-lg">
          {grilla.map(({ posicion, mesa }) => (
            <Celda
              key={posicion}
              posicion={posicion}
              mesa={mesa}
              onEdit={onEditMesa}
              onDelete={onDeleteMesa}
              onOcultar={onOcultarMesa}
              onAdd={onAddMesa}
            />
          ))}
        </div>
      </div>

      <DragOverlay>
        {activeMesa && (
          <div className="w-20 h-20 bg-white border-2 border-blue-500 rounded-lg shadow-lg flex items-center justify-center">
            <span className="text-xl font-bold">{activeMesa.numeroMesa}</span>
          </div>
        )}
        {isDraggingAddButton && (
          <div className="w-20 h-20 bg-blue-500 rounded-lg flex items-center justify-center text-white shadow-lg">
            <Plus size={32} />
          </div>
        )}
      </DragOverlay>
    </DndContext>
  )
}

interface CeldaProps {
  posicion: number
  mesa?: MesaConfig
  onEdit: (mesa: MesaConfig) => void
  onDelete: (idMesa: number) => void
  onOcultar: (idMesa: number) => void
  onAdd: (posicion: number) => void
}

function Celda({ posicion, mesa, onEdit, onDelete, onOcultar, onAdd }: CeldaProps) {
  const { setNodeRef } = useDroppable({
    id: posicion,
  })

  if (!mesa) {
    // Celda vacía - droppable
    return (
      <div
        ref={setNodeRef}
        onClick={() => onAdd(posicion)}
        className="w-20 h-20 bg-gray-200 border border-gray-300 rounded hover:bg-gray-300 cursor-pointer transition-colors flex items-center justify-center"
        title={`Posición ${posicion} - Clic para agregar mesa`}
      >
        <span className="text-gray-400 text-xs">{posicion}</span>
      </div>
    )
  }

  // Celda con mesa - draggable
  return (
    <div ref={setNodeRef} className="relative">
      <MesaItem
        mesa={mesa}
        onEdit={onEdit}
        onDelete={onDelete}
        onOcultar={onOcultar}
      />
    </div>
  )
}

interface MesaItemProps {
  mesa: MesaConfig
  onEdit: (mesa: MesaConfig) => void
  onDelete: (idMesa: number) => void
  onOcultar: (idMesa: number) => void
}

function MesaItem({ mesa, onEdit, onDelete, onOcultar }: MesaItemProps) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: mesa.idMesa,
  })

  const style: React.CSSProperties = {
    transform: transform ? `translate3d(${transform.x}px, ${transform.y}px, 0)` : undefined,
    opacity: isDragging ? 0.5 : 1,
    cursor: isDragging ? 'grabbing' : 'grab',
  }

  const colorClass = getMesaColor(mesa.forma, mesa.estado)
  const borderRadius = mesa.forma === 2 ? 'rounded-full' : 'rounded-lg' // 2 = Redonda

  return (
    <div
      ref={setNodeRef}
      style={style}
      className={`w-20 h-20 ${colorClass} border-2 ${borderRadius} flex flex-col items-center justify-center shadow-sm hover:shadow-md transition-shadow relative group`}
      title={mesa.estado === -1 ? 'Mesa deshabilitada' : 'Mesa activa'}
    >
      {/* Área draggable - solo el número */}
      <div {...listeners} {...attributes} className="cursor-grab active:cursor-grabbing">
        <div className="text-xl font-bold">{mesa.numeroMesa}</div>
      </div>

      {/* Línea divisoria */}
      <div className="w-full h-px bg-current opacity-30 my-1" />

      {/* Botones de acción */}
      <div className="flex gap-1" onPointerDown={(e) => e.stopPropagation()}>
        <button
          onClick={(e) => {
            e.stopPropagation()
            e.preventDefault()
            onEdit(mesa)
          }}
          className="p-1 hover:bg-black/10 rounded transition-colors"
          title="Editar mesa"
        >
          <Edit2 size={12} />
        </button>
        <button
          onClick={(e) => {
            e.stopPropagation()
            e.preventDefault()
            onDelete(mesa.idMesa)
          }}
          className="p-1 hover:bg-black/10 rounded transition-colors"
          title="Eliminar mesa"
        >
          <Trash2 size={12} />
        </button>
        <button
          onClick={(e) => {
            e.stopPropagation()
            e.preventDefault()
            onOcultar(mesa.idMesa)
          }}
          className="p-1 hover:bg-black/10 rounded transition-colors"
          title={mesa.estado === -1 ? 'Habilitar mesa' : 'Deshabilitar mesa'}
        >
          {mesa.estado === -1 ? <Unlock size={12} /> : <Lock size={12} />}
        </button>
      </div>

      {/* Badge de sillas */}
      <div className="absolute -top-2 -right-2 bg-white rounded-full px-1.5 py-0.5 text-xs font-semibold shadow">
        {mesa.cantSillas}
      </div>
    </div>
  )
}

// Componente del botón de agregar draggable
function AddButton() {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({
    id: 'add-button',
  })

  const style: React.CSSProperties = {
    transform: transform ? `translate3d(${transform.x}px, ${transform.y}px, 0)` : undefined,
    opacity: isDragging ? 0.5 : 1,
    cursor: isDragging ? 'grabbing' : 'grab',
  }

  return (
    <div
      ref={setNodeRef}
      style={style}
      {...listeners}
      {...attributes}
      className="w-20 h-20 bg-blue-500 rounded-lg flex items-center justify-center text-white hover:bg-blue-600 transition-colors"
    >
      <Plus size={32} />
    </div>
  )
}
