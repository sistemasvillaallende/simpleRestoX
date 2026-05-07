using SimpleResto.API.Entities;
using SimpleResto.API.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IVentasDAL
{
    Task<List<Venta>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta);
    Task<List<Venta>> GetPendientesPago(int idEmpresa, int idSucursal);
    Task<Venta?> GetByPk(int idVenta, int idEmpresa, int idSucursal);
    Task<List<DetalleVenta>> GetDetallesByVenta(int idVenta, int idEmpresa, int idSucursal);
    Task<int> Insert(Venta venta, SqlConnection connection, SqlTransaction transaction);
    Task Update(Venta venta, SqlConnection connection, SqlTransaction transaction);
    Task<int> CerrarComanda(int idComanda, int idCliente, int idUsuario, int idEmpresa, int idSucursal);
    Task<int> InsertarVenta(DTOs.VentaDTO venta, List<DTOs.DetalleVentaDTO> detalles, SqlConnection connection, SqlTransaction transaction, int idEmpresa, int idSucursal);
    Task InsertarPagos(int idVenta, List<DTOs.PagoCobranzaDTO> pagos, int idEmpresa, int idSucursal, int idUsuario, SqlConnection connection, SqlTransaction transaction);
    Task MarcarPagada(int idVenta, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
    Task InsertarDescuento(int idVenta, int idComanda, DTOs.DescuentoCobranzaDTO descuento, decimal montoDescuento, decimal montoFinal, int idEmpresa, int idSucursal, int idUsuario, SqlConnection connection, SqlTransaction transaction);
}

public interface IDetalleVentasDAL
{
    Task<List<DetalleVenta>> GetByIdVenta(int idVenta, int idEmpresa, int idSucursal);
    Task InsertBatch(List<DetalleVenta> detalles, int idVenta, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
}

public interface IPagosVentaDAL
{
    Task<List<PagoVenta>> GetByIdVenta(int idVenta, int idEmpresa, int idSucursal);
    Task Insert(PagoVenta pago, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
}

public class VentasDAL : IVentasDAL
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<VentasDAL> _logger;


    public VentasDAL(IConfiguration configuration, ILogger<VentasDAL> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Venta>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta)
    {
        var ventas = new List<Venta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT v.ID_VENTA,
                   v.ID_EMPRESA AS IdEmpresa,
                   v.ID_SUCURSAL AS IdSucursal,
                   v.ID_COMANDA, v.ID_MESA, v.ID_CLIENTE,
                   v.ID_CAMARERO AS ID_USUARIO,
                   v.FECHA_VENTA, v.IMPORTE_TOTAL, v.PAGADO,
                   v.CANT_PERSONA, v.COMENTARIO,
                   CAST(m.NUMERO_MESA AS NVARCHAR(10)) AS NumeroMesa,
                   ISNULL(s.NOMBRE, 'Sin salón') AS NombreSalon,
                   ISNULL(c.APELLIDO + ' ' + c.NOMBRE, '') AS NombreCliente,
                   ISNULL(u.APELLIDO + ' ' + u.NOMBRE, '') AS NombreUsuario
            FROM VENTAS v
            INNER JOIN MESAS m ON v.ID_MESA = m.ID_MESA
                AND v.ID_EMPRESA = m.id_empresa
                AND v.ID_SUCURSAL = m.id_sucursal
            LEFT JOIN SALONES s ON m.ID_SALON = s.ID
                AND m.ID_EMPRESA = s.ID_EMPRESA
                AND m.ID_SUCURSAL = s.ID_SUCURSAL
            LEFT JOIN CLIENTES c ON v.ID_CLIENTE = c.ID
            LEFT JOIN USUARIOS u ON v.ID_CAMARERO = u.ID
                AND v.ID_EMPRESA = u.id_empresa
            WHERE v.ID_EMPRESA = @IdEmpresa
              AND v.ID_SUCURSAL = @IdSucursal
              AND v.FECHA_VENTA >= @FechaDesde
              AND v.FECHA_VENTA < @FechaHasta
            ORDER BY v.FECHA_VENTA DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@FechaDesde", fechaDesde);
        command.Parameters.AddWithValue("@FechaHasta", fechaHasta.AddDays(1));

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            ventas.Add(MapVenta(reader));
        }

