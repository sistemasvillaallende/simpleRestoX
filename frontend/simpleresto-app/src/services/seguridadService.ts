import api from '../lib/axios'
import type {
  EmpresaGestion,
  RolSistema,
  SucursalGestion,
  UpsertEmpresaRequest,
  UpsertRolSistemaRequest,
  UpsertSucursalRequest,
  UpsertUsuarioGestionRequest,
  UsuarioGestion
} from '../types'

export const seguridadService = {
  getRoles: async (incluirInactivos = false): Promise<RolSistema[]> => {
    const response = await api.get('/seguridad/roles', { params: { incluirInactivos } })
    return response.data
  },

  crearRol: async (payload: UpsertRolSistemaRequest): Promise<{ idRol: number; mensaje: string }> => {
    const response = await api.post('/seguridad/roles', payload)
    return response.data
  },

  actualizarRol: async (
    idRol: number,
    payload: UpsertRolSistemaRequest
  ): Promise<{ idRol: number; mensaje: string }> => {
    const response = await api.put(`/seguridad/roles/${idRol}`, payload)
    return response.data
  },

  bajaRol: async (idRol: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/seguridad/roles/${idRol}`)
    return response.data
  },

  getEmpresas: async (incluirInactivas = false): Promise<EmpresaGestion[]> => {
    const response = await api.get('/seguridad/empresas', { params: { incluirInactivas } })
    return response.data
  },

  crearEmpresa: async (payload: UpsertEmpresaRequest): Promise<{ idEmpresa: number; mensaje: string }> => {
    const response = await api.post('/seguridad/empresas', payload)
    return response.data
  },

  actualizarEmpresa: async (
    idEmpresa: number,
    payload: UpsertEmpresaRequest
  ): Promise<{ idEmpresa: number; mensaje: string }> => {
    const response = await api.put(`/seguridad/empresas/${idEmpresa}`, payload)
    return response.data
  },

  bajaEmpresa: async (idEmpresa: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/seguridad/empresas/${idEmpresa}`)
    return response.data
  },

  getSucursales: async (incluirInactivas = false): Promise<SucursalGestion[]> => {
    const response = await api.get('/seguridad/sucursales', { params: { incluirInactivas } })
    return response.data
  },

  crearSucursal: async (payload: UpsertSucursalRequest): Promise<{ idSucursal: number; mensaje: string }> => {
    const response = await api.post('/seguridad/sucursales', payload)
    return response.data
  },

  actualizarSucursal: async (
    idSucursal: number,
    payload: UpsertSucursalRequest
  ): Promise<{ idSucursal: number; mensaje: string }> => {
    const response = await api.put(`/seguridad/sucursales/${idSucursal}`, payload)
    return response.data
  },

  bajaSucursal: async (idSucursal: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/seguridad/sucursales/${idSucursal}`)
    return response.data
  },

  getUsuarios: async (idSucursal?: number, incluirInactivos = false): Promise<UsuarioGestion[]> => {
    const response = await api.get('/seguridad/usuarios', {
      params: { idSucursal, incluirInactivos }
    })
    return response.data
  },

  crearUsuario: async (payload: UpsertUsuarioGestionRequest): Promise<{ idUsuario: number; mensaje: string }> => {
    const response = await api.post('/seguridad/usuarios', payload)
    return response.data
  },

  actualizarUsuario: async (
    idUsuario: number,
    payload: UpsertUsuarioGestionRequest
  ): Promise<{ idUsuario: number; mensaje: string }> => {
    const response = await api.put(`/seguridad/usuarios/${idUsuario}`, payload)
    return response.data
  },

  bajaUsuario: async (idUsuario: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/seguridad/usuarios/${idUsuario}`)
    return response.data
  },

  resetPassword: async (
    idUsuario: number,
    nuevaPassword: string,
    forzarCambio = true
  ): Promise<{ mensaje: string }> => {
    const response = await api.post(`/seguridad/usuarios/${idUsuario}/reset-password`, {
      nuevaPassword,
      forzarCambio
    })
    return response.data
  }
}
