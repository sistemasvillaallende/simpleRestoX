using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Services;
using SimpleResto.API.Middleware;


namespace SimpleResto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VentasController : ControllerBase
{
    private readonly IVentasService _ventasService;
    private readonly IVentasDAL _ventasDAL;
    private readonly ILogger<VentasController> _logger;
    private readonly IConfiguration _configuration;
    private readonly IEmpresasDAL _empresasDAL;
    private readonly ISucursalesDAL _sucursalesDAL;

    public VentasController(IVentasService ventasService, IVentasDAL ventasDAL, ILogger<VentasController> logger, IConfiguration configuration, IEmpresasDAL empresasDAL, ISucursalesDAL sucursalesDAL)
    {
        _ventasService = ventasService;
        _ventasDAL = ventasDAL;
        _logger = logger;
        _configuration = configuration;
        _empresasDAL = empresasDAL;
        _sucursalesDAL = sucursalesDAL;
    }

    /// <summary>
    /// Crea un Lote de factura para la venta (similar al flujo legacy) y devuelve el id de lote
    /// POST /api/ventas/{idVenta}/crear-lote
    /// </summary>
    public class CrearLoteRequest
    {
        public int? IdEmpresa { get; set; }
        public int? IdSucursal { get; set; }
    }

    [HttpPost("{idVenta:int}/crear-lote")]
    public async Task<IActionResult> CrearLote(int idVenta, [FromBody] CrearLoteRequest? request)
    {
        try
        {
            var idEmpresa = request?.IdEmpresa ?? HttpContext.GetEmpresaId();
            var idSucursal = request?.IdSucursal ?? HttpContext.GetSucursalId();
            var idUsuario = HttpContext.GetUsuarioId();

            // Insertar registro en LOTE_FACTURA (campos mínimos compatibles con legacy)
            var connStr = _configuration.GetConnectionString("DefaultConnection");
            using var connection = new System.Data.SqlClient.SqlConnection(connStr);
            await connection.OpenAsync();

            var sql = @"INSERT INTO LOTE_FACTURA(
                            ID_FACTURA, USUARIO_ENVIA, FECHA_ENVIA, USUARIO_IMPRIME, FECHA_IMPRIME, ESTADO, PAGO, id_empresa, id_sucursal)
                        VALUES(@ID_FACTURA, @USUARIO_ENVIA, @FECHA_ENVIA, @USUARIO_IMPRIME, @FECHA_IMPRIME, @ESTADO, @PAGO, @id_empresa, @id_sucursal);
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var cmd = new System.Data.SqlClient.SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@ID_FACTURA", idVenta);
            cmd.Parameters.AddWithValue("@USUARIO_ENVIA", idUsuario);
            cmd.Parameters.AddWithValue("@FECHA_ENVIA", DateTime.Now);
            cmd.Parameters.AddWithValue("@USUARIO_IMPRIME", 0);
            cmd.Parameters.AddWithValue("@FECHA_IMPRIME", DBNull.Value);
            cmd.Parameters.AddWithValue("@ESTADO", 0);
            cmd.Parameters.AddWithValue("@PAGO", false);
            cmd.Parameters.AddWithValue("@id_empresa", idEmpresa);
            cmd.Parameters.AddWithValue("@id_sucursal", idSucursal);

            var idLoteObj = await cmd.ExecuteScalarAsync();
            var idLote = Convert.ToInt32(idLoteObj);

            // Leer opción WSIMPRESION de appsettings (si existe)
            var wsPrint = _configuration["WSIMPRESION"];

            return Ok(new { idLote, wsPrint, idEmpresa, idSucursal });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creando lote para venta {IdVenta}", idVenta);
            return StatusCode(500, new { error = "Error al crear lote" });
        }
    }

    public class ImprimirLoteRequest
    {
        public int? IdLote { get; set; }
    }

    [HttpPost("{idVenta:int}/imprimir-lote")]
    public async Task<IActionResult> ImprimirLote(int idVenta, [FromBody] ImprimirLoteRequest? request)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            int idLote;
            if (request?.IdLote != null && request.IdLote > 0)
            {
                idLote = request.IdLote.Value;
            }
            else
            {
                // Buscar LOTE_FACTURA asociado a la factura (venta)
                var connStr = _configuration.GetConnectionString("DefaultConnection");
                using var connection = new System.Data.SqlClient.SqlConnection(connStr);
                await connection.OpenAsync();
                var sql = "SELECT TOP 1 ID FROM LOTE_FACTURA WHERE ID_FACTURA = @IdFactura AND id_empresa=@IdEmpresa AND id_sucursal=@IdSucursal ORDER BY ID DESC";
                using var cmd = new System.Data.SqlClient.SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@IdFactura", idVenta);
                cmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
                cmd.Parameters.AddWithValue("@IdSucursal", idSucursal);
                var obj = await cmd.ExecuteScalarAsync();
                if (obj == null)
                    return NotFound(new { error = "No se encontró lote para la venta" });
                idLote = Convert.ToInt32(obj);
            }

            _logger.LogInformation("Intentando imprimir lote {IdLote} de venta {IdVenta} (empresa {IdEmpresa} sucursal {IdSucursal})", idLote, idVenta, idEmpresa, idSucursal);

            // Llamar al servicio Imprimir
            var result = Imprimir.printFactura(idLote, idVenta, idEmpresa, idSucursal);

            return Ok(new { result });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error imprimiendo lote para venta {IdVenta}", idVenta);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Datos para generar el ticket de precuenta (no fiscal)
    /// GET /api/ventas/{idVenta}/precuenta
    /// </summary>
    [HttpGet("{idVenta:int}/precuenta")]
    public async Task<IActionResult> GetPrecuenta(int idVenta)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var venta = await _ventasDAL.GetByPk(idVenta, idEmpresa, idSucursal);
            if (venta == null)
                return NotFound(new { error = "Venta no encontrada" });

            var detalles = await _ventasDAL.GetDetallesByVenta(idVenta, idEmpresa, idSucursal);
            var empresa = await _empresasDAL.GetByPk(idEmpresa);
            var sucursal = await _sucursalesDAL.GetByPk(idSucursal, idEmpresa);

            return Ok(new
            {
                idVenta = venta.IdVenta,
                mesa = venta.NumeroMesa,
                fecha = venta.FechaVenta,
                importeTotal = venta.ImporteTotal,
                empresa = new
                {
                    nombre = (empresa?.NombreFantasia?.Trim().Length > 0 ? empresa.NombreFantasia : empresa?.RazonSocial) ?? "",
                    cuit = empresa?.CUIT ?? "",
                    direccion = empresa?.Direccion ?? "",
                    localidad = empresa?.Localidad ?? "",
                    telefono = empresa?.Telefono ?? ""
                },
                sucursal = new
                {
                    nombre = sucursal?.Nombre ?? "",
                    direccion = sucursal?.Direccion ?? "",
                    telefono = sucursal?.Telefono ?? ""
                },
                detalles = detalles.Select(d => new
                {
                    nombreProducto = d.NombreProducto,
                    cantidad = d.Cantidad,
                    importe = d.Importe
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener precuenta de venta {IdVenta}", idVenta);
            return StatusCode(500, new { error = "Error al obtener datos de precuenta" });
        }
    }

    /// <summary>
    /// Cierra una mesa: genera venta, actualiza estados de mesa y comanda (transaccional)
    /// POST /api/ventas/cerrar-mesa
    /// </summary>
    [HttpPost("cerrar-mesa")]
    public async Task<IActionResult> CerrarMesa([FromBody] CerrarMesaRequest request)
    {
        try
        {
            var idUsuario = HttpContext.GetUsuarioId();
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            int idVenta = await _ventasService.CerrarMesa(
                request.IdMesa,
                request.IdComanda,
                request.Venta,
                request.Detalles,
                idUsuario,
                idEmpresa,
                idSucursal);

            return Ok(new { idVenta });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cerrar mesa");
            return StatusCode(500, new { error = "Error al cerrar mesa" });
        }
    }

    /// <summary>
    /// Lista de ventas pendientes de cobro (PAGADO = 0)
    /// GET /api/ventas/pendientes-pago
    /// </summary>
    [HttpGet("pendientes-pago")]
    public async Task<IActionResult> GetPendientesPago()
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var ventas = await _ventasDAL.GetPendientesPago(idEmpresa, idSucursal);

            var result = ventas.Select(v => new VentaCobranzaResponse
            {
                IdVenta = v.IdVenta,
                NumeroMesa = int.TryParse(v.NumeroMesa, out var n) ? n : 0,
                DescripcionMesa = v.NumeroMesa,
                NombreSalon = v.NombreSalon,
                FechaVenta = v.FechaVenta,
                ImporteTotal = v.ImporteTotal,
                Pagado = v.Pagado,
                NombreUsuario = v.NombreUsuario
            });

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener ventas pendientes de pago");
            return StatusCode(500, new { error = "Error al obtener ventas pendientes" });
        }
    }

    /// <summary>
    /// Detalle de una venta para la pantalla de cobranza
    /// GET /api/ventas/{idVenta}
    /// </summary>
    [HttpGet("{idVenta:int}")]
    public async Task<IActionResult> GetById(int idVenta)
    {
        try
        {
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var venta = await _ventasDAL.GetByPk(idVenta, idEmpresa, idSucursal);
            if (venta == null)
                return NotFound(new { error = "Venta no encontrada" });

            var detalles = await _ventasDAL.GetDetallesByVenta(idVenta, idEmpresa, idSucursal);

            var result = new VentaCobranzaResponse
            {
                IdVenta = venta.IdVenta,
                NumeroMesa = int.TryParse(venta.NumeroMesa, out var n) ? n : 0,
                DescripcionMesa = venta.NumeroMesa,
                NombreSalon = venta.NombreSalon,
                FechaVenta = venta.FechaVenta,
                ImporteTotal = venta.ImporteTotal,
                Pagado = venta.Pagado,
                NombreUsuario = venta.NombreUsuario,
                Detalles = detalles.Select(d => new DetalleVentaCobranzaDTO
                {
                    IdProducto = d.IdProducto,
                    NombreProducto = d.NombreProducto,
                    Cantidad = d.Cantidad,
                    Importe = d.Importe
                }).ToList()
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener venta {IdVenta}", idVenta);
            return StatusCode(500, new { error = "Error al obtener venta" });
        }
    }

    /// <summary>
    /// Registra los pagos de una venta y la marca como pagada (transaccional)
    /// POST /api/ventas/{idVenta}/cobrar
    /// </summary>
    [HttpPost("{idVenta:int}/cobrar")]
    public async Task<IActionResult> Cobrar(int idVenta, [FromBody] CobrarVentaRequest request)
    {
        try
        {
            var idUsuario = HttpContext.GetUsuarioId();
            var idEmpresa = HttpContext.GetEmpresaId();
            var idSucursal = HttpContext.GetSucursalId();

            var venta = await _ventasDAL.GetByPk(idVenta, idEmpresa, idSucursal);
            if (venta == null)
                return NotFound(new { error = "Venta no encontrada" });

            if (venta.Pagado)
                return BadRequest(new { error = "La venta ya fue cobrada" });

            await _ventasService.CobrarVenta(idVenta, venta.IdComanda, request, idUsuario, idEmpresa, idSucursal);

            return Ok(new { message = "Venta cobrada correctamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cobrar venta {IdVenta}", idVenta);
            return StatusCode(500, new { error = "Error al procesar el cobro" });
        }
    }
}

public class CerrarMesaRequest
{
    public int IdMesa { get; set; }
    public int IdComanda { get; set; }
    public VentaDTO Venta { get; set; } = new();
    public List<DetalleVentaDTO> Detalles { get; set; } = new();
}
