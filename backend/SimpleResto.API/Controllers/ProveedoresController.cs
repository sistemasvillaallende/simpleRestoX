using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProveedoresController : ControllerBase
{
    private readonly IProveedoresDAL _proveedoresDAL;
    private readonly ILogger<ProveedoresController> _logger;

    public ProveedoresController(IProveedoresDAL proveedoresDAL, ILogger<ProveedoresController> logger)
    {
        _proveedoresDAL = proveedoresDAL;
        _logger = logger;
    }

    /// <summary>GET /api/proveedores</summary>
    [HttpGet]
    public async Task<IActionResult> GetProveedores([FromQuery] bool incluirInactivos = false)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            _logger.LogInformation("🏭 Consultando proveedores - Empresa: {IdEmpresa}", idEmpresa);
            var lista = await _proveedoresDAL.GetByEmpresa(idEmpresa, incluirInactivos);
            return Ok(lista);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener proveedores");
            return StatusCode(500, new { error = "Error al obtener proveedores" });
        }
    }

    /// <summary>POST /api/proveedores</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertProveedorRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RazonSocial))
            return BadRequest(new { error = "Razón social es obligatoria" });

        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var id = await _proveedoresDAL.Insert(idEmpresa, req);
            return Ok(new { idProveedor = id, mensaje = "Proveedor creado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear proveedor");
            return StatusCode(500, new { error = "Error al crear proveedor" });
        }
    }

    /// <summary>PUT /api/proveedores/{id}</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertProveedorRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RazonSocial))
            return BadRequest(new { error = "Razón social es obligatoria" });

        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();

            var exists = await _proveedoresDAL.GetByPk(id, idEmpresa);
            if (exists == null) return NotFound(new { error = "Proveedor no encontrado" });

            await _proveedoresDAL.Update(id, idEmpresa, req);
            return Ok(new { idProveedor = id, mensaje = "Proveedor actualizado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar proveedor {Id}", id);
            return StatusCode(500, new { error = "Error al actualizar proveedor" });
        }
    }

    /// <summary>DELETE /api/proveedores/{id}  → baja lógica</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();

            var exists = await _proveedoresDAL.GetByPk(id, idEmpresa);
            if (exists == null) return NotFound(new { error = "Proveedor no encontrado" });

            await _proveedoresDAL.Baja(id, idEmpresa);
            return Ok(new { mensaje = "Proveedor dado de baja correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de baja proveedor {Id}", id);
            return StatusCode(500, new { error = "Error al dar de baja proveedor" });
        }
    }
}
