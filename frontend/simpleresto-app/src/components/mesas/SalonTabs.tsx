import { Edit2, Trash2, MoreVertical } from 'lucide-react'
import { useState, useRef, useEffect } from 'react'
import type { Salon } from '../../types/mesas'

interface SalonTabsProps {
  salones: Salon[]
  salonActivo: number | null
  onSelectSalon: (idSalon: number) => void
  onEditSalon: (salon: Salon) => void
  onDeleteSalon: (idSalon: number) => void
}

export function SalonTabs({
  salones,
  salonActivo,
  onSelectSalon,
  onEditSalon,
  onDeleteSalon,
}: SalonTabsProps) {
  const [menuAbierto, setMenuAbierto] = useState<number | null>(null)
  const menuRef = useRef<HTMLDivElement>(null)

  // Cerrar menú al hacer clic fuera
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        setMenuAbierto(null)
      }
    }

    document.addEventListener('mousedown', handleClickOutside)
    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [])

  return (
    <div className="bg-white border-b">
      <div className="flex items-center gap-2 px-4 overflow-x-auto">
        {/* Tabs de salones */}
        {salones.map((salon) => (
          <div key={salon.id} className="relative group flex-shrink-0">
            <button
              onClick={() => onSelectSalon(salon.id)}
              className={`px-6 py-3 font-medium transition-colors relative ${
                salonActivo === salon.id
                  ? 'text-blue-600 border-b-2 border-blue-600'
                  : 'text-gray-600 hover:text-gray-900'
              }`}
            >
              {salon.nombre}
              <span className="ml-2 text-xs text-gray-400">
                ({salon.cantidadMesas})
              </span>
            </button>

            {/* Menú contextual del salón */}
            {salonActivo === salon.id && (
              <div className="absolute right-0 top-1/2 -translate-y-1/2" ref={menuRef}>
                <button
                  onClick={() => setMenuAbierto(menuAbierto === salon.id ? null : salon.id)}
                  className="p-1 hover:bg-gray-100 rounded transition-colors"
                >
                  <MoreVertical size={16} className="text-gray-400" />
                </button>

                {/* Dropdown menu */}
                {menuAbierto === salon.id && (
                  <div className="absolute right-0 mt-1 w-48 bg-white rounded-lg shadow-lg border z-10">
                    <button
                      onClick={() => {
                        onEditSalon(salon)
                        setMenuAbierto(null)
                      }}
                      className="w-full flex items-center gap-2 px-4 py-2 text-sm text-gray-700 hover:bg-gray-50 transition-colors"
                    >
                      <Edit2 size={14} />
                      Editar salón
                    </button>
                    {salon.id !== 1 && ( // No permitir eliminar el salón principal (ID=1)
                      <button
                        onClick={() => {
                          if (
                            confirm(
                              `¿Está seguro de eliminar el salón "${salon.nombre}"?\n\nEsto eliminará todas las mesas del salón.`
                            )
                          ) {
                            onDeleteSalon(salon.id)
                          }
                          setMenuAbierto(null)
                        }}
                        className="w-full flex items-center gap-2 px-4 py-2 text-sm text-red-600 hover:bg-red-50 transition-colors"
                      >
                        <Trash2 size={14} />
                        Eliminar salón
                      </button>
                    )}
                  </div>
                )}
              </div>
            )}
          </div>
        ))}
      </div>
    </div>
  )
}
