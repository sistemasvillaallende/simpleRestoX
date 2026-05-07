namespace SimpleResto.API.Entities;

/// <summary>
/// Entidad Comanda - MULTI-TENANT (IdEmpresa, IdSucursal)
/// </summary>
public class Comanda
{
    public int IdComanda { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdMesa { get; set; }
    public int IdUsuarioApertura { get; set; }
    public DateTime FechaApertura { get; set; }
    public int? IdCliente { get; set; }
    public int CantidadPersonas { get; set; }
    public string? Observaciones { get; set; }
    public int IdEstado { get; set; } // 1=Abierta, 2=Cerrada, 3=Cancelada
    public decimal ImporteTotal { get; set; }
    public DateTime? FechaCierre { get; set; }
    public int? IdUsuarioCierre { get; set; }

    // Navegación
    public int NumeroMesa { get; set; }
    public string? NombreUsuarioApertura { get; set; }
    public string? NombreCliente { get; set; }
    public List<DetalleComanda>? Detalles { get; set; }
}

/// <summary>
/// Entidad DetalleComanda - Items de la comanda
/// </summary>
public class DetalleComanda
{
    public int IdDetalleComanda { get; set; }
    public int IdComanda { get; set; }
    public int IdProducto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Importe { get; set; }
    public string? Observaciones { get; set; }
    public DateTime FechaHora { get; set; }
    public int IdUsuario { get; set; }
    public bool Anulado { get; set; }
    public bool Impreso { get; set; }

    // Navegación
    public string? NombreProducto { get; set; }
    public bool EsNuevo { get; set; } = false;
}
