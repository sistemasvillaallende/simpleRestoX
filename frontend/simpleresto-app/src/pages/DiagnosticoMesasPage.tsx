import { useState } from 'react'
import { salonesService } from '../services/salonesService'
import { mesasConfigService } from '../services/mesasConfigService'
import { useAuthStore } from '../stores/authStore'

const DiagnosticoMesasPage = () => {
  const [resultado, setResultado] = useState<string>('')
  const [loading, setLoading] = useState(false)
  const { token, user } = useAuthStore()

  const test = async (nombre: string, fn: () => Promise<any>) => {
    setLoading(true)
    setResultado((prev) => prev + `\n\n=== ${nombre} ===\n`)
    
    try {
      const data = await fn()
      setResultado((prev) => prev + `✅ ÉXITO\n${JSON.stringify(data, null, 2)}`)
    } catch (error: any) {
      setResultado(
        (prev) =>
          prev +
          `❌ ERROR\nStatus: ${error.response?.status}\nMensaje: ${error.message}\nData: ${JSON.stringify(
            error.response?.data,
            null,
            2
          )}`
      )
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-gray-50 p-8">
      <div className="max-w-4xl mx-auto">
        <h1 className="text-3xl font-bold mb-6">🔍 Diagnóstico de Mesas</h1>

        {/* Info de autenticación */}
        <div className="bg-white rounded-lg p-6 shadow mb-6">
          <h2 className="text-xl font-semibold mb-4">Autenticación</h2>
          <div className="space-y-2 text-sm">
            <p>
              <strong>Token:</strong> {token ? `${token.substring(0, 20)}...` : '❌ NO HAY TOKEN'}
            </p>
            <p>
              <strong>Usuario:</strong> {user?.nombreUsuario || '❌ NO HAY USUARIO'}
            </p>
            <p>
              <strong>Empresa:</strong> {user?.idEmpresa || 'N/A'}
            </p>
            <p>
              <strong>Sucursal:</strong> {user?.idSucursal || 'N/A'}
            </p>
          </div>
        </div>

        {/* Botones de prueba */}
        <div className="bg-white rounded-lg p-6 shadow mb-6">
          <h2 className="text-xl font-semibold mb-4">Pruebas</h2>
          <div className="flex flex-wrap gap-3">
            <button
              onClick={() => test('GET Salones', () => salonesService.getAll())}
              disabled={loading}
              className="px-4 py-2 bg-blue-600 text-white rounded hover:bg-blue-700 disabled:bg-gray-400"
            >
              Test: GET Salones
            </button>
            <button
              onClick={() => test('GET Mesas Salón 1', () => mesasConfigService.getBySalon(1))}
              disabled={loading}
              className="px-4 py-2 bg-green-600 text-white rounded hover:bg-green-700 disabled:bg-gray-400"
            >
              Test: GET Mesas (Salón 1)
            </button>
            <button
              onClick={() =>
                test('Crear Salón', () =>
                  salonesService.create({ nombre: 'Test ' + Date.now() })
                )
              }
              disabled={loading}
              className="px-4 py-2 bg-purple-600 text-white rounded hover:bg-purple-700 disabled:bg-gray-400"
            >
              Test: POST Crear Salón
            </button>
            <button
              onClick={() => setResultado('')}
              className="px-4 py-2 bg-gray-600 text-white rounded hover:bg-gray-700"
            >
              Limpiar
            </button>
          </div>
        </div>

        {/* Resultados */}
        <div className="bg-gray-900 text-green-400 rounded-lg p-6 shadow">
          <h2 className="text-xl font-semibold mb-4 text-white">Resultados</h2>
          <pre className="text-xs whitespace-pre-wrap font-mono overflow-x-auto">
            {resultado || 'Haz clic en un botón para comenzar las pruebas...'}
          </pre>
        </div>
      </div>
    </div>
  )
}

export default DiagnosticoMesasPage