        return ventas;
    }

    public async Task<Venta?> GetByPk(int idVenta, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT v.ID_VENTA,
                   v.ID_EMPRESA AS IdEmpresa,
                   v.ID_SUCURSAL AS IdSucursal,
                   v.ID_COMANDA, v.ID_MESA, v.ID_CLIENTE,
                   v.ID_CAMARERO AS ID_USUARIO,
                   v.FECHA_VENTA, v.IMPORTE_TOTAL, v.PAGADO,
                   v.CANT_PERSONA, v.COMENTARIO,
                   CAST(m.NUMERO_MESA AS NVARCHAR(10)) AS NumeroMesa,
                   ISNULL(s.NOMBRE, 'Sin salón') AS NombreSalon,
                   ISNULL(c.APELLIDO + ' ' + c.NOMBRE, '') AS NombreCliente,
                   ISNULL(u.APELLIDO + ' ' + u.NOMBRE, '') AS NombreUsuario
            FROM VENTAS v
            INNER JOIN MESAS m ON v.ID_MESA = m.ID_MESA
                AND v.ID_EMPRESA = m.id_empresa
                AND v.ID_SUCURSAL = m.id_sucursal
            LEFT JOIN SALONES s ON m.ID_SALON = s.ID
                AND m.ID_EMPRESA = s.ID_EMPRESA
                AND m.ID_SUCURSAL = s.ID_SUCURSAL
            LEFT JOIN CLIENTES c ON v.ID_CLIENTE = c.ID
            LEFT JOIN USUARIOS u ON v.ID_CAMARERO = u.ID
                AND v.ID_EMPRESA = u.id_empresa
            WHERE v.ID_VENTA = @IdVenta
              AND v.ID_EMPRESA = @IdEmpresa
              AND v.ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapVenta(reader);
        }

