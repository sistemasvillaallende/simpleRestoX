using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/medios-pago")]
[Authorize]
public class MediosPagoController : ControllerBase
{
    private readonly IMediosPagoDAL _mediosPagoDAL;
    private readonly IPlanesPagoDAL _planesPagoDAL;
    private readonly ILogger<MediosPagoController> _logger;

    public MediosPagoController(IMediosPagoDAL mediosPagoDAL, IPlanesPagoDAL planesPagoDAL, ILogger<MediosPagoController> logger)
    {
        _mediosPagoDAL = mediosPagoDAL;
        _planesPagoDAL = planesPagoDAL;
        _logger = logger;
    }

    /// <summary>
    /// Medios de pago activos de la empresa
    /// GET /api/medios-pago
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMediosPago()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var medios = await _mediosPagoDAL.GetByEmpresa(idEmpresa);

            var result = medios.Select(m => new MedioPagoDTO
            {
                Id = m.Id,
                Nombre = m.Nombre,
                RequiereCupon = m.RequiereCupon,
                PorDefecto = m.PorDefecto
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener medios de pago");
            return StatusCode(500, new { error = "Error al obtener medios de pago" });
        }
    }

    /// <summary>
    /// Planes de pago activos de la empresa (cuotas)
    /// GET /api/medios-pago/planes
    /// </summary>
    [HttpGet("planes")]
    public async Task<IActionResult> GetPlanesPago()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var planes = await _planesPagoDAL.GetByEmpresa(idEmpresa);

            var result = planes.Select(p => new PlanPagoDTO
            {
                Id = p.IdPlan,
                Nombre = p.Nombre,
                CantidadCuotas = p.CantidadCuotas,
                PorcentajeInteres = p.PorcentajeInteres
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener planes de pago");
            return StatusCode(500, new { error = "Error al obtener planes de pago" });
        }
    }
}
