using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.Security.Claims;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MesasConfigController : ControllerBase
{
    private readonly IMesasConfigDAL _mesasDAL;
    private readonly ISalonesDAL _salonesDAL;
    private readonly ILogger<MesasConfigController> _logger;

    public MesasConfigController(
        IMesasConfigDAL mesasDAL,
        ISalonesDAL salonesDAL,
        ILogger<MesasConfigController> logger)
    {
        _mesasDAL = mesasDAL;
        _salonesDAL = salonesDAL;
        _logger = logger;
    }

    private int GetIdEmpresa() => int.Parse(User.FindFirst("IdEmpresa")?.Value ?? "0");
    private int GetIdSucursal() => int.Parse(User.FindFirst("IdSucursal")?.Value ?? "0");

    // ==================== SALONES ====================

    [HttpGet("salones")]
    public async Task<IActionResult> GetSalones()
    {
        try
        {
            var idEmpresa = GetIdEmpresa();
            var idSucursal = GetIdSucursal();
            
            _logger.LogInformation("🔍 Obteniendo salones - IdEmpresa: {IdEmpresa}, IdSucursal: {IdSucursal}", 
                idEmpresa, idSucursal);
            
            var salones = await _salonesDAL.GetByEmpresaYSucursal(idEmpresa, idSucursal);
            
            _logger.LogInformation("✅ Salones encontrados: {Count}", salones.Count);
            
            // Mapear a SalonDTO (necesitamos contar las mesas por salón)
            var salonesDTO = salones.Select(s => new SalonDTO
            {
                Id = s.IdSalon,
                Nombre = s.Nombre,
                CantidadMesas = 0 // TODO: agregar conteo real
            }).ToList();
            
            return Ok(salonesDTO);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al obtener salones");
            return StatusCode(500, new { mensaje = "Error al obtener salones" });
        }
    }

    [HttpGet("salones/{id}")]
    public async Task<IActionResult> GetSalonById(int id)
    {
        try
        {
            var salon = await _salonesDAL.GetById(id, GetIdEmpresa(), GetIdSucursal());
            if (salon == null)
                return NotFound(new { mensaje = "Salón no encontrado" });

            return Ok(salon);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener salón");
            return StatusCode(500, new { mensaje = "Error al obtener salón" });
        }
    }

    [HttpPost("salones")]
    public async Task<IActionResult> CreateSalon([FromBody] SalonCreateRequest request)
    {
        try
        {
            var idSalon = await _salonesDAL.Insert(request.Nombre, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { idSalon, mensaje = "Salón creado exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear salón");
            return StatusCode(500, new { mensaje = "Error al crear salón" });
        }
    }

    [HttpPut("salones/{id}")]
    public async Task<IActionResult> UpdateSalon(int id, [FromBody] SalonUpdateRequest request)
    {
        try
        {
            await _salonesDAL.Update(id, request.Nombre, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { mensaje = "Salón actualizado exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar salón");
            return StatusCode(500, new { mensaje = "Error al actualizar salón" });
        }
    }

    [HttpDelete("salones/{id}")]
    public async Task<IActionResult> DeleteSalon(int id)
    {
        try
        {
            await _salonesDAL.Delete(id, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { mensaje = "Salón eliminado exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar salón");
            return StatusCode(500, new { mensaje = "Error al eliminar salón" });
        }
    }

    // ==================== MESAS ====================

    [HttpGet("mesas/salon/{idSalon}")]
    public async Task<IActionResult> GetMesasBySalon(int idSalon)
    {
        try
        {
            var idEmpresa = GetIdEmpresa();
            var idSucursal = GetIdSucursal();
            
            _logger.LogInformation("📋 Obteniendo mesas - Salón: {IdSalon}, Empresa: {IdEmpresa}, Sucursal: {IdSucursal}", 
                idSalon, idEmpresa, idSucursal);
            
            var mesas = await _mesasDAL.GetBySalon(idSalon, idEmpresa, idSucursal);
            
            _logger.LogInformation("✅ Mesas encontradas: {Count}", mesas.Count);
            
            return Ok(mesas);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al obtener mesas del salón {IdSalon}", idSalon);
            return StatusCode(500, new { mensaje = $"Error al obtener mesas: {ex.Message}" });
        }
    }

    [HttpGet("mesas/{id}")]
    public async Task<IActionResult> GetMesaById(int id)
    {
        try
        {
            var mesa = await _mesasDAL.GetById(id, GetIdEmpresa(), GetIdSucursal());
            if (mesa == null)
                return NotFound(new { mensaje = "Mesa no encontrada" });

            return Ok(mesa);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener mesa");
            return StatusCode(500, new { mensaje = "Error al obtener mesa" });
        }
    }

    [HttpPost("mesas/validar-disponibilidad")]
    public async Task<IActionResult> ValidarDisponibilidad([FromBody] ValidarDisponibilidadRequest request)
    {
        try
        {
            var disponible = await _mesasDAL.ValidarDisponibilidad(
                request.NumeroMesa, 
                request.IdSalon, 
                GetIdEmpresa(), 
                GetIdSucursal());

            return Ok(new { disponible });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar disponibilidad de mesa");
            return StatusCode(500, new { mensaje = "Error al validar disponibilidad" });
        }
    }

    [HttpPost("mesas")]
    public async Task<IActionResult> CreateMesa([FromBody] MesaCreateRequest request)
    {
        try
        {
            // Validar disponibilidad
            var disponible = await _mesasDAL.ValidarDisponibilidad(
                request.NumeroMesa, 
                request.IdSalon, 
                GetIdEmpresa(), 
                GetIdSucursal());

            if (!disponible)
                return BadRequest(new { mensaje = "El número de mesa ya existe en este salón" });

            var idMesa = await _mesasDAL.Insert(request, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { idMesa, mensaje = "Mesa creada exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear mesa");
            return StatusCode(500, new { mensaje = "Error al crear mesa" });
        }
    }

    [HttpPut("mesas/{id}")]
    public async Task<IActionResult> UpdateMesa(int id, [FromBody] MesaUpdateRequest request)
    {
        try
        {
            request.IdMesa = id;
            await _mesasDAL.Update(request, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { mensaje = "Mesa actualizada exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar mesa");
            return StatusCode(500, new { mensaje = "Error al actualizar mesa" });
        }
    }

    [HttpPatch("mesas/{id}/posicion")]
    public async Task<IActionResult> UpdatePosicion(int id, [FromBody] MesaUpdatePosicionRequest request)
    {
        try
        {
            await _mesasDAL.UpdatePosicion(id, request.NuevaPosicion, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { mensaje = "Posición actualizada exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar posición de mesa");
            return StatusCode(500, new { mensaje = "Error al actualizar posición" });
        }
    }

    [HttpDelete("mesas/{id}")]
    public async Task<IActionResult> DeleteMesa(int id)
    {
        try
        {
            await _mesasDAL.Delete(id, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { mensaje = "Mesa eliminada exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar mesa");
            return StatusCode(500, new { mensaje = "Error al eliminar mesa" });
        }
    }

    [HttpPatch("mesas/{id}/ocultar")]
    public async Task<IActionResult> OcultarMesa(int id)
    {
        try
        {
            await _mesasDAL.Ocultar(id, GetIdEmpresa(), GetIdSucursal());
            return Ok(new { mensaje = "Mesa deshabilitada exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al deshabilitar mesa");
            return StatusCode(500, new { mensaje = "Error al deshabilitar mesa" });
        }
    }
}

public class ValidarDisponibilidadRequest
{
    public int NumeroMesa { get; set; }
    public int IdSalon { get; set; }
}
