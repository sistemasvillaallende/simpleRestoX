namespace SimpleResto.API.Entities;

/// <summary>
/// Entidad Producto - MULTI-TENANT (IdEmpresa)
/// </summary>
public class Producto
{
    public int IdProducto { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int IdCategoria { get; set; }
    public decimal Precio { get; set; }
    public decimal? Costo { get; set; }
    public bool ControlaStock { get; set; }
    public int? Stock { get; set; }
    public bool Activo { get; set; }

    public int TipoProducto { get; set; } = 1; // 1=Elaborado, 2=Bebida, 3=Servicio, 4=Insumo
    public int? IdProveedor { get; set; }
    public int? IdUnidadMedida { get; set; }
    public decimal? StockMinimo { get; set; }

    // Navegación
    public string? NombreCategoria { get; set; }
    public string? NombreProveedor { get; set; }
    public string? NombreUnidadMedida { get; set; }
}

public class Proveedor
{
    public int IdProveedor { get; set; }
    public int IdEmpresa { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreFantasia { get; set; }
    public string? CUIT { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Localidad { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}

public class UnidadMedida
{
    public int IdUnidadMedida { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Abreviatura { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

/// <summary>
/// Entidad Salon - MULTI-TENANT (IdEmpresa, IdSucursal)
/// </summary>
public class Salon
{
    public int IdSalon { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