        return null;
    }

    public async Task<int> Insert(Venta venta, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO VENTAS
            (ID_EMPRESA, ID_SUCURSAL, ID_COMANDA, ID_MESA, ID_CLIENTE, ID_CAMARERO,
             FECHA_VENTA, IMPORTE_TOTAL, PAGADO, CANT_PERSONA, COMENTARIO)
            VALUES
            (@IdEmpresa, @IdSucursal, @IdComanda, @IdMesa, @IdCliente, @IdUsuario,
             @FechaVenta, @ImporteTotal, 0, @CantidadPersonas, @Observaciones);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdEmpresa", venta.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", venta.IdSucursal);
        command.Parameters.AddWithValue("@IdComanda", venta.IdComanda);
        command.Parameters.AddWithValue("@IdMesa", venta.IdMesa);
        command.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
        command.Parameters.AddWithValue("@IdUsuario", venta.IdUsuario);
        command.Parameters.AddWithValue("@FechaVenta", venta.FechaVenta);
        command.Parameters.AddWithValue("@ImporteTotal", venta.ImporteTotal);
        command.Parameters.AddWithValue("@CantidadPersonas", venta.CantidadPersonas);
        command.Parameters.AddWithValue("@Observaciones", string.IsNullOrEmpty(venta.Observaciones) ? (object)DBNull.Value : venta.Observaciones);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task Update(Venta venta, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            UPDATE VENTAS SET
                IMPORTE_TOTAL = @ImporteTotal,
                PAGADO = @Pagado,
                CAE = @CAE,
                PTO_VTA = @PuntoVenta,
                NRO_COMP = @NumeroComprobante,
                TIPO_COMPROBANTE = @TipoComprobante,
                FECHA_FACTURA_AFIP = @FechaFacturaAFIP
            WHERE ID_VENTA = @IdVenta
              AND ID_EMPRESA = @IdEmpresa
              AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdVenta", venta.IdVenta);
        command.Parameters.AddWithValue("@IdEmpresa", venta.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", venta.IdSucursal);
        command.Parameters.AddWithValue("@ImporteTotal", venta.ImporteTotal);
        command.Parameters.AddWithValue("@Pagado", venta.Pagado);
        command.Parameters.AddWithValue("@CAE", venta.CAE);
        command.Parameters.AddWithValue("@PuntoVenta", venta.PuntoVenta);
        command.Parameters.AddWithValue("@NumeroComprobante", venta.NumeroComprobante);
        command.Parameters.AddWithValue("@TipoComprobante", venta.TipoComprobante);
        command.Parameters.AddWithValue("@FechaFacturaAFIP", venta.FechaFacturaAFIP.HasValue ? venta.FechaFacturaAFIP.Value : (object)DBNull.Value);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<int> InsertarVenta(DTOs.VentaDTO venta, List<DTOs.DetalleVentaDTO> detalles, 
        SqlConnection connection, SqlTransaction transaction, int idEmpresa, int idSucursal)
    {
        try
        {
            // Inserta la venta (tabla VENTAS) y sus detalles (DETALLE_VTAS) dentro de la transacción

            // Calcular ID_VENTA si no fue provisto (la tabla no usa IDENTITY)
            _logger.LogInformation("InsertarVenta inicio: Venta.IdVenta={VentaId}, IdEmpresa={IdEmpresa}, IdSucursal={IdSucursal}, ImporteTotal={Importe}", venta.IdVenta, idEmpresa, idSucursal, venta.ImporteTotal);
            int idVenta;
            if (venta.IdVenta == 0)
            {
                _logger.LogInformation("Calculando próximo ID_VENTA para IdEmpresa={IdEmpresa} IdSucursal={IdSucursal}", idEmpresa, idSucursal);
                var sqlMax = "SELECT ISNULL(MAX(ID_VENTA),0) FROM VENTAS WHERE ID_EMPRESA=@IdEmpresa AND ID_SUCURSAL=@IdSucursal";
                using var cmdMax = new SqlCommand(sqlMax, connection, transaction);
                cmdMax.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
                cmdMax.Parameters.AddWithValue("@IdSucursal", idSucursal);
                var maxObj = await cmdMax.ExecuteScalarAsync();
                idVenta = Convert.ToInt32(maxObj) + 1;
                _logger.LogInformation("ID_VENTA calculado: {IdVenta}", idVenta);
            }
            else
            {
                idVenta = venta.IdVenta;
                _logger.LogInformation("Usando ID_VENTA provisto: {IdVenta}", idVenta);
            }

            var insertQuery = @"INSERT INTO VENTAS (ID_VENTA, FECHA_VENTA, ID_CAMARERO, ID_CLIENTE, ID_MESA, IMPORTE_TOTAL, ID_COMANDA, ID_EMPRESA, ID_SUCURSAL, PAGADO)
                            VALUES (@ID_VENTA, @FECHA_VENTA, @ID_CAMARERO, @ID_CLIENTE, @ID_MESA, @IMPORTE_TOTAL, @ID_COMANDA, @ID_EMPRESA, @ID_SUCURSAL, 0);";

            using var command = new SqlCommand(insertQuery, connection, transaction);
            command.Parameters.AddWithValue("@ID_VENTA", idVenta);
            command.Parameters.AddWithValue("@FECHA_VENTA", venta.FechaVenta == default ? DateTime.Now : venta.FechaVenta);
            command.Parameters.AddWithValue("@ID_CAMARERO", venta.IdCamarero);
            command.Parameters.AddWithValue("@ID_CLIENTE", venta.IdCliente);
            command.Parameters.AddWithValue("@ID_MESA", venta.IdMesa);
            command.Parameters.AddWithValue("@IMPORTE_TOTAL", venta.ImporteTotal);
            command.Parameters.AddWithValue("@ID_COMANDA", venta.IdComanda);
            command.Parameters.AddWithValue("@ID_EMPRESA", idEmpresa);
            command.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
         

            _logger.LogInformation("Ejecutando INSERT VENTAS: ID_VENTA={IdVenta}, ID_MESA={IdMesa}, ID_COMANDA={IdComanda}, IMPORTE_TOTAL={Importe}, Detalles={DetallesCount}", 
                idVenta, venta.IdMesa, venta.IdComanda, venta.ImporteTotal, detalles?.Count ?? 0);
            await command.ExecuteNonQueryAsync();

            // Insertar detalles: agrupar por IdProducto para evitar claves duplicadas
            var detallesAInsertar = (detalles ?? new List<DTOs.DetalleVentaDTO>())
                .GroupBy(d => d.IdProducto)
                .Select(g => new DTOs.DetalleVentaDTO
                {
                    IdProducto = g.Key,
                    Cantidad = g.Sum(x => x.Cantidad),
                    //Importe = g.Sum(x => x.Importe),
                    Importe = g.First().Importe,
                    Observaciones = g.Select(x => x.Observaciones).FirstOrDefault(s => !string.IsNullOrEmpty(s))
                })
                .ToList();

            foreach (var det in detallesAInsertar)
            {
                var detQuery = @"INSERT INTO DETALLE_VTAS (ID_VENTA, ID_PRODUCTO, CANTIDAD, IMPORTE, COMENTARIO, id_empresa, id_sucursal)
                             VALUES (@ID_VENTA, @ID_PRODUCTO, @CANTIDAD, @IMPORTE, @COMENTARIO, @ID_EMPRESA, @ID_SUCURSAL);";
                using var detCommand = new SqlCommand(detQuery, connection, transaction);
                detCommand.Parameters.AddWithValue("@ID_VENTA", idVenta);
                detCommand.Parameters.AddWithValue("@ID_PRODUCTO", det.IdProducto);
                detCommand.Parameters.AddWithValue("@CANTIDAD", det.Cantidad);
                detCommand.Parameters.AddWithValue("@IMPORTE", det.Importe);
                detCommand.Parameters.AddWithValue("@COMENTARIO", string.IsNullOrEmpty(det.Observaciones) ? (object)DBNull.Value : det.Observaciones);
                detCommand.Parameters.AddWithValue("@ID_EMPRESA", idEmpresa);
                detCommand.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);

                await detCommand.ExecuteNonQueryAsync();
            }

            return idVenta;
        }
        catch (SqlException sqlEx)
        {
            _logger.LogError(sqlEx, "SQL Exception en InsertarVenta: {Message}", sqlEx.Message);
            throw new Exception($"SQL Error en InsertarVenta: {sqlEx.Message}", sqlEx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception en InsertarVenta: {Message}", ex.Message);
            throw;
        }
    }

    public async Task<int> CerrarComanda(int idComanda, int idCliente, int idUsuario, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            // 1. Obtener datos de la comanda
            var comanda = await GetComandaData(idComanda, idEmpresa, idSucursal, connection, transaction);
            
            // 2. Crear venta
            var venta = new Venta
            {
                IdEmpresa = idEmpresa,
                IdSucursal = idSucursal,
                IdComanda = idComanda,
                IdMesa = comanda.IdMesa,
                IdCliente = idCliente,
                IdUsuario = idUsuario,
                FechaVenta = DateTime.Now,
                ImporteTotal = comanda.ImporteTotal,
                Pagado = false,
                CantidadPersonas = comanda.CantidadPersonas,
                Observaciones = comanda.Observaciones
            };

            var idVenta = await Insert(venta, connection, transaction);

            // 3. Copiar detalles de comanda a detalle_ventas
            await CopiarDetallesComandaAVenta(idComanda, idVenta, idEmpresa, idSucursal, connection, transaction);

            // 4. Cerrar comanda
            await CerrarComandaStatus(idComanda, idEmpresa, idSucursal, connection, transaction);

            // 5. Liberar mesa (IdEstado = 2: Por Facturar)
            await ActualizarEstadoMesa(comanda.IdMesa, 2, idEmpresa, idSucursal, connection, transaction);

            await transaction.CommitAsync();

            _logger.LogInformation("✅ Comanda {IdComanda} cerrada exitosamente. Venta: {IdVenta}", idComanda, idVenta);
            return idVenta;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "❌ Error al cerrar comanda {IdComanda}", idComanda);
            throw;
        }
    }

    private async Task<Comanda> GetComandaData(int idComanda, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            SELECT IdComanda, IdMesa, ImporteTotal, CantidadPersonas, Observaciones
            FROM COMANDA
            WHERE IdComanda = @IdComanda 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal 
              AND IdEstado = 1";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Comanda
            {
                IdComanda = reader.GetInt32(0),
                IdMesa = reader.GetInt32(1),
                ImporteTotal = reader.GetDecimal(2),
                CantidadPersonas = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                Observaciones = reader.IsDBNull(4) ? null : reader.GetString(4)
            };
        }

        throw new InvalidOperationException("Comanda no encontrada o no está abierta");
    }

    private async Task CopiarDetallesComandaAVenta(int idComanda, int idVenta, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO DETALLE_VTAS (ID_VENTA, ID_PRODUCTO, CANTIDAD, IMPORTE, COMENTARIO, id_empresa, id_sucursal)
            SELECT @IdVenta, IdProducto, Cantidad, Importe, Observaciones, @IdEmpresa, @IdSucursal
            FROM DETALLE_COMANDA
            WHERE IdComanda = @IdComanda";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    private async Task CerrarComandaStatus(int idComanda, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            UPDATE COMANDA SET
                IdEstado = 2,
                FechaCierre = GETDATE()
            WHERE IdComanda = @IdComanda 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    private async Task ActualizarEstadoMesa(int idMesa, int idEstado, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            UPDATE MESAS SET
                IdEstado = @IdEstado
            WHERE IdMesa = @IdMesa 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@IdEstado", idEstado);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<Venta>> GetPendientesPago(int idEmpresa, int idSucursal)
    {
        var ventas = new List<Venta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT v.ID_VENTA,
                   v.ID_EMPRESA AS IdEmpresa,
                   v.ID_SUCURSAL AS IdSucursal,
                   v.ID_COMANDA, v.ID_MESA, v.ID_CLIENTE,
                   v.ID_CAMARERO AS ID_USUARIO,
                   v.FECHA_VENTA, v.IMPORTE_TOTAL, v.PAGADO,
                   v.CANT_PERSONA, v.COMENTARIO,
                   CAST(m.NUMERO_MESA AS NVARCHAR(10)) AS NumeroMesa,
                   ISNULL(s.NOMBRE, 'Sin salón') AS NombreSalon,
                   ISNULL(c.APELLIDO + ' ' + c.NOMBRE, '') AS NombreCliente,
                   ISNULL(u.APELLIDO + ' ' + u.NOMBRE, '') AS NombreUsuario
            FROM VENTAS v
            INNER JOIN MESAS m ON v.ID_MESA = m.ID_MESA AND v.ID_EMPRESA = m.id_empresa AND v.ID_SUCURSAL = m.id_sucursal
            LEFT JOIN SALONES s ON m.ID_SALON = s.ID AND m.ID_EMPRESA = s.ID_EMPRESA AND m.ID_SUCURSAL = s.ID_SUCURSAL
            LEFT JOIN CLIENTES c ON v.ID_CLIENTE = c.ID
            LEFT JOIN USUARIOS u ON v.ID_CAMARERO = u.ID AND v.ID_EMPRESA = u.id_empresa
            WHERE v.ID_EMPRESA = @IdEmpresa AND v.ID_SUCURSAL = @IdSucursal
              AND (v.PAGADO = 0)
              AND  m.Estado=2
            ORDER BY v.FECHA_VENTA DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            ventas.Add(MapVenta(reader));

        return ventas;
    }

    public async Task<List<DetalleVenta>> GetDetallesByVenta(int idVenta, int idEmpresa, int idSucursal)
    {
        var detalles = new List<DetalleVenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT dv.ID_VENTA, dv.ID_PRODUCTO, dv.CANTIDAD, dv.IMPORTE, dv.COMENTARIO,
                   p.NOMBRE AS NombreProducto
            FROM DETALLE_VTAS dv
            INNER JOIN PRODUCTOS p ON dv.ID_PRODUCTO = p.ID AND dv.ID_EMPRESA = p.ID_EMPRESA
            WHERE dv.ID_VENTA = @IdVenta AND dv.ID_EMPRESA = @IdEmpresa AND dv.ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            detalles.Add(new DetalleVenta
            {
                IdVenta = reader.GetInt32(reader.GetOrdinal("ID_VENTA")),
                IdProducto = reader.GetInt32(reader.GetOrdinal("ID_PRODUCTO")),
                Cantidad = Convert.ToDecimal(reader.GetValue(reader.GetOrdinal("CANTIDAD"))),
                Importe = Convert.ToDecimal(reader.GetValue(reader.GetOrdinal("IMPORTE"))),
                Observaciones = reader.IsDBNull(reader.GetOrdinal("COMENTARIO")) ? null : reader.GetString(reader.GetOrdinal("COMENTARIO")),
                NombreProducto = reader.GetString(reader.GetOrdinal("NombreProducto"))
            });
        }

        return detalles;
    }

    public async Task InsertarPagos(int idVenta, List<DTOs.PagoCobranzaDTO> pagos, int idEmpresa, int idSucursal, int idUsuario, SqlConnection connection, SqlTransaction transaction)
    {
        foreach (var pago in pagos)
        {
            var sql = @"
                INSERT INTO TB_PAGOS_X_FACTURA (ID_FACTURA, ID_PLAN_PAGO, MEDIO_PAGO, PLAN_PAGO, MONTO, FECHA, USUARIO, ID_EMPRESA, ID_SUCURSAL, NRO_CUPON)
                VALUES (@IdVenta, @IdPlanPago, @MedioPago, @PlanPago, @Monto, GETDATE(), @IdUsuario, @IdEmpresa, @IdSucursal, @NroCupon)";

            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@IdVenta", idVenta);
            command.Parameters.AddWithValue("@IdPlanPago", pago.IdPlanPago);
            command.Parameters.AddWithValue("@MedioPago", pago.NombreMedioPago);
            command.Parameters.AddWithValue("@PlanPago", pago.NombrePlanPago);
            command.Parameters.AddWithValue("@Monto", pago.Monto);
            command.Parameters.AddWithValue("@IdUsuario", idUsuario);
            command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            command.Parameters.AddWithValue("@IdSucursal", idSucursal);
            command.Parameters.AddWithValue("@NroCupon", string.IsNullOrEmpty(pago.NroCupon) ? (object)DBNull.Value : pago.NroCupon);

            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task MarcarPagada(int idVenta, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        // Usa IdEmpresa/IdSucursal (nombres nuevos) consistentes con MapVenta
        var sql = @"
            UPDATE VENTAS SET PAGADO = 1
            WHERE ID_VENTA = @IdVenta AND ID_EMPRESA = @IdEmpresa AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    public async Task InsertarDescuento(int idVenta, int idComanda, DTOs.DescuentoCobranzaDTO descuento, decimal montoDescuento, decimal montoFinal, int idEmpresa, int idSucursal, int idUsuario, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO DESCUENTOS (id_venta, id_comanda, opcion, tipo, total, descuento, montodescuento, montofinal, fecha_descuento, usuario, id_cupon, observaciones, id_empresa, id_sucursal)
            VALUES (@IdVenta, @IdComanda, @Opcion, @Tipo,
                    (SELECT IMPORTE_TOTAL FROM VENTAS WHERE ID_VENTA=@IdVenta AND ID_EMPRESA=@IdEmpresa AND ID_SUCURSAL=@IdSucursal),
                    @Descuento, @MontoDescuento, @MontoFinal, GETDATE(), @IdUsuario, '', @Observaciones, @IdEmpresa, @IdSucursal)";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@Opcion", descuento.Opcion);
        command.Parameters.AddWithValue("@Tipo", descuento.Tipo);
        command.Parameters.AddWithValue("@Descuento", descuento.Valor);
        command.Parameters.AddWithValue("@MontoDescuento", montoDescuento);
        command.Parameters.AddWithValue("@MontoFinal", montoFinal);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@Observaciones", string.IsNullOrEmpty(descuento.Observaciones) ? (object)DBNull.Value : descuento.Observaciones);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    private Venta MapVenta(SqlDataReader reader)
    {
        return new Venta
        {
            IdVenta = reader.GetInt32(reader.GetOrdinal("ID_VENTA")),
            IdEmpresa = reader.GetInt32(reader.GetOrdinal("IdEmpresa")),
            IdSucursal = reader.GetInt32(reader.GetOrdinal("IdSucursal")),
            IdComanda = reader.GetInt32(reader.GetOrdinal("ID_COMANDA")),
            IdMesa = reader.GetInt32(reader.GetOrdinal("ID_MESA")),
            IdCliente = reader.GetInt32(reader.GetOrdinal("ID_CLIENTE")),
            IdUsuario = reader.GetInt32(reader.GetOrdinal("ID_USUARIO")),
            FechaVenta = reader.GetDateTime(reader.GetOrdinal("FECHA_VENTA")),
            ImporteTotal = reader.GetDecimal(reader.GetOrdinal("IMPORTE_TOTAL")),
            Pagado = !reader.IsDBNull(reader.GetOrdinal("PAGADO")) && reader.GetBoolean(reader.GetOrdinal("PAGADO")),
            CantidadPersonas = reader.IsDBNull(reader.GetOrdinal("CANT_PERSONA")) ? 0 : reader.GetInt32(reader.GetOrdinal("CANT_PERSONA")),
            Observaciones = reader.IsDBNull(reader.GetOrdinal("COMENTARIO")) ? null : reader.GetString(reader.GetOrdinal("COMENTARIO")),
            NumeroMesa = reader.GetString(reader.GetOrdinal("NumeroMesa")),
            NombreSalon = reader.IsDBNull(reader.GetOrdinal("NombreSalon")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreSalon")),
            NombreCliente = reader.IsDBNull(reader.GetOrdinal("NombreCliente")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreCliente")),
            NombreUsuario = reader.IsDBNull(reader.GetOrdinal("NombreUsuario")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreUsuario"))
        };
    }
}

public class DetalleVentasDAL : IDetalleVentasDAL
{
    private readonly IConfiguration _configuration;

    public DetalleVentasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<List<DetalleVenta>> GetByIdVenta(int idVenta, int idEmpresa, int idSucursal)
    {
        var detalles = new List<DetalleVenta>();

        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")!);
        await connection.OpenAsync();

        var sql = @"
            SELECT dv.ID_VENTA, dv.ID_PRODUCTO, dv.CANTIDAD, dv.IMPORTE, dv.COMENTARIO,
                   p.NOMBRE AS NombreProducto
            FROM DETALLE_VTAS dv
            INNER JOIN PRODUCTOS p ON dv.ID_PRODUCTO = p.ID AND dv.ID_EMPRESA = p.ID_EMPRESA
            WHERE dv.ID_VENTA = @IdVenta
              AND dv.id_empresa = @IdEmpresa
              AND dv.id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            detalles.Add(new DetalleVenta
            {
                IdVenta = reader.GetInt32(reader.GetOrdinal("ID_VENTA")),
                IdProducto = reader.GetInt32(reader.GetOrdinal("ID_PRODUCTO")),
                Cantidad = Convert.ToDecimal(reader.GetValue(reader.GetOrdinal("CANTIDAD"))),
                Importe = Convert.ToDecimal(reader.GetValue(reader.GetOrdinal("IMPORTE"))),
                Observaciones = reader.IsDBNull(reader.GetOrdinal("COMENTARIO")) ? null : reader.GetString(reader.GetOrdinal("COMENTARIO")),
                NombreProducto = reader.GetString(reader.GetOrdinal("NombreProducto"))
            });
        }

        return detalles;
    }

    public async Task InsertBatch(List<DetalleVenta> detalles, int idVenta, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO DETALLE_VTAS (ID_VENTA, ID_PRODUCTO, CANTIDAD, IMPORTE, COMENTARIO, id_empresa, id_sucursal)
            VALUES (@IdVenta, @IdProducto, @Cantidad, @Importe, @Observaciones, @IdEmpresa, @IdSucursal)";

        foreach (var detalle in detalles)
        {
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@IdVenta", idVenta);
            command.Parameters.AddWithValue("@IdProducto", detalle.IdProducto);
            command.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
            command.Parameters.AddWithValue("@Importe", detalle.Importe);
            command.Parameters.AddWithValue("@Observaciones", string.IsNullOrEmpty(detalle.Observaciones) ? (object)DBNull.Value : detalle.Observaciones);
            command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            command.Parameters.AddWithValue("@IdSucursal", idSucursal);

            await command.ExecuteNonQueryAsync();
        }
    }
}

public class PagosVentaDAL : IPagosVentaDAL
{
    private readonly IConfiguration _configuration;

    public PagosVentaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<List<PagoVenta>> GetByIdVenta(int idVenta, int idEmpresa, int idSucursal)
    {
        var pagos = new List<PagoVenta>();

        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")!);
        await connection.OpenAsync();

        var sql = @"
            SELECT p.ID, p.ID_FACTURA, p.ID_PLAN_PAGO, p.MEDIO_PAGO, p.PLAN_PAGO,
                   p.MONTO, p.FECHA, p.USUARIO, p.ID_EMPRESA, p.ID_SUCURSAL, p.NRO_CUPON
            FROM TB_PAGOS_X_FACTURA p
            WHERE p.ID_FACTURA = @IdVenta
              AND p.ID_EMPRESA = @IdEmpresa
              AND p.ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            pagos.Add(new PagoVenta
            {
                IdPago = reader.GetInt32(reader.GetOrdinal("ID")),
                IdVenta = reader.GetInt32(reader.GetOrdinal("ID_FACTURA")),
                IdMedioPago = reader.IsDBNull(reader.GetOrdinal("ID_PLAN_PAGO")) ? 0 : reader.GetInt32(reader.GetOrdinal("ID_PLAN_PAGO")),
                Importe = reader.GetDecimal(reader.GetOrdinal("MONTO")),
                NumeroCupon = reader.IsDBNull(reader.GetOrdinal("NRO_CUPON")) ? null : reader.GetString(reader.GetOrdinal("NRO_CUPON")),
                FechaPago = reader.GetDateTime(reader.GetOrdinal("FECHA")),
                NombreMedioPago = reader.IsDBNull(reader.GetOrdinal("MEDIO_PAGO")) ? string.Empty : reader.GetString(reader.GetOrdinal("MEDIO_PAGO"))
            });
        }

        return pagos;
    }

    public async Task Insert(PagoVenta pago, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO TB_PAGOS_X_FACTURA (ID_FACTURA, ID_PLAN_PAGO, MONTO, NRO_CUPON, FECHA, ID_EMPRESA, ID_SUCURSAL)
            VALUES (@IdVenta, @IdMedioPago, @Importe, @NumeroCupon, @FechaPago, @IdEmpresa, @IdSucursal);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdVenta", pago.IdVenta);
        command.Parameters.AddWithValue("@IdMedioPago", pago.IdMedioPago);
        command.Parameters.AddWithValue("@Importe", pago.Importe);
        command.Parameters.AddWithValue("@NumeroCupon", string.IsNullOrEmpty(pago.NumeroCupon) ? (object)DBNull.Value : pago.NumeroCupon);
        command.Parameters.AddWithValue("@FechaPago", pago.FechaPago);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        var id = await command.ExecuteScalarAsync();
        pago.IdPago = Convert.ToInt32(id);
    }
}


