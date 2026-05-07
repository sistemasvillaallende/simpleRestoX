import api from '../lib/axios'
import type { VentaDTO, DetalleVentaDTO, VentaCobranza, PagoCobranza, DescuentoCobranza } from '../types'

export const ventasService = {
  cerrarMesa: async (data: {
    idMesa: number
    idComanda: number
    venta: VentaDTO
    detalles: DetalleVentaDTO[]
  }): Promise<{ idVenta: number }> => {
    const response = await api.post('/ventas/cerrar-mesa', data)
    return response.data
  },

  getPendientesPago: async (): Promise<VentaCobranza[]> => {
    const response = await api.get('/ventas/pendientes-pago')
    return response.data
  },

  getById: async (idVenta: number): Promise<VentaCobranza> => {
    const response = await api.get(`/ventas/${idVenta}`)
    return response.data
  },

  cobrar: async (
    idVenta: number,
    pagos: PagoCobranza[],
    descuento?: DescuentoCobranza
  ): Promise<void> => {
    await api.post(`/ventas/${idVenta}/cobrar`, { pagos, descuento: descuento ?? null })
  },
  createLote: async (idVenta: number, payload?: { IdEmpresa?: number; IdSucursal?: number }) => {
    const response = await api.post(`/ventas/${idVenta}/crear-lote`, payload ?? {})
    return response.data
  },

  getPrecuenta: async (idVenta: number): Promise<{
    idVenta: number
    mesa: string
    fecha: string
    importeTotal: number
    empresa: { nombre: string; cuit: string; direccion: string; localidad: string; telefono: string }
    sucursal: { nombre: string; direccion: string; telefono: string }
    detalles: { nombreProducto: string; cantidad: number; importe: number }[]
  }> => {
    const response = await api.get(`/ventas/${idVenta}/precuenta`)
    return response.data
  },
}