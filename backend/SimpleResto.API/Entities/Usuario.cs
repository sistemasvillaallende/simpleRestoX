namespace SimpleResto.API.Entities;

/// <summary>
/// Entidad Usuario - Usuario del sistema asociado a empresa/sucursal
/// </summary>
public class Usuario
{
    public int IdUsuario { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Cuit { get; set; }
    public int Rol { get; set; } // 1=Admin, 2=Cajero, 3=Mozo, 4=Cocina
    public string RolCodigo { get; set; } = "CONSULTA";
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }

    // Datos para JWT
    public string? NombreEmpresa { get; set; }
    public string? NombreSucursal { get; set; }
}
