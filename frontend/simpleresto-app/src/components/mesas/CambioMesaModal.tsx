import { useState } from 'react'
import { X, ArrowRight } from 'lucide-react'
import type { Mesa } from '../../types/mesas'

interface CambioMesaModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: (idMesaDestino: number) => void
  mesaOrigen: Mesa
  mesasLibres: Mesa[]
}

export function CambioMesaModal({
  isOpen,
  onClose,
  onConfirm,
  mesaOrigen,
  mesasLibres,
}: CambioMesaModalProps) {
  const [mesaSeleccionada, setMesaSeleccionada] = useState<number | null>(null)

  if (!isOpen) return null

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    if (mesaSeleccionada) {
      onConfirm(mesaSeleccionada)
      setMesaSeleccionada(null)
    }
  }

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg p-6 w-full max-w-2xl shadow-xl max-h-[90vh] overflow-y-auto">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold text-gray-900">Cambio de Mesa</h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X size={24} />
          </button>
        </div>

        <div className="mb-6 p-4 bg-yellow-50 rounded-lg border border-yellow-200 flex items-center gap-4">
          <div className="flex-1">
            <p className="text-yellow-900 font-semibold">
              Mesa Origen: {mesaOrigen.descripcionMesa || mesaOrigen.numeroMesa}
            </p>
            <p className="text-yellow-700 text-sm">
              Comanda #{mesaOrigen.idComanda}
            </p>
          </div>
          <ArrowRight className="text-yellow-600" size={24} />
          <div className="flex-1 text-right">
            <p className="text-yellow-900 font-semibold">Mesa Destino</p>
            <p className="text-yellow-700 text-sm">Seleccione abajo</p>
          </div>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="mb-6">
            <label className="block text-sm font-medium text-gray-700 mb-3">
              Seleccione la mesa destino:
            </label>

            {mesasLibres.length === 0 ? (
              <div className="text-center py-8 text-gray-500">
                <p className="text-lg">No hay mesas libres disponibles</p>
                <p className="text-sm mt-2">Todas las mesas están ocupadas o deshabilitadas</p>
              </div>
            ) : (
              <div className="grid grid-cols-2 md:grid-cols-3 gap-3 max-h-96 overflow-y-auto">
                {mesasLibres.map((mesa) => (
                  <div
                    key={mesa.idMesa}
                    onClick={() => setMesaSeleccionada(mesa.idMesa)}
                    className={`p-4 border-2 rounded-lg cursor-pointer transition-all ${
                      mesaSeleccionada === mesa.idMesa
                        ? 'border-blue-500 bg-blue-50'
                        : 'border-gray-200 hover:border-blue-300 hover:bg-gray-50'
                    }`}
                  >
                    <p className="font-semibold text-gray-900">
                      Mesa {mesa.descripcionMesa || mesa.numeroMesa}
                    </p>
                    <p className="text-sm text-gray-600">{mesa.cantidadPersonas} personas</p>
                    <div className="mt-2">
                      <span className="text-xs px-2 py-1 bg-green-100 text-green-800 rounded-full">
                        Libre
                      </span>
                    </div>
                  </div>
                ))}
              </div>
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
              disabled={!mesaSeleccionada}
              className="flex-1 px-4 py-3 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors font-medium shadow-sm disabled:opacity-50 disabled:cursor-not-allowed"
            >
              Confirmar Cambio
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
