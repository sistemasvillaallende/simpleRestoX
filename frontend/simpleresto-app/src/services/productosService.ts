import api from '../lib/axios'
import type { ProductoGestion, UnidadMedida, UpsertProductoRequest } from '../types'

// Tipo simplificado para TomarPedidoModal (compatibilidad)
export interface Producto {
  idProducto: number
  codigo: string
  nombre: string
  descripcion?: string
  idCategoria?: number
  nombreCategoria?: string
  precio: number
  controlaStock: boolean
  stock?: number
  activo: boolean
}

export interface FiltrosProductos {
  categoriaId?: number
  tipo?: number
  activo?: boolean
  search?: string
}

export const productosService = {
  /** Productos activos para TomarPedidoModal */
  getAll: async (): Promise<Producto[]> => {
    const response = await api.get('/productos')
    return response.data
  },

  /** Lista de gestión con filtros */
  getGestion: async (filtros?: FiltrosProductos): Promise<ProductoGestion[]> => {
    const response = await api.get('/productos', {
      params: { gestion: true, ...filtros }
    })
    return response.data
  },

  getById: async (id: number): Promise<ProductoGestion> => {
    const response = await api.get(`/productos/${id}`)
    return response.data
  },

  crear: async (payload: UpsertProductoRequest): Promise<{ idProducto: number; mensaje: string }> => {
    const response = await api.post('/productos', payload)
    return response.data
  },

  actualizar: async (id: number, payload: UpsertProductoRequest): Promise<{ idProducto: number; mensaje: string }> => {
    const response = await api.put(`/productos/${id}`, payload)
    return response.data
  },

  baja: async (id: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/productos/${id}`)
    return response.data
  },

  getUnidadesMedida: async (): Promise<UnidadMedida[]> => {
    const response = await api.get('/productos/unidades-medida')
    return response.data
  },
}
