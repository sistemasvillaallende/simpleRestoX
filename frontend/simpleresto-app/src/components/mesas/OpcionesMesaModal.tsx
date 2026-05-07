import { X, DollarSign, ArrowLeftRight, ArrowLeft } from 'lucide-react'
import type { Mesa } from '../../types/mesas'

interface OpcionesMesaModalProps {
  isOpen: boolean
  onClose: () => void
  onCerrarMesa: () => void
  onCambiarMesa: () => void
  mesa?: Mesa
}

export function OpcionesMesaModal({ 
  isOpen, 
  onClose, 
  onCerrarMesa, 
  onCambiarMesa,
  mesa 
}: OpcionesMesaModalProps) {
  if (!isOpen || !mesa) return null

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl max-w-md w-full mx-4">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b">
          <h2 className="text-xl font-semibold">
            Mesa {mesa.descripcionMesa || mesa.numeroMesa}
          </h2>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
          >
            <X size={24} />
          </button>
        </div>

        {/* Body */}
        <div className="p-6">
          {/* Información de la mesa */}
          <div className="bg-blue-50 border border-blue-200 rounded-lg p-4 mb-6">
            <div className="space-y-1 text-sm text-blue-800">
              <p>
                <span className="font-medium">Estado:</span> Ocupada
              </p>
              <p>
                <span className="font-medium">Comensales:</span> {mesa.cantidadPersonas} personas
              </p>
              {mesa.idComanda && (
                <p>
                  <span className="font-medium">Comanda:</span> #{mesa.idComanda}
                </p>
              )}
              {mesa.nombreUsuario && (
                <p>
                  <span className="font-medium">Mozo:</span> {mesa.nombreUsuario}
                </p>
              )}
              {mesa.fechaApertura && (
                <p>
                  <span className="font-medium">Apertura:</span>{' '}
                  {new Date(mesa.fechaApertura).toLocaleString('es-AR')}
                </p>
              )}
            </div>
          </div>

          {/* Opciones */}
          <div className="space-y-3">
            <button
              onClick={onCerrarMesa}
              className="w-full flex items-center justify-center gap-3 px-6 py-4 bg-yellow-600 text-white rounded-lg hover:bg-yellow-700 transition-colors text-lg font-medium"
            >
              <DollarSign size={24} />
              Cerrar Mesa
            </button>

            <button
              onClick={onCambiarMesa}
              className="w-full flex items-center justify-center gap-3 px-6 py-4 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors text-lg font-medium"
            >
              <ArrowLeftRight size={24} />
              Cambiar Mesa
            </button>

            <button
              onClick={onClose}
              className="w-full flex items-center justify-center gap-3 px-6 py-4 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition-colors text-lg font-medium"
            >
              <ArrowLeft size={24} />
              Volver
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}
