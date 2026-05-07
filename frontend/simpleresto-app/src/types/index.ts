export * from './mesas'

// Tipos para ventas enviados al backend
export interface VentaDTO {
  IdVenta?: number
  FechaVenta?: string
  IdCamarero?: number
  IdCliente?: number
  IdMesa?: number
  ImporteTotal?: number
  IdComanda?: number
}

export interface DetalleVentaDTO {
  IdProducto: number
  Cantidad: number
  Importe: number
  Observaciones?: string
}

// ==================== COBRANZA ====================

export interface MedioPago {
  id: number
  nombre: string
  requiereCupon: boolean
  porDefecto: boolean
}

export interface PlanPago {
  id: number
  nombre: string
  cantidadCuotas: number
  porcentajeInteres: number
}

export interface PagoCobranza {
  idMedioPago: number
  nombreMedioPago: string
  idPlanPago: number
  nombrePlanPago: string
  monto: number
  nroCupon?: string
}

export interface DescuentoCobranza {
  /** 1 = Monto fijo, 2 = Porcentaje */
  opcion: number
  /** 1 = Invitacion, 2 = Empleados, 3 = Propietarios, 4 = Cupon, 5 = Promocion */
  tipo: number
  valor: number
  observaciones?: string
}

export interface DetalleVentaCobranza {
  idProducto: number
  nombreProducto: string
  cantidad: number
  importe: number
  subtotal: number
}

export interface VentaCobranza {
  idVenta: number
  numeroMesa: number
  descripcionMesa: string
  nombreSalon: string
  fechaVenta: string
  importeTotal: number
  pagado: boolean
  nombreUsuario: string
  detalles: DetalleVentaCobranza[]
}

// ==================== SEGURIDAD / USUARIOS ====================

export interface RolSistema {
  idRol: number
  codigo: string
  nombre: string
  descripcion?: string
  esGlobal: boolean
  activo: boolean
}

export interface UsuarioGestion {
  idUsuario: number
  usuario: string
  apellido: string
  nombre: string
  email?: string
  telefono?: string
  cuit?: string
  idEmpresa: number
  nombreEmpresa?: string
  idSucursal: number
  nombreSucursal?: string
  activo: boolean
  rolCodigo: string
  rolNombre: string
}

export interface UpsertUsuarioGestionRequest {
  idUsuario?: number
  idEmpresa: number
  idSucursal: number
  usuario: string
  cuit?: string
  apellido: string
  nombre: string
  email?: string
  telefono?: string
  rolCodigo: string
  activo: boolean
}

export interface EmpresaGestion {
  idEmpresa: number
  cuit: string
  razonSocial: string
  nombreFantasia: string
  direccion?: string
  localidad?: string
  provincia?: string
  ingBrutos?: string
  inicioActividades?: string
  condicionIva?: string
  impresora?: string
  activo: boolean
  fechaAlta?: string
  fechaBaja?: string
}

export interface UpsertEmpresaRequest {
  cuit: string
  razonSocial: string
  nombreFantasia: string
  direccion?: string
  localidad?: string
  provincia?: string
  ingBrutos?: string
  inicioActividades?: string
  condicionIva?: string
  impresora?: string
  activo: boolean
}

export interface SucursalGestion {
  idSucursal: number
  idEmpresa: number
  nombreEmpresa?: string
  nombre: string
  direccion?: string
  localidad?: string
  provincia?: string
  telefono?: string
  cuit?: string
  activo: boolean
  fechaAlta?: string
  fechaBaja?: string
}

export interface UpsertSucursalRequest {
  idEmpresa: number
  nombre: string
  direccion?: string
  localidad?: string
  provincia?: string
  telefono?: string
  cuit?: string
  activo: boolean
}

export interface UpsertRolSistemaRequest {
  codigo: string
  nombre: string
  descripcion?: string
  esGlobal: boolean
  activo: boolean
}

// ==================== PRODUCTOS GESTIÓN ====================

export interface ProductoGestion {
  idProducto: number
  codigo: string
  nombre: string
  descripcion?: string
  idCategoria: number
  nombreCategoria?: string
  tipoProducto: number
  precio: number
  costo?: number
  idProveedor?: number
  nombreProveedor?: string
  idUnidadMedida?: number
  nombreUnidadMedida?: string
  gestionaStock: boolean
  stockActual?: number
  stockMinimo?: number
  activo: boolean
}

export interface UpsertProductoRequest {
  idProducto?: number
  nombre: string
  codigo?: string
  descripcion?: string
  idCategoria: number
  tipoProducto: number
  precio: number
  costo?: number
  idProveedor?: number
  idUnidadMedida?: number
  gestionaStock: boolean
  stockMinimo?: number
  activo: boolean
}

// ==================== CATEGORIAS GESTIÓN ====================

export interface CategoriaGestion {
  idCategoria: number
  nombre: string
  descripcion?: string
  esSubcategoria: boolean
  idCategoriaPadre?: number
  nombrePadre?: string
  orden: number
  activo: boolean
  cantidadProductos: number
}

export interface UpsertCategoriaRequest {
  nombre: string
  descripcion?: string
  esSubcategoria: boolean
  idCategoriaPadre?: number
  orden: number
  activo: boolean
}

// ==================== PROVEEDORES ====================

export interface ProveedorGestion {
  idProveedor: number
  razonSocial: string
  nombreFantasia?: string
  cuit?: string
  email?: string
  telefono?: string
  localidad?: string
  activo: boolean
}

export interface UpsertProveedorRequest {
  razonSocial: string
  nombreFantasia?: string
  cuit?: string
  email?: string
  telefono?: string
  localidad?: string
  activo: boolean
}

// ==================== UNIDADES MEDIDA ====================

export interface UnidadMedida {
  idUnidadMedida: number
  nombre: string
  abreviatura: string
  activo: boolean
}
