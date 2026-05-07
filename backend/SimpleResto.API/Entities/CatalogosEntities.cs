namespace SimpleResto.API.Entities;

// ============================================
// ENTIDADES DE CATÁLOGOS Y REFERENCIAS
// ============================================

public class Pais
{
    public int Id { get; set; }
    public int Code { get; set; }
    public string Iso3166A1 { get; set; } = string.Empty;
    public string Iso3166A2 { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}

public class Provincia
{
    public int IdProvincia { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdPais { get; set; }
}

public class CondicionIva
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}

// ============================================
// ENTIDADES DE PERSONAL
// ============================================

public class Camarero
{
    public int IdCamarero { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TelefonoContacto { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
    public DateTime? FechaBaja { get; set; }
}

// ============================================
// ENTIDADES DE DESCUENTOS Y PROMOCIONES
// ============================================

public class Descuento
{
    public int IdDescuento { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public DateTime FechaDescuento { get; set; }
    public int IdComanda { get; set; }
    public int? IdVenta { get; set; }
    public short Opcion { get; set; } // 1=Monto, 2=Porcentaje
    public short Tipo { get; set; } // 1=Invitacion, 2=Empleados, 3=Propietarios, 4=Cupon, 5=Promocion
    public decimal Total { get; set; }
    public decimal PorcentajeDescuento { get; set; }
    public decimal MontoDescuento { get; set; }
    public decimal MontoFinal { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string? IdCupon { get; set; }
    public string? Observaciones { get; set; }
    
    // Navigation
    public string OpcionDescripcion => Opcion switch
    {
        1 => "Dto Monto",
        2 => "Dto Porcentaje",
        _ => "Desconocido"
    };
    
    public string TipoDescripcion => Tipo switch
    {
        1 => "Invitacion",
        2 => "Empleados",
        3 => "Propietarios",
        4 => "Cupon",
        5 => "Promocion",
        _ => "Desconocido"
    };
}

// ============================================
// ENTIDADES DE FACTURACIÓN AFIP
// ============================================

public class TipoComprobante
{
    public int IdTipoComprobante { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class LoteFactura
{
    public int IdLote { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public DateTime FechaLote { get; set; }
    public int CantidadComprobantes { get; set; }
    public decimal ImporteTotal { get; set; }
    public bool Procesado { get; set; }
    public DateTime? FechaProceso { get; set; }
    public string? Observaciones { get; set; }
}

// ============================================
// ENTIDADES DE IMPRESIÓN
// ============================================

public class Cocina
{
    public int IdCocina { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string IpImpresora { get; set; } = string.Empty;
    public int Puerto { get; set; }
    public bool Activo { get; set; }
}

// ============================================
// ENTIDADES DE TAGS
// ============================================

public class TagProducto
{
    public int IdTag { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class TagComanda
{
    public int IdTagComanda { get; set; }
    public int IdComanda { get; set; }
    public int IdTag { get; set; }
    public DateTime FechaAsignacion { get; set; }
    
    // Navigation
    public string NombreTag { get; set; } = string.Empty;
}

// ============================================
// ENTIDADES DE CONTABILIDAD
// ============================================

public class TipoCuenta
{
    public int IdTipoCuenta { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class PlanCuenta
{
    public int IdCuenta { get; set; }
    public int IdEmpresa { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int IdTipoCuenta { get; set; }
    public bool Imputable { get; set; }
    public bool Activo { get; set; }
}

public class GrupoCuenta
{
    public int IdGrupo { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class TipoMovimientoCuenta
{
    public int IdTipoMovimiento { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string TipoOperacion { get; set; } = string.Empty; // DEBE o HABER
    public bool Activo { get; set; }
}

public class MovimientoCuenta
{
    public int IdMovimiento { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdCuenta { get; set; }
    public int IdTipoMovimiento { get; set; }
    public DateTime FechaMovimiento { get; set; }
    public decimal Importe { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public int IdUsuario { get; set; }
    
    // Navigation
    public string NombreCuenta { get; set; } = string.Empty;
    public string TipoMovimientoDesc { get; set; } = string.Empty;
}

// ============================================
// ENTIDADES DE CAJA
// ============================================

public class PlanillaCaja
{
    public int IdPlanilla { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaApertura { get; set; }
    public DateTime? FechaCierre { get; set; }
    public decimal MontoInicial { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal TotalEfectivo { get; set; }
    public decimal TotalTarjetas { get; set; }
    public decimal TotalOtros { get; set; }
    public decimal MontoFinal { get; set; }
    public decimal Diferencia { get; set; }
    public bool Cerrada { get; set; }
    public string? Observaciones { get; set; }
    
    // Navigation
    public string NombreUsuario { get; set; } = string.Empty;
}

// ============================================
// ENTIDADES DE PLANES DE PAGO
// ============================================

public class PlanPago
{
    public int IdPlan { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CantidadCuotas { get; set; }
    public decimal PorcentajeInteres { get; set; }
    public bool Activo { get; set; }
}

// ============================================
// ENTIDADES DE MESAS CAJERO (Asignación)
// ============================================

public class MesaCajero
{
    public int IdMesaCajero { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdMesa { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public bool Activo { get; set; }
    
    // Navigation
    public string NumeroMesa { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
}

// ============================================
// ENTIDAD DE COMANDA ELECTRÓNICA
// ============================================

public class ComandaElectronica
{
    public int IdComandaElectronica { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdComanda { get; set; }
    public string NumeroComanda { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public string? CodigoQR { get; set; }
    public bool Enviada { get; set; }
    public DateTime? FechaEnvio { get; set; }
}
