import api from '../lib/axios'
import type { CategoriaGestion, UpsertCategoriaRequest } from '../types'

// Tipo simplificado para TomarPedidoModal (árbol con subcategorías)
export interface Categoria {
  idCategoria: number
  nombre: string
  esCategoriaPrincipal: boolean
  idCategoriaPadre: number | null
  cantidadProductos: number
  subcategorias?: Categoria[]
}

export const categoriasService = {
  /** Lista plana para gestión */
  getAll: async (incluirInactivas = false): Promise<CategoriaGestion[]> => {
    const response = await api.get('/categorias', { params: { incluirInactivas } })
    return response.data
  },

  /** Árbol de categorías activas (para selector en TomarPedidoModal) */
  getArbol: async (): Promise<Categoria[]> => {
    const response = await api.get('/categorias/arbol')
    return response.data
  },

  crear: async (payload: UpsertCategoriaRequest): Promise<{ idCategoria: number; mensaje: string }> => {
    const response = await api.post('/categorias', payload)
    return response.data
  },

  actualizar: async (id: number, payload: UpsertCategoriaRequest): Promise<{ idCategoria: number; mensaje: string }> => {
    const response = await api.put(`/categorias/${id}`, payload)
    return response.data
  },

  baja: async (id: number): Promise<{ mensaje: string }> => {
    const response = await api.delete(`/categorias/${id}`)
    return response.data
  },
}
