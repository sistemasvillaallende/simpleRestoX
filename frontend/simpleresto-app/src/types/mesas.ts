// ==================== ENUMS ====================

export enum MesaEstado {
  Libre = 0,
  Ocupada = 1,
  EsperaFacturacion = 2,
  Deshabilitada = -1,
}

export enum MesaForma {
  Cuadrada = 0,
  Rectangular = 1,
  Redonda = 2,
}

export const MesaFormaLabels: Record<MesaForma, string> = {
  [MesaForma.Cuadrada]: 'Cuadrada',
  [MesaForma.Rectangular]: 'Rectangular',
  [MesaForma.Redonda]: 'Redonda',
}

// ==================== SALON ====================

export interface Salon {
  id: number
  nombre: string
  cantidadMesas: number
}

export interface SalonCreateRequest {
  nombre: string
}

export interface SalonUpdateRequest {
  nombre: string
}

// ==================== MESA CONFIG ====================

export interface MesaConfig {
  idMesa: number
  numeroMesa: number
  descripcionMesa: string
  idSalon: number
  nombreSalon?: string
  cantSillas: number
  forma: MesaForma
  posicion: number
  estado: number // 1=Activa, -1=Deshabilitada
}

export interface MesaCreateRequest {
  numeroMesa: number
  descripcionMesa: string
  idSalon: number
  cantSillas: number
  forma: MesaForma
  posicion: number
}

export interface MesaUpdateRequest {
  numeroMesa: number
  descripcionMesa: string
  cantSillas: number
  forma: MesaForma
}

export interface MesaUpdatePosicionRequest {
  nuevaPosicion: number
}

export interface ValidarDisponibilidadRequest {
  numeroMesa: number
  idSalon: number
}

export interface ValidarDisponibilidadResponse {
  disponible: boolean
}

// ==================== MESA OPERATIVA ====================

export interface Mesa {
  idMesa: number
  numeroMesa: number
  descripcionMesa?: string
  idSalon: number
  nombreSalon?: string
  cantidadPersonas: number
  idEstado: MesaEstado
  nombreEstado?: string
  idComanda?: number
  idVenta?: number
  idUsuario?: number
  nombreUsuario?: string
  fechaApertura?: string
  importeTotal?: number
  posicion: number
  forma: MesaForma
}

export interface ActualizarEstadoMesaRequest {
  estado: MesaEstado
  idComanda?: number
}

export interface CambioMesaRequest {
  idComanda: number
  idMesaLiberar: number
  idMesaOcupar: number
}

// ==================== HELPERS ====================

export interface PosicionGridHelper {
  fila: number
  columna: number
  posicion: number
}

export const calcularPosicion = (fila: number, columna: number): number => {
  return parseInt(`${fila}${columna}`)
}

export const extraerFilaColumna = (posicion: number): PosicionGridHelper => {
  const posStr = posicion.toString().padStart(2, '0')
  const fila = parseInt(posStr[0])
  const columna = parseInt(posStr[1])
  return { fila, columna, posicion }
}

export const getMesaColor = (forma: MesaForma, estado: number): string => {
  if (estado === -1) return 'bg-gray-400 text-gray-700' // Deshabilitada
  
  switch (forma) {
    case MesaForma.Cuadrada:
      return 'bg-green-100 text-green-800 border-green-300'
    case MesaForma.Rectangular:
      return 'bg-blue-100 text-blue-800 border-blue-300'
    case MesaForma.Redonda:
      return 'bg-yellow-100 text-yellow-800 border-yellow-300'
    default:
      return 'bg-gray-100 text-gray-800 border-gray-300'
  }
}

export const getMesaEstadoColor = (estado: MesaEstado): string => {
  switch (estado) {
    case MesaEstado.Libre:
      return 'bg-green-500 text-white'
    case MesaEstado.Ocupada:
      return 'bg-red-500 text-white'
    case MesaEstado.EsperaFacturacion:
      return 'bg-yellow-500 text-white'
    case MesaEstado.Deshabilitada:
      return 'bg-gray-500 text-white'
    default:
      return 'bg-gray-300 text-gray-800'
  }
}

export const getMesaEstadoLabel = (estado: MesaEstado): string => {
  switch (estado) {
    case MesaEstado.Libre:
      return 'Libre'
    case MesaEstado.Ocupada:
      return 'Ocupada'
    case MesaEstado.EsperaFacturacion:
      return 'Espera Facturación'
    case MesaEstado.Deshabilitada:
      return 'Deshabilitada'
    default:
      return 'Desconocido'
  }
}
