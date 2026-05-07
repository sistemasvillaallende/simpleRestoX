import { useState } from 'react'
import { X, Users } from 'lucide-react'

interface AbrirMesaModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: (cantidadComensales: number) => void
  mesa: {
    numeroMesa: number
    descripcionMesa: string
    cantSillas: number
  }
}

export function AbrirMesaModal({ isOpen, onClose, onConfirm, mesa }: AbrirMesaModalProps) {
  const [comensales, setComensales] = useState(2)

  if (!isOpen) return null

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    onConfirm(comensales)
    setComensales(2)
  }

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg p-6 w-96 shadow-xl">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold text-gray-900">Abrir Mesa</h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X size={24} />
          </button>
        </div>

        <div className="mb-6 p-4 bg-blue-50 rounded-lg border border-blue-200">
          <p className="text-blue-900 font-semibold text-lg">
            Mesa {mesa.descripcionMesa || mesa.numeroMesa}
          </p>
          <p className="text-blue-700 text-sm flex items-center gap-2 mt-1">
            <Users size={16} />
            Capacidad: {mesa.cantSillas} sillas
          </p>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="mb-6">
            <label className="block text-sm font-medium text-gray-700 mb-2">
              Cantidad de Comensales
            </label>
            <input
              type="number"
              min="1"
              max={mesa.cantSillas}
              value={comensales}
              onChange={(e) => setComensales(parseInt(e.target.value) || 1)}
              className="w-full px-4 py-3 text-lg border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
              autoFocus
            />
            {comensales > mesa.cantSillas && (
              <p className="text-orange-600 text-xs mt-1">
                ⚠️ Supera la capacidad de la mesa ({mesa.cantSillas} sillas)
              </p>
            )}
          </div>

          <div className="flex gap-3">
            <button
              type="button"
              onClick={onClose}
              className="flex-1 px-4 py-3 border border-gray-300 rounded-lg text-gray-700 hover:bg-gray-50 transition-colors font-medium"
            >
              Cancelar
            </button>
            <button
              type="submit"
              className="flex-1 px-4 py-3 bg-green-600 text-white rounded-lg hover:bg-green-700 transition-colors font-medium shadow-sm"
            >
              Abrir Mesa
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
