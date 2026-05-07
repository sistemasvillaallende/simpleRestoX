using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;
using System.Security.Claims;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "0,1")]
public class SeguridadController : ControllerBase
{
    private readonly ISeguridadDAL _seguridadDAL;
    private readonly ILogger<SeguridadController> _logger;

    public SeguridadController(ISeguridadDAL seguridadDAL, ILogger<SeguridadController> logger)
    {
        _seguridadDAL = seguridadDAL;
        _logger = logger;
    }

    private bool IsSuperAdmin()
    {
        var roleCode = User.FindFirst("RoleCode")?.Value;
        if (!string.IsNullOrWhiteSpace(roleCode))
            return string.Equals(roleCode, "SUPERADMIN_SISTEMA", StringComparison.OrdinalIgnoreCase);

        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        return role == "0";
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles([FromQuery] bool incluirInactivos = false)
    {
        var roles = await _seguridadDAL.GetRoles(incluirInactivos);
        return Ok(roles);
    }

    [HttpPost("roles")]
    public async Task<IActionResult> CrearRol([FromBody] UpsertRolSistemaRequest request)
    {
        try
        {
            var idRol = await _seguridadDAL.UpsertRol(null, request);
            return Ok(new { idRol, mensaje = "Rol creado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear rol");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPut("roles/{idRol:int}")]
    public async Task<IActionResult> ActualizarRol(int idRol, [FromBody] UpsertRolSistemaRequest request)
    {
        try
        {
            var idActualizado = await _seguridadDAL.UpsertRol(idRol, request);
            return Ok(new { idRol = idActualizado, mensaje = "Rol actualizado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar rol {IdRol}", idRol);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("roles/{idRol:int}")]
    public async Task<IActionResult> BajaRol(int idRol)
    {
        try
        {
            await _seguridadDAL.BajaRol(idRol);
            return Ok(new { mensaje = "Rol desactivado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desactivar rol {IdRol}", idRol);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("empresas")]
    public async Task<IActionResult> GetEmpresas()
    {
        try
        {
            var idEmpresa = IsSuperAdmin() ? (int?)null : HttpContext.GetEmpresaId();
            var empresas = await _seguridadDAL.GetEmpresas(idEmpresa);
            return Ok(empresas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener empresas");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("empresas")]
    public async Task<IActionResult> CrearEmpresa([FromBody] UpsertEmpresaRequest request)
    {
        try
        {
            var idEmpresa = await _seguridadDAL.UpsertEmpresa(null, request);
            return Ok(new { idEmpresa, mensaje = "Empresa creada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear empresa");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPut("empresas/{idEmpresa:int}")]
    public async Task<IActionResult> ActualizarEmpresa(int idEmpresa, [FromBody] UpsertEmpresaRequest request)
    {
        try
        {
            var idEmpresaContexto = HttpContext.GetEmpresaId();
            if (idEmpresa != idEmpresaContexto)
                return Forbid();

            var idActualizado = await _seguridadDAL.UpsertEmpresa(idEmpresa, request);
            return Ok(new { idEmpresa = idActualizado, mensaje = "Empresa actualizada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar empresa {IdEmpresa}", idEmpresa);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("empresas/{idEmpresa:int}")]
    public async Task<IActionResult> BajaEmpresa(int idEmpresa)
    {
        try
        {
            var idEmpresaContexto = HttpContext.GetEmpresaId();
            if (idEmpresa != idEmpresaContexto)
                return Forbid();

            await _seguridadDAL.BajaEmpresa(idEmpresa);
            return Ok(new { mensaje = "Empresa desactivada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desactivar empresa {IdEmpresa}", idEmpresa);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("sucursales")]
    public async Task<IActionResult> GetSucursales()
    {
        try
        {
            var idEmpresa = IsSuperAdmin() ? (int?)null : HttpContext.GetEmpresaId();
            var sucursales = await _seguridadDAL.GetSucursales(idEmpresa);
            return Ok(sucursales);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener sucursales");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("sucursales")]
    public async Task<IActionResult> CrearSucursal([FromBody] UpsertSucursalRequest request)
    {
        try
        {
            request.IdEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = await _seguridadDAL.UpsertSucursal(null, request);
            return Ok(new { idSucursal, mensaje = "Sucursal creada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear sucursal");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPut("sucursales/{idSucursal:int}")]
    public async Task<IActionResult> ActualizarSucursal(int idSucursal, [FromBody] UpsertSucursalRequest request)
    {
        try
        {
            request.IdEmpresa = HttpContext.GetEmpresaId();
            var idActualizada = await _seguridadDAL.UpsertSucursal(idSucursal, request);
            return Ok(new { idSucursal = idActualizada, mensaje = "Sucursal actualizada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar sucursal {IdSucursal}", idSucursal);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("sucursales/{idSucursal:int}")]
    public async Task<IActionResult> BajaSucursal(int idSucursal)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            await _seguridadDAL.BajaSucursal(idSucursal, idEmpresa);
            return Ok(new { mensaje = "Sucursal desactivada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al desactivar sucursal {IdSucursal}", idSucursal);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("usuarios")]
    public async Task<IActionResult> GetUsuarios([FromQuery] int? idSucursal = null, [FromQuery] bool incluirInactivos = false)
    {
        try
        {
            var isSuperAdmin = IsSuperAdmin();
            var idEmpresa = isSuperAdmin ? (int?)null : HttpContext.GetEmpresaId();
            var sucursal = isSuperAdmin ? idSucursal : idSucursal ?? HttpContext.GetSucursalId();

            var usuarios = await _seguridadDAL.GetUsuarios(idEmpresa, sucursal, incluirInactivos);
            return Ok(usuarios);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener usuarios");
            return StatusCode(500, new { error = "Error al obtener usuarios" });
        }
    }

    [HttpPost("usuarios")]
    public async Task<IActionResult> CrearUsuario([FromBody] UpsertUsuarioGestionRequest request)
    {
        try
        {
            request.IdUsuario = null;
            request.IdEmpresa = HttpContext.GetEmpresaId();
            request.IdSucursal = request.IdSucursal == 0 ? HttpContext.GetSucursalId() : request.IdSucursal;

            var idUsuarioActor = HttpContext.GetUsuarioId();
            var idUsuario = await _seguridadDAL.UpsertUsuario(request, idUsuarioActor);

            return Ok(new { idUsuario, mensaje = "Usuario creado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear usuario");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPut("usuarios/{idUsuario:int}")]
    public async Task<IActionResult> ActualizarUsuario(int idUsuario, [FromBody] UpsertUsuarioGestionRequest request)
    {
        try
        {
            request.IdUsuario = idUsuario;
            request.IdEmpresa = HttpContext.GetEmpresaId();
            request.IdSucursal = request.IdSucursal == 0 ? HttpContext.GetSucursalId() : request.IdSucursal;

            var idUsuarioActor = HttpContext.GetUsuarioId();
            var idActualizado = await _seguridadDAL.UpsertUsuario(request, idUsuarioActor);

            return Ok(new { idUsuario = idActualizado, mensaje = "Usuario actualizado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar usuario {IdUsuario}", idUsuario);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("usuarios/{idUsuario:int}")]
    public async Task<IActionResult> BajaUsuario(int idUsuario)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idUsuarioActor = HttpContext.GetUsuarioId();

            await _seguridadDAL.BajaUsuario(idUsuario, idEmpresa, idUsuarioActor);
            return Ok(new { mensaje = "Usuario desactivado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de baja usuario {IdUsuario}", idUsuario);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("usuarios/{idUsuario:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int idUsuario, [FromBody] ResetPasswordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.NuevaPassword))
            return BadRequest(new { error = "La nueva contraseña es requerida" });

        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idUsuarioActor = HttpContext.GetUsuarioId();

            await _seguridadDAL.ResetPassword(idUsuario, idEmpresa, request.NuevaPassword, request.ForzarCambio, idUsuarioActor);
            return Ok(new { mensaje = "Contraseña reseteada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al resetear contraseña de usuario {IdUsuario}", idUsuario);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("alta-empresa-sucursal-admin")]
    public async Task<IActionResult> AltaEmpresaSucursalAdmin([FromBody] AltaEmpresaSucursalAdminRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Cuit) ||
            string.IsNullOrWhiteSpace(request.RazonSocial) ||
            string.IsNullOrWhiteSpace(request.NombreSucursal) ||
            string.IsNullOrWhiteSpace(request.UsuarioAdmin) ||
            string.IsNullOrWhiteSpace(request.PasswordAdmin))
        {
            return BadRequest(new { error = "Faltan datos obligatorios para el alta" });
        }

        try
        {
            var idUsuarioActor = HttpContext.GetUsuarioId();
            var result = await _seguridadDAL.AltaEmpresaSucursalAdmin(request, idUsuarioActor);

            return Ok(new
            {
                mensaje = "Alta completa creada correctamente",
                result.IdEmpresa,
                result.IdSucursal,
                result.IdUsuarioAdmin
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en alta empresa/sucursal/admin");
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
