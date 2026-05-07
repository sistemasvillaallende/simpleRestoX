namespace SimpleResto.API.Entities;

/// <summary>
/// Entidad Empresa - Representa un tenant en el sistema multi-tenant
/// </summary>
public class Empresa
{
    public int IdEmpresa { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreFantasia { get; set; } = string.Empty;
    public string CUIT { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Logo { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
    public DateTime? FechaBaja { get; set; }
}

/// <summary>
/// Entidad Sucursal - Una empresa puede tener múltiples sucursales
/// </summary>
public class Sucursal
{
    public int IdSucursal { get; set; }
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}
