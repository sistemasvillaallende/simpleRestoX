import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { LogIn, Store, Building2, ChevronRight } from 'lucide-react'
import { useAuthStore } from '../stores/authStore'
import { authService, LoginInitialResponse } from '../services/authService'

export default function LoginPage() {
  const navigate = useNavigate()
  const login = useAuthStore((state) => state.login)
  
  // Estado para login en 2 pasos
  const [step, setStep] = useState<'credentials' | 'tenant'>('credentials')
  const [credentials, setCredentials] = useState({
    cuit: '',
    nombreUsuario: '',
    password: '',
  })
  const [loginData, setLoginData] = useState<LoginInitialResponse | null>(null)
  const [selectedEmpresa, setSelectedEmpresa] = useState<number | null>(null)
  const [selectedSucursal, setSelectedSucursal] = useState<number | null>(null)
  
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  // Paso 1: Validar credenciales
  const handleCredentialsSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError('')
    setLoading(true)

    try {
      const response = await authService.loginInitial(credentials)
      setLoginData(response)
      
      // Si solo tiene 1 empresa y 1 sucursal, auto-completar login
      if (response.empresasDisponibles.length === 1 && 
          response.empresasDisponibles[0].sucursales.length === 1) {
        const empresa = response.empresasDisponibles[0]
        const sucursal = empresa.sucursales[0]
        await completeLogin(response.idUsuario, empresa.idEmpresa, sucursal.idSucursal)
      } else {
        setStep('tenant')
      }
    } catch (err: any) {
      setError(err.response?.data?.mensaje || 'Usuario o contraseña incorrectos')
    } finally {
      setLoading(false)
    }
  }

  // Paso 2: Seleccionar empresa/sucursal y completar login
  const handleTenantSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!selectedEmpresa || !selectedSucursal || !loginData) {
      setError('Debe seleccionar una empresa y sucursal')
      return
    }

    await completeLogin(loginData.idUsuario, selectedEmpresa, selectedSucursal)
  }

  // Función auxiliar para completar el login
  const completeLogin = async (idUsuario: number, idEmpresa: number, idSucursal: number) => {
    setError('')
    setLoading(true)

    try {
      const response = await authService.loginComplete({
        idUsuario,
        idEmpresa,
        idSucursal,
      })
      login(response.usuario, response.token)
      navigate('/')
    } catch (err: any) {
      setError(err.response?.data?.mensaje || 'Error al completar el login')
      setStep('tenant') // Volver al paso de selección si falla
    } finally {
      setLoading(false)
    }
  }

  // Obtener sucursales de la empresa seleccionada
  const getAvailableSucursales = () => {
    if (!loginData || !selectedEmpresa) return []
    const empresa = loginData.empresasDisponibles.find(e => e.idEmpresa === selectedEmpresa)
    return empresa?.sucursales || []
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-primary-500 to-primary-700 flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-md p-8">
        <div className="text-center mb-8">
          <div className="inline-flex items-center justify-center w-16 h-16 bg-primary-100 rounded-full mb-4">
            <Store className="w-8 h-8 text-primary-600" />
          </div>
          <h1 className="text-3xl font-bold text-gray-900">SimpleResto</h1>
          <p className="text-gray-600 mt-2">Sistema de Gestión Gastronómica</p>
          {step === 'tenant' && loginData && (
            <p className="text-sm text-primary-600 mt-1 font-medium">
              Bienvenido, {loginData.nombreCompleto}
            </p>
          )}
        </div>

        {error && (
          <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-lg mb-4">
            {error}
          </div>
        )}

        {step === 'credentials' ? (
          <form onSubmit={handleCredentialsSubmit} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                CUIT del usuario
              </label>
              <input
                type="text"
                className="input-field"
                value={credentials.cuit}
                onChange={(e) => setCredentials({ ...credentials, cuit: e.target.value })}
                required
                autoFocus
                placeholder="Ingrese CUIT del usuario"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Usuario
              </label>
              <input
                type="text"
                className="input-field"
                value={credentials.nombreUsuario}
                onChange={(e) => setCredentials({ ...credentials, nombreUsuario: e.target.value })}
                required
                placeholder="Ingrese su usuario"
              />
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                Contraseña
              </label>
              <input
                type="password"
                className="input-field"
                value={credentials.password}
                onChange={(e) => setCredentials({ ...credentials, password: e.target.value })}
                required
                placeholder="Ingrese su contraseña"
              />
            </div>

            <button
              type="submit"
              disabled={loading}
              className="btn-primary w-full flex items-center justify-center gap-2"
            >
              {loading ? (
                <span>Validando...</span>
              ) : (
                <>
                  <span>Continuar</span>
                  <ChevronRight className="w-5 h-5" />
                </>
              )}
            </button>
          </form>
        ) : (
          <form onSubmit={handleTenantSubmit} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                <Building2 className="inline w-4 h-4 mr-1" />
                Empresa
              </label>
              <select
                className="input-field"
                value={selectedEmpresa || ''}
                onChange={(e) => {
                  setSelectedEmpresa(parseInt(e.target.value))
                  setSelectedSucursal(null)
                }}
                required
              >
                <option value="">Seleccione una empresa</option>
                {loginData?.empresasDisponibles.map((empresa) => (
                  <option key={empresa.idEmpresa} value={empresa.idEmpresa}>
                    {empresa.nombreEmpresa}
                  </option>
                ))}
              </select>
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-2">
                <Store className="inline w-4 h-4 mr-1" />
                Sucursal
              </label>
              <select
                className="input-field"
                value={selectedSucursal || ''}
                onChange={(e) => setSelectedSucursal(parseInt(e.target.value))}
                required
                disabled={!selectedEmpresa}
              >
                <option value="">Seleccione una sucursal</option>
                {getAvailableSucursales().map((sucursal) => (
                  <option key={sucursal.idSucursal} value={sucursal.idSucursal}>
                    {sucursal.nombreSucursal}
                  </option>
                ))}
              </select>
            </div>

            <div className="flex gap-3">
              <button
                type="button"
                onClick={() => {
                  setStep('credentials')
                  setLoginData(null)
                  setSelectedEmpresa(null)
                  setSelectedSucursal(null)
                  setError('')
                }}
                className="btn-secondary flex-1"
              >
                Volver
              </button>
              <button
                type="submit"
                disabled={loading || !selectedEmpresa || !selectedSucursal}
                className="btn-primary flex-1 flex items-center justify-center gap-2"
              >
                {loading ? (
                  <span>Ingresando...</span>
                ) : (
                  <>
                    <LogIn className="w-5 h-5" />
                    <span>Ingresar</span>
                  </>
                )}
              </button>
            </div>
          </form>
        )}

        <div className="mt-6 text-center text-sm text-gray-600">
          <p>SimpleResto v1.0 - Multi-tenant POS System</p>
        </div>
      </div>
    </div>
  )
}
