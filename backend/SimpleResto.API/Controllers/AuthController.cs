using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Services;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUsuariosEmpresaSucursalDAL _usuariosEmpSucDAL;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        IUsuariosEmpresaSucursalDAL usuariosEmpSucDAL,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _usuariosEmpSucDAL = usuariosEmpSucDAL;
        _logger = logger;
    }

    [HttpPost("login-initial")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginInitial([FromBody] LoginInitialRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Cuit) ||
                string.IsNullOrWhiteSpace(request.NombreUsuario) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { mensaje = "CUIT, usuario y contrasena son requeridos" });
            }

            var usuario = await _authService.ValidateCredentials(
                request.Cuit.Trim(),
                request.NombreUsuario.Trim(),
                request.Password);

            if (usuario == null)
            {
                return Unauthorized(new { mensaje = "Credenciales invalidas" });
            }

            var empresasDisponibles = await _usuariosEmpSucDAL.GetEmpresasSucursalesByUsuario(usuario.IdUsuario);
            empresasDisponibles = empresasDisponibles
                .Where(e => e.IdEmpresa == usuario.IdEmpresa)
                .ToList();

            if (!empresasDisponibles.Any())
            {
                return BadRequest(new { mensaje = "El usuario no tiene sucursales asignadas para ese CUIT" });
            }

            _logger.LogInformation("Login inicial OK - Cuit usuario: {Cuit}, Usuario: {Usuario}", request.Cuit, request.NombreUsuario);

            return Ok(new
            {
                idUsuario = usuario.IdUsuario,
                nombreUsuario = usuario.NombreUsuario,
                nombreCompleto = usuario.NombreCompleto,
                cuit = usuario.Cuit,
                empresasDisponibles
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en login inicial");
            return StatusCode(500, new { mensaje = "Error en el proceso de autenticacion" });
        }
    }

    [HttpPost("login-complete")]
    [AllowAnonymous]
    public async Task<IActionResult> LoginComplete([FromBody] LoginCompleteRequest request)
    {
        try
        {
            var tieneAcceso = await _usuariosEmpSucDAL.ValidateAccess(request.IdUsuario, request.IdEmpresa, request.IdSucursal);
            if (!tieneAcceso)
            {
                return Unauthorized(new { mensaje = "El usuario no tiene acceso a la empresa/sucursal seleccionada" });
            }

            var response = await _authService.GenerateToken(request.IdUsuario, request.IdEmpresa, request.IdSucursal);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al completar login");
            return StatusCode(500, new { mensaje = "Error al completar autenticacion" });
        }
    }

    [HttpGet("empresas")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEmpresas()
    {
        try
        {
            var empresas = await _authService.GetEmpresasActivas();
            return Ok(empresas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener empresas");
            return StatusCode(500, new { error = "Error al obtener empresas" });
        }
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Usuario) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "Usuario y contrasena son requeridos" });
            }

            var empresaValida = await _authService.ValidarEmpresa(request.IdEmpresa);
            if (!empresaValida)
            {
                return BadRequest(new { error = "Empresa no valida" });
            }

            var response = await _authService.Login(request.IdEmpresa, request.Usuario, request.Password);
            if (response == null)
            {
                return Unauthorized(new { error = "Credenciales invalidas" });
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en login");
            return StatusCode(500, new { error = "Error en el proceso de autenticacion" });
        }
    }

    [HttpGet("verify")]
    [Authorize]
    public IActionResult Verify()
    {
        var claims = User.Claims.Select(c => new { c.Type, c.Value });
        return Ok(new
        {
            message = "Token valido",
            claims
        });
    }
}
