import { CheckCircle, X } from 'lucide-react'
import { useEffect } from 'react'

interface SuccessModalProps {
  isOpen: boolean
  message: string
  onClose: () => void
  autoCloseDelay?: number
}

export default function SuccessModal({ 
  isOpen, 
  message, 
  onClose,
  autoCloseDelay = 2000 
}: SuccessModalProps) {
  useEffect(() => {
    if (isOpen && autoCloseDelay > 0) {
      const timer = setTimeout(onClose, autoCloseDelay)
      return () => clearTimeout(timer)
    }
  }, [isOpen, autoCloseDelay, onClose])

  if (!isOpen) return null

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center">
      {/* Backdrop */}
      <div 
        className="absolute inset-0 bg-black/30 backdrop-blur-sm"
        onClick={onClose}
      />

      {/* Modal */}
      <div className="relative bg-white rounded-2xl shadow-2xl p-8 max-w-md w-full mx-4 animate-scale-in">
        {/* Close button */}
        <button
          onClick={onClose}
          className="absolute top-4 right-4 text-gray-400 hover:text-gray-600 transition-colors"
        >
          <X size={20} />
        </button>

        {/* Content */}
        <div className="flex flex-col items-center text-center">
          {/* Success icon with animation */}
          <div className="mb-4 relative">
            <div className="absolute inset-0 bg-green-100 rounded-full animate-ping opacity-75" />
            <div className="relative bg-green-100 rounded-full p-4">
              <CheckCircle size={48} className="text-green-600" strokeWidth={2} />
            </div>
          </div>

          {/* Message */}
          <h3 className="text-xl font-semibold text-gray-900 mb-2">
            ¡Operación Exitosa!
          </h3>
          <p className="text-gray-600 text-base leading-relaxed">
            {message}
          </p>

          {/* Action button */}
          <button
            onClick={onClose}
            className="mt-6 px-6 py-2.5 bg-green-600 text-white rounded-lg font-medium
                     hover:bg-green-700 active:bg-green-800 transition-colors
                     focus:outline-none focus:ring-2 focus:ring-green-500 focus:ring-offset-2"
          >
            Continuar
          </button>
        </div>
      </div>

      <style>{`
        @keyframes scale-in {
          0% {
            opacity: 0;
            transform: scale(0.9);
          }
          100% {
            opacity: 1;
            transform: scale(1);
          }
        }
        .animate-scale-in {
          animation: scale-in 0.2s ease-out;
        }
      `}</style>
    </div>
  )
}
