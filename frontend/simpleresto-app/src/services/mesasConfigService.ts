import api from '../lib/axios'
import type {
  MesaConfig,
  MesaCreateRequest,
  MesaUpdateRequest,
  MesaUpdatePosicionRequest,
  ValidarDisponibilidadRequest,
  ValidarDisponibilidadResponse,
} from '../types/mesas'

export const mesasConfigService = {
  /**
   * Obtiene todas las mesas de un salón (para configuración)
   */
  getBySalon: async (idSalon: number): Promise<MesaConfig[]> => {
    const response = await api.get(`/mesasconfig/mesas/salon/${idSalon}`)
    return response.data
  },

  /**
   * Obtiene una mesa por ID
   */
  getById: async (idMesa: number): Promise<MesaConfig> => {
    const response = await api.get(`/mesasconfig/mesas/${idMesa}`)
    return response.data
  },

  /**
   * Valida disponibilidad de número de mesa
   */
  validarDisponibilidad: async (
    data: ValidarDisponibilidadRequest
  ): Promise<ValidarDisponibilidadResponse> => {
    const response = await api.post('/mesasconfig/mesas/validar-disponibilidad', data)
    return response.data
  },

  /**
   * Crea una nueva mesa
   */
  create: async (data: MesaCreateRequest): Promise<{ idMesa: number; mensaje: string }> => {
    const response = await api.post('/mesasconfig/mesas', data)
    return response.data
  },

  /**
   * Actualiza una mesa
   */
  update: async (
    idMesa: number,
    data: MesaUpdateRequest
  ): Promise<{ mensaje: string }> => {
    const response = await api.put(`/mesasconfig/mesas/${idMesa}`, data)
    return response.data
  },

  /**
   * Actualiza la posición de una mesa (drag & drop)
   */
  updatePosicion: async (
    idMesa: number,
    data: MesaUpdatePosicionRequest
  ): Promise<{ mensaje: string }> => {
    const response = await api.patch(`/mesasconfig/mesas/${idMesa}/posicion`, data)
    return response.data
  },

  /**
   * Elimina una mesa
   */
  delete: async (idMesa: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/mesasconfig/mesas/${idMesa}`)
    return response.data
  },

  /**
   * Deshabilita una mesa (estado = -1)
   */
  ocultar: async (idMesa: number): Promise<{ mensaje: string }> => {
    const response = await api.patch(`/mesasconfig/mesas/${idMesa}/ocultar`)
    return response.data
  },
}
