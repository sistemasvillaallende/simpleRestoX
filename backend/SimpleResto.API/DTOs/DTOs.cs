namespace SimpleResto.API.DTOs;

// ==================== AUTH DTOs ====================
public class EmpresaLoginDTO
{
    public int IdEmpresa { get; set; }
    public string NombreFantasia { get; set; } = string.Empty;
    public string? Logo { get; set; }
}

// NUEVO: Login en 2 pasos
public class LoginInitialRequest
{
    public string Cuit { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginCompleteRequest
{
    public int IdUsuario { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
}

// Login legacy (mantener compatibilidad)
public class LoginRequest
{
    public int IdEmpresa { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Cuit { get; set; } = string.Empty;
    public int IdEmpresa { get; set; }
    public string NombreEmpresa { get; set; } = string.Empty;
    public int IdSucursal { get; set; }
    public string NombreSucursal { get; set; } = string.Empty;
    public int Rol { get; set; }
    public DateTime ExpiresAt { get; set; }
}

// ==================== MESA DTOs ====================
public class MesaDTO
{
    public int IdMesa { get; set; }
    public int NumeroMesa { get; set; }
    public string? DescripcionMesa { get; set; } // Descripción visible: "A1", "VIP1", etc.
    public int IdSalon { get; set; }
    public string? NombreSalon { get; set; }
    public int CantidadPersonas { get; set; }
    public int IdEstado { get; set; }
    public string? NombreEstado { get; set; }
    public int? IdComanda { get; set; }
    public int? IdVenta { get; set; }
    public int? IdUsuario { get; set; }
    public string? NombreUsuario { get; set; }
    public DateTime? FechaApertura { get; set; }
    public decimal? ImporteTotal { get; set; }
    public int Posicion { get; set; }
    public int Forma { get; set; }
}

// ==================== COMANDA DTOs ====================
public class ComandaDTO
{
    public int IdComanda { get; set; }
    public int NumeroMesa { get; set; }
    public DateTime FechaApertura { get; set; }
    public string NombreUsuarioApertura { get; set; } = string.Empty;
    public string? NombreCliente { get; set; }
    public int CantidadPersonas { get; set; }
    public string? Observaciones { get; set; }
    public int IdEstado { get; set; }
    public decimal ImporteTotal { get; set; }
    public List<DetalleComandaDTO> Detalles { get; set; } = new();
}

public class DetalleComandaDTO
{
    public int IdDetalleComanda { get; set; }
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Importe { get; set; }
    public string? Observaciones { get; set; }
    public DateTime FechaHora { get; set; }
    public bool EsNuevo { get; set; } = false;
}

public class AbrirMesaRequest
{
    public int IdMesa { get; set; }
    public int? IdCliente { get; set; }
    public int CantidadPersonas { get; set; }
    public string? Observaciones { get; set; }
}

public class AgregarItemComandaRequest
{
    public int IdComanda { get; set; }
    public List<ItemCarritoDTO> Items { get; set; } = new();

public class ItemCarritoDTO
{
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public string? Observaciones { get; set; }
    public bool EsNuevo { get; set; } = false;
}
}

// ==================== PRODUCTO DTOs ====================
public class ProductoDTO
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? IdCategoria { get; set; }
    public string? NombreCategoria { get; set; }
    public decimal Precio { get; set; }
    public bool ControlaStock { get; set; }
    public int? Stock { get; set; }
    public bool Activo { get; set; }
}

// ==================== MESAS CONFIG DTOs ====================
public class MesaConfigDTO
{
    public int IdMesa { get; set; }
    public int NumeroMesa { get; set; }
    public string DescripcionMesa { get; set; } = string.Empty; // "A1", "VIP1", etc.
    public int IdSalon { get; set; }
    public string? NombreSalon { get; set; }
    public int CantSillas { get; set; }
    public int Forma { get; set; } // 0: Cuadrada, 1: Rectangular, 2: Redonda
    public int Posicion { get; set; }
    public int Estado { get; set; } // 1: Activa, -1: Deshabilitada
}

public class SalonDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CantidadMesas { get; set; }
}

public class MesaCreateRequest
{
    public int NumeroMesa { get; set; }
    public string DescripcionMesa { get; set; } = string.Empty; // "A1", "VIP1", etc.
    public int IdSalon { get; set; }
    public int CantSillas { get; set; }
    public int Forma { get; set; }
    public int Posicion { get; set; }
}

public class MesaUpdateRequest
{
    public int IdMesa { get; set; }
    public int NumeroMesa { get; set; }
    public string DescripcionMesa { get; set; } = string.Empty; // "A1", "VIP1", etc.
    public int CantSillas { get; set; }
    public int Forma { get; set; }
}

public class MesaUpdatePosicionRequest
{
    public int NuevaPosicion { get; set; }
}

public class SalonCreateRequest
{
    public string Nombre { get; set; } = string.Empty;
}

public class SalonUpdateRequest
{
    public string Nombre { get; set; } = string.Empty;
}


public class VentaDTO
{
    public int IdVenta { get; set; }
    public DateTime FechaVenta { get; set; }
    public int IdCamarero { get; set; }
    public int IdCliente { get; set; }
    public int IdMesa { get; set; }
    public decimal ImporteTotal { get; set; }
    public int IdComanda { get; set; }
    // Otros campos relevantes

}

public class DetalleVentaDTO
{
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal Importe { get; set; }
    public string? Observaciones { get; set; }
    // Otros campos relevantes
}

// ==================== COBRANZA DTOs ====================

public class MedioPagoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool RequiereCupon { get; set; }
    public bool PorDefecto { get; set; }
}

public class PlanPagoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CantidadCuotas { get; set; }
    public decimal PorcentajeInteres { get; set; }
}

