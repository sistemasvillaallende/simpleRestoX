namespace SimpleResto.API.DTOs;

public class RolSistemaDTO
{
    public int IdRol { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsGlobal { get; set; }
    public bool Activo { get; set; }
}

public class UsuarioGestionDTO
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Cuit { get; set; }
    public int IdEmpresa { get; set; }
    public string? NombreEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string? NombreSucursal { get; set; }
    public bool Activo { get; set; }
    public string RolCodigo { get; set; } = "CONSULTA";
    public string RolNombre { get; set; } = string.Empty;
}

public class UpsertUsuarioGestionRequest
{
    public int? IdUsuario { get; set; }
    public int IdEmpresa { get; set; }
    public int IdSucursal { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string? Cuit { get; set; }
    public string Apellido { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string RolCodigo { get; set; } = "CONSULTA";
    public bool Activo { get; set; } = true;
}

public class ResetPasswordRequest
{
    public string NuevaPassword { get; set; } = string.Empty;
    public bool ForzarCambio { get; set; } = true;
}

public class AltaEmpresaSucursalAdminRequest
{
    public string Cuit { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreFantasia { get; set; } = string.Empty;
    public string? DireccionEmpresa { get; set; }
    public string? TelefonoEmpresa { get; set; }
    public string? EmailEmpresa { get; set; }
    public string NombreSucursal { get; set; } = string.Empty;
    public string? DireccionSucursal { get; set; }
    public string? TelefonoSucursal { get; set; }
    public string UsuarioAdmin { get; set; } = string.Empty;
    public string PasswordAdmin { get; set; } = string.Empty;
    public string ApellidoAdmin { get; set; } = string.Empty;
    public string NombreAdmin { get; set; } = string.Empty;
    public string? EmailAdmin { get; set; }
    public string? TelefonoAdmin { get; set; }
}

public class EmpresaGestionDTO
{
    public int IdEmpresa { get; set; }
    public string Cuit { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreFantasia { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? IngBrutos { get; set; }
    public string? InicioActividades { get; set; }
    public string? CondicionIva { get; set; }
    public string? Impresora { get; set; }
    public bool Activo { get; set; }
    public string? FechaAlta { get; set; }
    public string? FechaBaja { get; set; }
}

public class UpsertEmpresaRequest
{
    public string Cuit { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreFantasia { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? IngBrutos { get; set; }
    public string? InicioActividades { get; set; }
    public string? CondicionIva { get; set; }
    public string? Impresora { get; set; }
    public bool Activo { get; set; } = true;
}

public class SucursalGestionDTO
{
    public int IdSucursal { get; set; }
    public int IdEmpresa { get; set; }
    public string? NombreEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? Telefono { get; set; }
    public string? Cuit { get; set; }
    public bool Activo { get; set; }
    public string? FechaAlta { get; set; }
    public string? FechaBaja { get; set; }
}

public class UpsertSucursalRequest
{
    public int IdEmpresa { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? Telefono { get; set; }
    public string? Cuit { get; set; }
    public bool Activo { get; set; } = true;
}

public class UpsertRolSistemaRequest
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsGlobal { get; set; }
    public bool Activo { get; set; } = true;
}
