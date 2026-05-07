using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriasDAL _categoriasDAL;
    private readonly ILogger<CategoriasController> _logger;

    public CategoriasController(ICategoriasDAL categoriasDAL, ILogger<CategoriasController> logger)
    {
        _categoriasDAL = categoriasDAL;
        _logger = logger;
    }

    /// <summary>
    /// GET /api/categorias  — listado plano para gestión (incluye conteo de productos).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCategorias([FromQuery] bool incluirInactivas = false)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            _logger.LogInformation("📂 Consultando categorías - Empresa: {IdEmpresa}", idEmpresa);

            var lista = await _categoriasDAL.GetGestion(idEmpresa, incluirInactivas);
            return Ok(lista);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener categorías: {Message}", ex.Message);
            return StatusCode(500, new { error = $"Error al obtener categorías: {ex.Message}" });
        }
    }

    /// <summary>
    /// GET /api/categorias/arbol  — categorías activas para selector en comanda/pedido.
    /// Devuelve la lista plana ordenada (categorías padre primero, subcategorías debajo).
    /// </summary>
    [HttpGet("arbol")]
    public async Task<IActionResult> GetArbol()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var lista = await _categoriasDAL.GetByEmpresa(idEmpresa);

            var result = lista.Select(c => new
            {
                idCategoria          = c.IdCategoria,
                nombre               = c.Nombre,
                esCategoriaPrincipal = c.Subcategorias,   // SUBCATEGORIAS=1 → es categoría principal
                idCategoriaPadre     = c.IdCategoriaPadre,
                cantidadProductos    = c.CantidadProductos
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener árbol de categorías");
            return StatusCode(500, new { error = "Error al obtener categorías" });
        }
    }

    /// <summary>POST /api/categorias</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertCategoriaRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Nombre))
            return BadRequest(new { error = "Nombre es obligatorio" });

        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idCategoria = await _categoriasDAL.Insert(idEmpresa, req);
            _logger.LogInformation("✅ Categoría creada: {Nombre} (empresa {IdEmpresa})", req.Nombre, idEmpresa);
            return Ok(new { idCategoria, mensaje = "Categoría creada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear categoría");
            return StatusCode(500, new { error = "Error al crear categoría" });
        }
    }

    /// <summary>PUT /api/categorias/{id}</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertCategoriaRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Nombre))
            return BadRequest(new { error = "Nombre es obligatorio" });

        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();

            var exists = await _categoriasDAL.GetByPk(id, idEmpresa);
            if (exists == null) return NotFound(new { error = "Categoría no encontrada" });

            await _categoriasDAL.Update(id, idEmpresa, req);
            _logger.LogInformation("✅ Categoría actualizada: ID {Id}", id);
            return Ok(new { idCategoria = id, mensaje = "Categoría actualizada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar categoría {Id}", id);
            return StatusCode(500, new { error = "Error al actualizar categoría" });
        }
    }

    /// <summary>DELETE /api/categorias/{id}  → baja lógica</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();

            var exists = await _categoriasDAL.GetByPk(id, idEmpresa);
            if (exists == null) return NotFound(new { error = "Categoría no encontrada" });

            await _categoriasDAL.Baja(id, idEmpresa);
            _logger.LogInformation("🗑️ Categoría dada de baja: ID {Id}", id);
            return Ok(new { mensaje = "Categoría dada de baja correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de baja categoría {Id}", id);
            return StatusCode(500, new { error = "Error al dar de baja categoría" });
        }
    }
}
