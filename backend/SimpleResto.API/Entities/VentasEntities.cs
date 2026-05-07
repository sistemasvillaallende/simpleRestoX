namespace SimpleResto.API.Entities;

public class Cliente
{
    public int Id { get; set; }
    public int IdEmpresa { get; set; }
    public string Apellido { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string CUIT { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Localidad { get; set; } = string.Empty;
    public int Provincia { get; set; }
    public int IdCondicionIva { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
    
    // Navigation properties
    public string NombreProvincia { get; set; } = string.Empty;
    public string NombreCondicionIva { get; set; } = string.Empty;
    public string NombreCompleto => $"{Apellido} {Nombre}".Trim();
}

public class CategoriaProducto
{
    public int IdCategoria { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool Subcategorias { get; set; } // true = categoría principal, false = subcategoría
    public int? IdCategoriaPadre { get; set; } // NULL = categoría principal
    public int Orden { get; set; }
    public string? Imagen { get; set; }
    public bool Activo { get; set; }

    // Navegación
    public int CantidadProductos { get; set; }
}

public class MedioPago
{
    public int Id { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public bool PorDefecto { get; set; }
    public bool RequiereCupon { get; set; }
    public int DiasAcreditacion { get; set; }
}

public class Venta
{
    public int IdVenta { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdComanda { get; set; }
    public int IdMesa { get; set; }
    public int IdCliente { get; set; }
    public int IdUsuario { get; set; }
    public DateTime FechaVenta { get; set; }
    public decimal ImporteTotal { get; set; }
    public bool Pagado { get; set; }
    public int CantidadPersonas { get; set; }
    public string? Observaciones { get; set; }
    
    // Facturación AFIP
    public long CAE { get; set; }
    public int PuntoVenta { get; set; }
    public long NumeroComprobante { get; set; }
    public int TipoComprobante { get; set; }
    public DateTime? FechaFacturaAFIP { get; set; }
    
    // Navigation
    public string NumeroMesa { get; set; } = string.Empty;
    public string NombreSalon { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    
    public List<DetalleVenta> Detalles { get; set; } = new();
}

public class DetalleVenta
{
    public int IdDetalleVenta { get; set; }
    public int IdVenta { get; set; }
    public int IdProducto { get; set; }
    public decimal Cantidad { get; set; }
    //public decimal Precio { get; set; }
    public decimal Importe { get; set; }
    public string? Observaciones { get; set; }
    
    // Navigation
    public string NombreProducto { get; set; } = string.Empty;
}

public class PagoVenta
{
    public int IdPago { get; set; }
    public int IdVenta { get; set; }
    public int IdMedioPago { get; set; }
    public decimal Importe { get; set; }
    public string? NumeroCupon { get; set; }
    public DateTime FechaPago { get; set; }
    
    // Navigation
    public string NombreMedioPago { get; set; } = string.Empty;
}
