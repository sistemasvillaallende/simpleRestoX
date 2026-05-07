import { useState, useEffect } from 'react'
import { X, DollarSign, AlertCircle } from 'lucide-react'
import type { Mesa } from '../../types/mesas'
import { comandasService, type Comanda } from '../../services/comandasService'


interface CerrarMesaModalProps {
  isOpen: boolean
  onClose: () => void
  onConfirm: (comanda: Comanda | null) => Promise<void>
  mesa?: Mesa
  onAgregarProductos?: () => void
}

export function CerrarMesaModal({ isOpen, onClose, onConfirm, mesa, onAgregarProductos }: CerrarMesaModalProps) {
  const [loading, setLoading] = useState(false)
  const [comanda, setComanda] = useState<Comanda | null>(null)
  const [loadingComanda, setLoadingComanda] = useState(false)

  // Cargar comanda cuando se abre el modal
  useEffect(() => {
    const loadComanda = async () => {
      if (isOpen && mesa?.idComanda) {
        setLoadingComanda(true)
        try {
          const data = await comandasService.getById(mesa.idComanda)
          setComanda(data)
        } catch (error) {
          console.error('Error al cargar comanda:', error)
          setComanda(null)
        } finally {
          setLoadingComanda(false)
        }
      } else {
        setComanda(null)
      }
    }
    loadComanda()
  }, [isOpen, mesa?.idComanda])

  const handleConfirm = async () => {
    setLoading(true)
    try {
      await onConfirm(comanda)
    } finally {
      setLoading(false)
    }
  }


  const handleAgregarProductos = () => {
    if (onAgregarProductos) {
      onAgregarProductos();
    } else {
      alert('Agregar productos a la comanda');
    }
  };

  if (!isOpen || !mesa) return null;

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50">
      <div className="bg-white rounded-lg shadow-xl max-w-md w-full mx-4">
        {/* Header */}
        <div className="flex items-center justify-between p-6 border-b">
          <div className="flex items-center gap-3">
            <div className="w-10 h-10 bg-yellow-100 rounded-full flex items-center justify-center">
              <DollarSign className="text-yellow-600" size={24} />
            </div>
            <h2 className="text-xl font-semibold">Cerrar Mesa</h2>
          </div>
          <button
            onClick={onClose}
            className="text-gray-400 hover:text-gray-600 transition-colors"
            disabled={loading}
          >
            <X size={24} />
          </button>
        </div>

        {/* Body */}
        <div className="p-6 max-h-[70vh] overflow-y-auto">
          {/* Información de la mesa */}
          <div className="bg-blue-50 border border-blue-200 rounded-lg p-4 mb-4">
            <h3 className="font-semibold text-blue-900 mb-2">
              Mesa {mesa.descripcionMesa || mesa.numeroMesa}
            </h3>
            <div className="space-y-1 text-sm text-blue-800">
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

          {/* Productos de la comanda */}
          {loadingComanda ? (
            <div className="bg-gray-50 border border-gray-200 rounded-lg p-6 mb-4">
              <div className="flex items-center justify-center">
                <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600"></div>
                <span className="ml-3 text-gray-600">Cargando productos...</span>
              </div>
            </div>
          ) : comanda && comanda.detalles.length > 0 ? (
            <div className="bg-white border-2 border-gray-300 rounded-lg mb-4">
              <div className="bg-gray-100 p-3 border-b-2 border-gray-300">
                <h4 className="font-bold text-gray-900">PRODUCTOS</h4>
              </div>
              <div className="p-4">
                <table className="w-full text-sm">
                  <thead>
                    <tr className="border-b border-gray-300">
                      <th className="text-left py-2 font-semibold text-gray-700">ITEM</th>
                      <th className="text-right py-2 font-semibold text-gray-700">IMPORTE</th>
                    </tr>
                  </thead>
                  <tbody>
                    {comanda.detalles.map((detalle) => (
                      <tr key={detalle.idDetalleComanda} className="border-b border-gray-200">
                        <td className="py-2 text-gray-800">
                          {detalle.nombreProducto}
                          {detalle.cantidad > 1 && (
                            <span className="text-gray-500 ml-1">x{detalle.cantidad}</span>
                          )}
                        </td>
                        <td className="py-2 text-right font-medium text-gray-900">
                          $ {detalle.importe.toFixed(2)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                  <tfoot>
                    <tr className="border-t-2 border-gray-400">
                      <td className="py-3 font-bold text-gray-900 text-right" colSpan={2}>
                        <span className="inline-flex items-center gap-1">
                          Total:
                          <span className="text-xl font-bold text-gray-900">$</span>
                          <span className="text-xl font-bold text-gray-900">{comanda.importeTotal.toFixed(2)}</span>
                        </span>
                      </td>
                    </tr>
                  </tfoot>
                </table>
              </div>
            </div>
          ) : (
            <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-4 mb-4">
              <p className="text-yellow-800 text-sm">
                No hay productos en esta comanda
              </p>
            </div>
          )}

          {/* Advertencia */}
          <div className="bg-yellow-50 border border-yellow-200 rounded-lg p-4 mb-4">
            <div className="flex gap-3">
              <AlertCircle className="text-yellow-600 flex-shrink-0 mt-0.5" size={20} />
              <div className="text-sm text-yellow-800">
                <p className="font-semibold mb-1">Importante:</p>
                <p>
                  Al cerrar la mesa, se marcará como "En espera de facturación". 
                  La mesa quedará disponible para facturar desde el módulo de facturación.
                </p>
              </div>
            </div>
          </div>

          {/* Mensaje */}
          <p className="text-gray-700 text-center">
            ¿Estás seguro de que deseas cerrar esta mesa?
          </p>
        </div>

        {/* Footer */}
        <div className="flex gap-3 p-6 border-t">
          <button
            type="button"
            onClick={onClose}
            disabled={loading}
            className="flex-1 px-4 py-2 bg-gray-200 text-gray-700 rounded-lg hover:bg-gray-300 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
          >
            Cancelar
          </button>
          <button
            type="button"
            onClick={handleAgregarProductos}
            disabled={loading}
            className="flex-1 px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
          >
            Agregar productos
          </button>
          <button
            type="button"
            onClick={handleConfirm}
            disabled={loading}
            className="flex-1 px-4 py-2 bg-yellow-600 text-white rounded-lg hover:bg-yellow-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center gap-2"
          >
            {loading ? (
              <>
                <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-white"></div>
                Procesando...
              </>
            ) : (
              <>
                <DollarSign size={18} />
                Cerrar Mesa
              </>
            )}
          </button>
        </div>
      </div>
    </div>
  )
}
