using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;
using SimpleResto.API.Services;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComandasController : ControllerBase
{
    private readonly IComandasService _comandasService;
    private readonly ILogger<ComandasController> _logger;

    public ComandasController(IComandasService comandasService, ILogger<ComandasController> logger)
    {
        _comandasService = comandasService;
        _logger = logger;
    }

    /// <summary>
    /// Abre una mesa (crea una comanda)
    /// POST /api/comandas/abrir-mesa
    /// </summary>
    [HttpPost("abrir-mesa")]
    public async Task<IActionResult> AbrirMesa([FromBody] AbrirMesaRequest request)
    {
        try
        {
            // MULTI-TENANT: Extraer contexto
            var idUsuario = HttpContext.GetUsuarioId();
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🔓 Abriendo mesa - IdMesa: {IdMesa}, Usuario: {IdUsuario}, Empresa: {IdEmpresa}",
                request.IdMesa, idUsuario, idEmpresa);

            var comanda = await _comandasService.AbrirMesa(request, idUsuario, idEmpresa, idSucursal);
            return Ok(comanda);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al abrir mesa");
            return StatusCode(500, new { error = "Error al abrir mesa" });
        }
    }

    /// <summary>
    /// Obtiene una comanda con sus detalles
    /// GET /api/comandas/123
    /// </summary>
    [HttpGet("{idComanda}")]
    public async Task<IActionResult> GetComanda(int idComanda)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var comanda = await _comandasService.GetComanda(idComanda, idEmpresa, idSucursal);
            return Ok(comanda);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener comanda {IdComanda}", idComanda);
            return StatusCode(500, new { error = "Error al obtener comanda" });
        }
    }

    /// <summary>
    /// Agrega un item a la comanda
    /// POST /api/comandas/123/items
    /// </summary>
    [HttpPost("{idComanda}/items")]
    public async Task<IActionResult> AgregarItem(int idComanda, [FromBody] AgregarItemComandaRequest request)
    {
        try
        {
            if (request.IdComanda != idComanda)
            {
                return BadRequest(new { error = "El ID de la comanda no coincide" });
            }

            var idUsuario = HttpContext.GetUsuarioId();
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            foreach (var item in request.Items)
            {
                _logger.LogInformation("➕ Agregando item - Comanda: {IdComanda}, Producto: {IdProducto}, Cantidad: {Cantidad}",
                    idComanda, item.IdProducto, item.Cantidad);
            }

            var comanda = await _comandasService.AgregarItems(request, idUsuario, idEmpresa, idSucursal);
            return Ok(comanda);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar item");
            return StatusCode(500, new { error = "Error al agregar item" });
        }
    }

    /// <summary>
    /// Cancela una comanda vacía (sin items)
    /// DELETE /api/comandas/123
    /// </summary>
    [HttpDelete("{idComanda}")]
    public async Task<IActionResult> CancelarComanda(int idComanda)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🗑️ Cancelando comanda - IdComanda: {IdComanda}, Empresa: {IdEmpresa}",
                idComanda, idEmpresa);

            await _comandasService.CancelarComanda(idComanda, idEmpresa, idSucursal);
            return Ok(new { message = "Comanda cancelada exitosamente" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cancelar comanda {IdComanda}", idComanda);
            return StatusCode(500, new { error = "Error al cancelar comanda" });
        }
    }
}
