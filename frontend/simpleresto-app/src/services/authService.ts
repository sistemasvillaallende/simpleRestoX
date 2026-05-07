import api from '../lib/axios'

export interface LoginInitialRequest {
  cuit: string
  nombreUsuario: string
  password: string
}

export interface SucursalInfo {
  idSucursal: number
  nombreSucursal: string
}

export interface EmpresaSucursalInfo {
  idEmpresa: number
  nombreEmpresa: string
  sucursales: SucursalInfo[]
}

export interface LoginInitialResponse {
  idUsuario: number
  nombreUsuario: string
  nombreCompleto: string
  cuit?: string
  empresasDisponibles: EmpresaSucursalInfo[]
}

export interface LoginCompleteRequest {
  idUsuario: number
  idEmpresa: number
  idSucursal: number
}

type BackendLoginResponse = {
  token: string
  usuario: string
  nombreCompleto: string
  cuit?: string
  idEmpresa: number
  nombreEmpresa: string
  idSucursal: number
  nombreSucursal: string
  rol: number
  expiresAt: string
}

export interface LoginResponse {
  usuario: {
    idUsuario: number
    nombreUsuario: string
    nombreCompleto: string
    cuit?: string
    idEmpresa: number
    nombreEmpresa: string
    idSucursal: number
    nombreSucursal: string
    idPerfil: number
    activo: boolean
  }
  token: string
  expiracion: string
}

function mapLoginResponse(data: BackendLoginResponse, idUsuario: number): LoginResponse {
  return {
    token: data.token,
    expiracion: data.expiresAt,
    usuario: {
      idUsuario,
      nombreUsuario: data.usuario,
      nombreCompleto: data.nombreCompleto,
      cuit: data.cuit,
      idEmpresa: data.idEmpresa,
      nombreEmpresa: data.nombreEmpresa,
      idSucursal: data.idSucursal,
      nombreSucursal: data.nombreSucursal,
      idPerfil: data.rol,
      activo: true
    }
  }
}

export const authService = {
  loginInitial: async (data: LoginInitialRequest): Promise<LoginInitialResponse> => {
    const response = await api.post('/auth/login-initial', data)
    return response.data
  },

  loginComplete: async (data: LoginCompleteRequest): Promise<LoginResponse> => {
    const response = await api.post('/auth/login-complete', data)
    return mapLoginResponse(response.data as BackendLoginResponse, data.idUsuario)
  },

  validateToken: async (): Promise<boolean> => {
    try {
      await api.get('/auth/verify')
      return true
    } catch {
      return false
    }
  },
}
