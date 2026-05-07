import api from '../lib/axios'
import type { MedioPago, PlanPago } from '../types'

export const mediosPagoService = {
  getMediosPago: async (): Promise<MedioPago[]> => {
    const response = await api.get('/medios-pago')
    return response.data
  },

  getPlanesPago: async (): Promise<PlanPago[]> => {
    const response = await api.get('/medios-pago/planes')
    return response.data
  },
}
