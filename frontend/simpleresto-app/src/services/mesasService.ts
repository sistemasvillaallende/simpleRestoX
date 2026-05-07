import api from '../lib/axios'
import type {
  Mesa,
  ActualizarEstadoMesaRequest,
  CambioMesaRequest,
} from '../types/mesas'

export const mesasService = {
  /**
   * Obtiene todas las mesas de un salón
   */
  getBySalon: async (idSalon: number): Promise<Mesa[]> => {
    const response = await api.get(`/mesas/salon/${idSalon}`)
    return response.data
  },

  /**
   * Obtiene mesas libres de un salón
   */
  getLibres: async (idSalon: number): Promise<Mesa[]> => {
    const response = await api.get(`/mesas/libres/salon/${idSalon}`)
    return response.data
  },

  /**
   * Obtiene todas las mesas ocupadas
   */
  getOcupadas: async (): Promise<Mesa[]> => {
    const response = await api.get('/mesas/ocupadas')
    return response.data
  },

  /**
   * Obtiene mesas en espera de facturación
   */
  getEsperaFacturacion: async (): Promise<Mesa[]> => {
    const response = await api.get('/mesas/espera-facturacion')
    return response.data
  },

  /**
   * Obtiene una mesa por ID
   */
  getById: async (idMesa: number): Promise<Mesa> => {
    const response = await api.get(`/mesas/${idMesa}`)
    return response.data
  },

  /**
   * Actualiza el estado de una mesa
   */
  actualizarEstado: async (
    idMesa: number,
    data: ActualizarEstadoMesaRequest
  ): Promise<{ mensaje: string }> => {
    const response = await api.patch(`/mesas/${idMesa}/estado`, data)
    return response.data
  },

  /**
   * Cambio de mesa (libera una y ocupa otra)
   */
  cambioMesa: async (data: CambioMesaRequest): Promise<{ mensaje: string }> => {
    const response = await api.post('/mesas/cambio-mesa', data)
    return response.data
  },

  /**
   * Cerrar mesa (pasar a estado "espera facturación")
   */
  cerrarMesa: async (idMesa: number): Promise<{ mensaje: string }> => {
    const response = await api.patch(`/mesas/${idMesa}/estado`, {
      estado: 2 // MesaEstado.EsperaFacturacion
    })
    return response.data
  },
}