public class PagoCobranzaDTO
{
    public int IdMedioPago { get; set; }
    public string NombreMedioPago { get; set; } = string.Empty;
    public int IdPlanPago { get; set; }
    public string NombrePlanPago { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string? NroCupon { get; set; }
}

public class DescuentoCobranzaDTO
{
    /// <summary>1 = Monto fijo, 2 = Porcentaje</summary>
    public int Opcion { get; set; }
    /// <summary>1 = Invitacion, 2 = Empleados, 3 = Propietarios, 4 = Cupon, 5 = Promocion</summary>
    public int Tipo { get; set; }
    public decimal Valor { get; set; }
    public string? Observaciones { get; set; }
}

public class CobrarVentaRequest
{
    public List<PagoCobranzaDTO> Pagos { get; set; } = new();
    public DescuentoCobranzaDTO? Descuento { get; set; }
}

public class VentaCobranzaResponse
{
    public int IdVenta { get; set; }
    public int NumeroMesa { get; set; }
    public string DescripcionMesa { get; set; } = string.Empty;
    public string NombreSalon { get; set; } = string.Empty;
    public DateTime FechaVenta { get; set; }
    public decimal ImporteTotal { get; set; }
    public bool Pagado { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public List<DetalleVentaCobranzaDTO> Detalles { get; set; } = new();
}

public class DetalleVentaCobranzaDTO
{
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal Importe { get; set; }
    public decimal Subtotal => Cantidad * Importe;
}

// ==================== PRODUCTOS GESTIÓN DTOs ====================

public class ProductoGestionDTO
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int IdCategoria { get; set; }
    public string? NombreCategoria { get; set; }
    public int TipoProducto { get; set; }
    public decimal Precio { get; set; }
    public decimal? Costo { get; set; }
    public int? IdProveedor { get; set; }
    public string? NombreProveedor { get; set; }
    public int? IdUnidadMedida { get; set; }
    public string? NombreUnidadMedida { get; set; }
    public bool GestionaStock { get; set; }
    public decimal? StockActual { get; set; }
    public decimal? StockMinimo { get; set; }
    public bool Activo { get; set; }
}

public class UpsertProductoRequest
{
    public int? IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Codigo { get; set; }
    public string? Descripcion { get; set; }
    public int IdCategoria { get; set; }
    public int TipoProducto { get; set; } = 1;
    public decimal Precio { get; set; }
    public decimal? Costo { get; set; }
    public int? IdProveedor { get; set; }
    public int? IdUnidadMedida { get; set; }
    public bool GestionaStock { get; set; }
    public decimal? StockMinimo { get; set; }
    public bool Activo { get; set; } = true;
}

// ==================== CATEGORIAS GESTIÓN DTOs ====================

public class CategoriaGestionDTO
{
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsSubcategoria { get; set; }
    public int? IdCategoriaPadre { get; set; }
    public string? NombrePadre { get; set; }
    public int Orden { get; set; }
    public bool Activo { get; set; }
    public int CantidadProductos { get; set; }
}

public class UpsertCategoriaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsSubcategoria { get; set; }
    public int? IdCategoriaPadre { get; set; }
    public int Orden { get; set; }
    public bool Activo { get; set; } = true;
}

// ==================== PROVEEDORES DTOs ====================

public class ProveedorDTO
{
    public int IdProveedor { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreFantasia { get; set; }
    public string? CUIT { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Localidad { get; set; }
    public bool Activo { get; set; }
}

public class UpsertProveedorRequest
{
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreFantasia { get; set; }
    public string? CUIT { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Localidad { get; set; }
    public bool Activo { get; set; } = true;
}

// ==================== UNIDADES MEDIDA DTOs ====================

public class UnidadMedidaDTO
{
    public int IdUnidadMedida { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Abreviatura { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
