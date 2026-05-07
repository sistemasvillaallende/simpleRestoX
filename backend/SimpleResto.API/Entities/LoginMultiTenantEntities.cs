namespace SimpleResto.API.Entities;

// ============================================
// ENTIDADES PARA LOGIN MULTI-TENANT
// ============================================

public class UsuarioEmpresaSucursal
{
    public int IdRelacion { get; set; }
    public int IdUsuario { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public DateTime FechaAsignacion { get; set; }
    public bool Activo { get; set; }
    
    // Navigation properties
    public string? NombreEmpresa { get; set; }
    public string? NombreSucursal { get; set; }
}

public class EmpresaSucursalInfo
{
    public int IdEmpresa { get; set; }
    public string NombreEmpresa { get; set; } = string.Empty;
    public List<SucursalInfo> Sucursales { get; set; } = new();
}

public class SucursalInfo
{
    public int IdSucursal { get; set; }
    public string NombreSucursal { get; set; } = string.Empty;
}

public class LoginInitialResponse
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public List<EmpresaSucursalInfo> EmpresasDisponibles { get; set; } = new();
}
