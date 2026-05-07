namespace SimpleResto.API.Entities;

/// <summary>
/// Entidad Mesa - MULTI-TENANT (IdEmpresa, IdSucursal)
/// </summary>
public class Mesa
{
    public int IdMesa { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public int IdSalon { get; set; }
    public int NumeroMesa { get; set; }
    public string? DescripcionMesa { get; set; } // Descripción visible: "A1", "VIP1", etc.
    public int CantidadPersonas { get; set; }
    public int IdEstado { get; set; } // 0=Libre, 1=Ocupada, 2=Por Facturar
    public int? IdComanda { get; set; }
    public int? IdVenta { get; set; }   // Venta asociada cuando está en espera de facturación
    public int? IdUsuario { get; set; } // Mozo asignado
    public DateTime? FechaApertura { get; set; }
    public bool Activo { get; set; }
    public int Posicion { get; set; } // Posición en la grilla
    public int Forma { get; set; } // 0=Cuadrada, 1=Rectangular, 2=Redonda

    // Propiedades de navegación (cargadas con JOINs)
    public string? NombreSalon { get; set; }
    public string? NombreEstado { get; set; }
    public string? NombreUsuario { get; set; }
    public decimal? ImporteTotal { get; set; }
}
