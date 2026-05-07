import { ShoppingBag } from 'lucide-react'

export default function ComandasPage() {
  return (
    <div>
      <div className="flex items-center gap-3 mb-6">
        <ShoppingBag className="w-8 h-8 text-primary-600" />
        <h1 className="text-3xl font-bold text-gray-900">Comandas</h1>
      </div>

      <div className="card">
        <p className="text-gray-600">Gestión de comandas en desarrollo...</p>
      </div>
    </div>
  )
}
