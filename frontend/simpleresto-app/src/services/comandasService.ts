import api from '../lib/axios'

export interface DetalleComanda {
  idDetalleComanda: number
  idProducto: number
  nombreProducto: string
  cantidad: number
  precio: number
  importe: number
  esNuevo?: boolean
}

export interface Comanda {
  idComanda: number
  numeroMesa: number
  fechaApertura: string
  nombreUsuarioApertura: string
  nombreCliente?: string
  cantidadPersonas: number
  observaciones?: string
  idEstado: number
  importeTotal: number
  detalles: DetalleComanda[]
}

export const comandasService = {
  /**
   * Abre una mesa (crea una comanda)
   */
  abrirMesa: async (data: {
    idMesa: number
    cantidadPersonas: number
    observaciones?: string
    idCliente?: number
  }): Promise<Comanda> => {
    const response = await api.post('/comandas/abrir-mesa', data)
    return response.data
  },

  /**
   * Obtiene una comanda con sus detalles
   */
  getById: async (idComanda: number): Promise<Comanda> => {
    const response = await api.get(`/comandas/${idComanda}`)
    return response.data
  },

  /**
   * Agrega un item a la comanda
   */
  agregarItem: async (data: {
    idComanda: number
    Items: Array<{
      IdProducto: number
      Cantidad: number
      Observaciones?: string
      EsNuevo?: boolean
    }>
  }): Promise<Comanda> => {
    const response = await api.post(`/comandas/${data.idComanda}/items`, data)
    return response.data
  },

  /**
   * Cancela una comanda (solo si está vacía)
   */
  cancelarComanda: async (idComanda: number): Promise<void> => {
    await api.delete(`/comandas/${idComanda}`)
  },
}
