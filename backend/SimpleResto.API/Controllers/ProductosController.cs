using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Middleware;
using SimpleResto.API.Services;

namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductosController : ControllerBase
{
    private readonly IProductosDAL _productosDAL;
    private readonly IProductosService _productosService;
    private readonly ILogger<ProductosController> _logger;

    public ProductosController(
        IProductosDAL productosDAL,
        IProductosService productosService,
        ILogger<ProductosController> logger)
    {
        _productosDAL = productosDAL;
        _productosService = productosService;
        _logger = logger;
    }

    /// <summary>
    /// Listado simple de productos activos (usado por TomarPedidoModal).
    /// GET /api/productos  (sin query params → devuelve activos solamente)
    /// GET /api/productos?categoriaId=&tipo=&activo=&search=  → gestión filtrada
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetProductos(
        [FromQuery] int? categoriaId,
        [FromQuery] int? tipo,
        [FromQuery] bool? activo,
        [FromQuery] string? search,
        [FromQuery] bool gestion = false)
    {
        try
        {
            var idEmpresa  = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            _logger.LogInformation("🔍 Consultando productos - Empresa: {IdEmpresa} gestion={Gestion}", idEmpresa, gestion);

            if (gestion || categoriaId.HasValue || tipo.HasValue || activo.HasValue || !string.IsNullOrWhiteSpace(search))
            {
                // Vista de gestión (filtrada, con columnas nuevas)
                var lista = await _productosDAL.GetAllFiltrado(idEmpresa, idSucursal, categoriaId, tipo, activo, search);
                return Ok(lista);
            }

            // Vista operacional (solo activos, todos los campos básicos)
            var productos = await _productosService.GetProductosByEmpresa(idEmpresa, idSucursal);
            return Ok(productos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener productos");
            return StatusCode(500, new { error = "Error al obtener productos" });
        }
    }

    /// <summary>GET /api/productos/{id}</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var idEmpresa  = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var producto = await _productosDAL.GetGestionByPk(id, idEmpresa, idSucursal);
            if (producto == null) return NotFound(new { error = "Producto no encontrado" });
            return Ok(producto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener producto {Id}", id);
            return StatusCode(500, new { error = "Error al obtener producto" });
        }
    }

    /// <summary>POST /api/productos</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertProductoRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Nombre))
            return BadRequest(new { error = "Nombre es obligatorio" });
        if (req.IdCategoria <= 0)
            return BadRequest(new { error = "Categoría es obligatoria" });

        try
        {
            var idEmpresa  = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var idProducto = await _productosDAL.Insert(idEmpresa, idSucursal, req);
            return Ok(new { idProducto, mensaje = "Producto creado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear producto");
            return StatusCode(500, new { error = "Error al crear producto" });
        }
    }

    /// <summary>PUT /api/productos/{id}</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertProductoRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Nombre))
            return BadRequest(new { error = "Nombre es obligatorio" });

        try
        {
            var idEmpresa  = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var exists = await _productosDAL.GetByPk(id, idEmpresa, idSucursal);
            if (exists == null) return NotFound(new { error = "Producto no encontrado" });

            await _productosDAL.Update(id, idEmpresa, idSucursal, req);
            return Ok(new { idProducto = id, mensaje = "Producto actualizado correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar producto {Id}", id);
            return StatusCode(500, new { error = "Error al actualizar producto" });
        }
    }

    /// <summary>DELETE /api/productos/{id}  → baja lógica</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var idEmpresa  = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var exists = await _productosDAL.GetByPk(id, idEmpresa, idSucursal);
            if (exists == null) return NotFound(new { error = "Producto no encontrado" });

            await _productosDAL.BajaLogica(id, idEmpresa, idSucursal);
            return Ok(new { mensaje = "Producto dado de baja correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de baja producto {Id}", id);
            return StatusCode(500, new { error = "Error al dar de baja producto" });
        }
    }

    /// <summary>GET /api/productos/unidades-medida</summary>
    [HttpGet("unidades-medida")]
    public async Task<IActionResult> GetUnidadesMedida()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var lista = await _productosDAL.GetUnidadesMedida(idEmpresa);
            return Ok(lista);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener unidades de medida");
            return StatusCode(500, new { error = "Error al obtener unidades de medida" });
        }
    }
}
