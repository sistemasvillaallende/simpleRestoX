import { useState, useEffect } from 'react'
import { X } from 'lucide-react'
import type { MesaConfig, MesaForma } from '../../types/mesas'
import { MesaFormaLabels } from '../../types/mesas'

interface MesaModalProps {
  isOpen: boolean
  onClose: () => void
  onSave: (data: MesaModalData) => void
  mesa?: MesaConfig // Si existe, es edición
  posicion?: number // Para creación
  idSalon: number
}

export interface MesaModalData {
  numeroMesa: number
  descripcionMesa: string
  cantSillas: number
  forma: MesaForma
}

export function MesaModal({ isOpen, onClose, onSave, mesa, posicion }: MesaModalProps) {
  const [formData, setFormData] = useState<MesaModalData>({
    numeroMesa: 0,
    descripcionMesa: '',
    cantSillas: 4,
    forma: 0,
  })

  const [errors, setErrors] = useState<Record<string, string>>({})

  useEffect(() => {
    if (mesa) {
      // Modo edición
      setFormData({
        numeroMesa: mesa.numeroMesa,
        descripcionMesa: mesa.descripcionMesa,
        cantSillas: mesa.cantSillas,
        forma: mesa.forma,
      })
    } else {
      // Modo creación - reset
      setFormData({
        numeroMesa: 0,
        descripcionMesa: '',
        cantSillas: 4,
        forma: 0,
      })
    }
    setErrors({})
  }, [mesa, isOpen])

  const validate = (): boolean => {
    const newErrors: Record<string, string> = {}

    if (!formData.numeroMesa || formData.numeroMesa <= 0) {
      newErrors.numeroMesa = 'El número de mesa es requerido'
    }

    if (!formData.cantSillas || formData.cantSillas <= 0) {
      newErrors.cantSillas = 'La cantidad de sillas es requerida'
    }

    setErrors(newErrors)
    return Object.keys(newErrors).length === 0
  }

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()

    if (!validate()) {
      return
    }

    onSave(formData)
  }

  if (!isOpen) return null

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl max-w-md w-full mx-4">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b">
          <h2 className="text-xl font-semibold">
            {mesa ? 'Editar Mesa' : 'Agregar Mesa'}
          </h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X size={24} />
          </button>
        </div>

        {/* Body */}
        <form onSubmit={handleSubmit} className="p-6 space-y-4">
          {/* Número de Mesa */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Número de Mesa <span className="text-red-500">*</span>
            </label>
            <input
              type="number"
              value={formData.numeroMesa || ''}
              onChange={(e) =>
                setFormData({ ...formData, numeroMesa: parseInt(e.target.value) || 0 })
              }
              className={`w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 ${
                errors.numeroMesa ? 'border-red-500' : 'border-gray-300'
              }`}
              placeholder="Ingrese el número de mesa"
            />
            {errors.numeroMesa && (
              <p className="text-red-500 text-sm mt-1">{errors.numeroMesa}</p>
            )}
          </div>

          {/* Descripción */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Descripción (opcional)
            </label>
            <input
              type="text"
              value={formData.descripcionMesa}
              onChange={(e) =>
                setFormData({ ...formData, descripcionMesa: e.target.value })
              }
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
              placeholder="Ej: VIP, Terraza, A1..."
            />
          </div>

          {/* Cantidad de Sillas */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Cantidad de Sillas <span className="text-red-500">*</span>
            </label>
            <input
              type="number"
              value={formData.cantSillas || ''}
              onChange={(e) =>
                setFormData({ ...formData, cantSillas: parseInt(e.target.value) || 0 })
              }
              className={`w-full px-3 py-2 border rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 ${
                errors.cantSillas ? 'border-red-500' : 'border-gray-300'
              }`}
              placeholder="Cantidad de personas"
            />
            {errors.cantSillas && (
              <p className="text-red-500 text-sm mt-1">{errors.cantSillas}</p>
            )}
          </div>

          {/* Forma */}
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">
              Forma de la Mesa
            </label>
            <select
              value={formData.forma}
              onChange={(e) =>
                setFormData({ ...formData, forma: parseInt(e.target.value) as MesaForma })
              }
              className="w-full px-3 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500"
            >
              {Object.entries(MesaFormaLabels).map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </div>

          {/* Info de posición (solo en creación) */}
          {!mesa && posicion !== undefined && (
            <div className="bg-blue-50 border border-blue-200 rounded-lg p-3 text-sm text-blue-700">
              <p>
                <strong>Posición:</strong> {posicion}
              </p>
            </div>
          )}

          {/* Buttons */}
          <div className="flex gap-3 pt-4">
            <button
              type="button"
              onClick={onClose}
              className="flex-1 px-4 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition-colors"
            >
              Cancelar
            </button>
            <button
              type="submit"
              className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors"
            >
              {mesa ? 'Actualizar' : 'Crear'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
