import api from '../lib/axios'
import type {
  Salon,
  SalonCreateRequest,
  SalonUpdateRequest,
} from '../types/mesas'

export const salonesService = {
  /**
   * Obtiene todos los salones
   */
  getAll: async (): Promise<Salon[]> => {
    const response = await api.get('/mesasconfig/salones')
    return response.data
  },

  /**
   * Obtiene un salón por ID
   */
  getById: async (id: number): Promise<Salon> => {
    const response = await api.get(`/mesasconfig/salones/${id}`)
    return response.data
  },

  /**
   * Crea un nuevo salón
   */
  create: async (data: SalonCreateRequest): Promise<{ idSalon: number; mensaje: string }> => {
    const response = await api.post('/mesasconfig/salones', data)
    return response.data
  },

  /**
   * Actualiza un salón
   */
  update: async (id: number, data: SalonUpdateRequest): Promise<{ mensaje: string }> => {
    const response = await api.put(`/mesasconfig/salones/${id}`, data)
    return response.data
  },

  /**
   * Elimina un salón (y todas sus mesas)
   */
  delete: async (id: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/mesasconfig/salones/${id}`)
    return response.data
  },
}
