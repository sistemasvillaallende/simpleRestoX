import api from '../lib/axios'
import type { ProveedorGestion, UpsertProveedorRequest } from '../types'

export const proveedoresService = {
  getAll: async (incluirInactivos = false): Promise<ProveedorGestion[]> => {
    const response = await api.get('/proveedores', { params: { incluirInactivos } })
    return response.data
  },

  crear: async (payload: UpsertProveedorRequest): Promise<{ idProveedor: number; mensaje: string }> => {
    const response = await api.post('/proveedores', payload)
    return response.data
  },

  actualizar: async (id: number, payload: UpsertProveedorRequest): Promise<{ idProveedor: number; mensaje: string }> => {
    const response = await api.put(`/proveedores/${id}`, payload)
    return response.data
  },

  baja: async (id: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/proveedores/${id}`)
    return response.data
  },
}
