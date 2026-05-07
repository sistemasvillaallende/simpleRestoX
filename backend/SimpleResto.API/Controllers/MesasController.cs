using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;
using SimpleResto.API.Services;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MesasController : ControllerBase
{
    private readonly IMesasService _mesasService;
    private readonly ILogger<MesasController> _logger;

    public MesasController(IMesasService mesasService, ILogger<MesasController> logger)
    {
        _mesasService = mesasService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene las mesas de un salón
    /// GET /api/mesas/salon/5
    /// </summary>
    [HttpGet("salon/{idSalon}")]
    public async Task<IActionResult> GetMesasBySalon(int idSalon)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🔍 Consultando mesas - Salón: {IdSalon}, Empresa: {IdEmpresa}, Sucursal: {IdSucursal}",
                idSalon, idEmpresa, idSucursal);

            var mesas = await _mesasService.GetMesasBySalon(idSalon, idEmpresa, idSucursal);
            return Ok(mesas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mesas del salón {IdSalon}", idSalon);
            return StatusCode(500, new { error = "Error al obtener mesas" });
        }
    }

    /// <summary>
    /// Obtiene las mesas libres de un salón
    /// GET /api/mesas/libres/salon/5
    /// </summary>
    [HttpGet("libres/salon/{idSalon}")]
    public async Task<IActionResult> GetMesasLibres(int idSalon)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🟢 Consultando mesas libres - Salón: {IdSalon}", idSalon);

            var mesas = await _mesasService.GetMesasLibres(idSalon, idEmpresa, idSucursal);
            return Ok(mesas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mesas libres del salón {IdSalon}", idSalon);
            return StatusCode(500, new { error = "Error al obtener mesas libres" });
        }
    }

    /// <summary>
    /// Obtiene todas las mesas ocupadas
    /// GET /api/mesas/ocupadas
    /// </summary>
    [HttpGet("ocupadas")]
    public async Task<IActionResult> GetMesasOcupadas()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🔴 Consultando mesas ocupadas");

            var mesas = await _mesasService.GetMesasOcupadas(idEmpresa, idSucursal);
            return Ok(mesas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mesas ocupadas");
            return StatusCode(500, new { error = "Error al obtener mesas ocupadas" });
        }
    }

    /// <summary>
    /// Obtiene las mesas en espera de facturación
    /// GET /api/mesas/espera-facturacion
    /// </summary>
    [HttpGet("espera-facturacion")]
    public async Task<IActionResult> GetMesasEsperaFacturacion()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🟡 Consultando mesas en espera de facturación");

            var mesas = await _mesasService.GetMesasEsperaFacturacion(idEmpresa, idSucursal);
            return Ok(mesas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mesas en espera de facturación");
            return StatusCode(500, new { error = "Error al obtener mesas en espera" });
        }
    }

    /// <summary>
    /// Obtiene una mesa por ID
    /// GET /api/mesas/123
    /// </summary>
    [HttpGet("{idMesa}")]
    public async Task<IActionResult> GetMesaById(int idMesa)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var mesa = await _mesasService.GetMesaById(idMesa, idEmpresa, idSucursal);
            
            if (mesa == null)
                return NotFound(new { error = "Mesa no encontrada" });

            return Ok(mesa);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mesa {IdMesa}", idMesa);
            return StatusCode(500, new { error = "Error al obtener mesa" });
        }
    }

    /// <summary>
    /// Actualiza el estado de una mesa
    /// PATCH /api/mesas/123/estado
    /// Body: { "estado": 1, "idComanda": 456 }
    /// </summary>
    [HttpPatch("{idMesa}/estado")]
    public async Task<IActionResult> ActualizarEstado(int idMesa, [FromBody] ActualizarEstadoMesaRequest request)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            await _mesasService.ActualizarEstado(idMesa, request.Estado, request.IdComanda, idEmpresa, idSucursal);

            return Ok(new { mensaje = "Estado actualizado exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar estado de mesa {IdMesa}", idMesa);
            return StatusCode(500, new { error = "Error al actualizar estado" });
        }
    }

    /// <summary>
    /// Cambio de mesa (libera una mesa y ocupa otra)
    /// POST /api/mesas/cambio-mesa
    /// Body: { "idComanda": 123, "idMesaLiberar": 5, "idMesaOcupar": 8 }
    /// </summary>
    [HttpPost("cambio-mesa")]
    public async Task<IActionResult> CambioMesa([FromBody] CambioMesaRequest request)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            await _mesasService.CambiarMesa(
                request.IdComanda, 
                request.IdMesaLiberar, 
                request.IdMesaOcupar, 
                idEmpresa, 
                idSucursal);

            return Ok(new { mensaje = "Cambio de mesa realizado exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cambiar mesa - Comanda: {IdComanda}", request.IdComanda);
            return StatusCode(500, new { error = "Error al cambiar mesa" });
        }
    }
}

public class ActualizarEstadoMesaRequest
{
    public int Estado { get; set; }
    public int? IdComanda { get; set; }
}

public class CambioMesaRequest
{
    public int IdComanda { get; set; }
    public int IdMesaLiberar { get; set; }
    public int IdMesaOcupar { get; set; }
}
