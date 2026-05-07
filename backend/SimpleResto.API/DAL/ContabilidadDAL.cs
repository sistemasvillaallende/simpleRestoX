using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

// ============================================
// DAL - MÓDULO DE CONTABILIDAD
// ============================================

public interface ITipoCuentaDAL
{
    Task<List<TipoCuenta>> GetAll();
    Task<TipoCuenta?> GetByPk(int id);
}

public interface IPlanCuentasDAL
{
    Task<List<PlanCuenta>> GetByEmpresa(int idEmpresa);
    Task<PlanCuenta?> GetByPk(int idCuenta, int idEmpresa);
    Task<List<PlanCuenta>> GetImputables(int idEmpresa);
}

public interface IGrupoCuentasDAL
{
    Task<List<GrupoCuenta>> GetByEmpresa(int idEmpresa);
    Task<GrupoCuenta?> GetByPk(int idGrupo, int idEmpresa);
}

public interface ITipoMovimientoCuentaDAL
{
    Task<List<TipoMovimientoCuenta>> GetAll();
    Task<TipoMovimientoCuenta?> GetByPk(int id);
}

public interface IMovimientosCuentaDAL
{
    Task<List<MovimientoCuenta>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta);
    Task<List<MovimientoCuenta>> GetByCuenta(int idCuenta, int idEmpresa, DateTime fechaDesde, DateTime fechaHasta);
    Task<int> Insert(MovimientoCuenta movimiento, SqlConnection connection, SqlTransaction transaction);
}

public interface ILotesFacturaDAL
{
    Task<List<LoteFactura>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta);
    Task<LoteFactura?> GetByPk(int idLote, int idEmpresa, int idSucursal);
}

// ============================================
// IMPLEMENTACIONES
// ============================================

public class TipoCuentaDAL : ITipoCuentaDAL
{
    private readonly IConfiguration _configuration;

    public TipoCuentaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<TipoCuenta>> GetAll()
    {
        var tipos = new List<TipoCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT IdTipoCuenta, Descripcion, Activo FROM TIPO_CUENTA WHERE Activo = 1 ORDER BY Descripcion";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tipos.Add(new TipoCuenta
            {
                IdTipoCuenta = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                Activo = reader.GetBoolean(2)
            });
        }

        return tipos;
    }

    public async Task<TipoCuenta?> GetByPk(int id)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT IdTipoCuenta, Descripcion, Activo FROM TIPO_CUENTA WHERE IdTipoCuenta = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new TipoCuenta
            {
                IdTipoCuenta = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                Activo = reader.GetBoolean(2)
            };
        }

        return null;
    }
}

public class PlanCuentasDAL : IPlanCuentasDAL
{
    private readonly IConfiguration _configuration;

    public PlanCuentasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<PlanCuenta>> GetByEmpresa(int idEmpresa)
    {
        var cuentas = new List<PlanCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdCuenta, IdEmpresa, Codigo, Descripcion, IdTipoCuenta, Imputable, Activo
            FROM PLAN_CUENTAS
            WHERE IdEmpresa = @IdEmpresa AND Activo = 1
            ORDER BY Codigo";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            cuentas.Add(new PlanCuenta
            {
                IdCuenta = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Codigo = reader.GetString(2),
                Descripcion = reader.GetString(3),
                IdTipoCuenta = reader.GetInt32(4),
                Imputable = reader.GetBoolean(5),
                Activo = reader.GetBoolean(6)
            });
        }

        return cuentas;
    }

    public async Task<PlanCuenta?> GetByPk(int idCuenta, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdCuenta, IdEmpresa, Codigo, Descripcion, IdTipoCuenta, Imputable, Activo
            FROM PLAN_CUENTAS
            WHERE IdCuenta = @IdCuenta AND IdEmpresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCuenta", idCuenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new PlanCuenta
            {
                IdCuenta = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Codigo = reader.GetString(2),
                Descripcion = reader.GetString(3),
                IdTipoCuenta = reader.GetInt32(4),
                Imputable = reader.GetBoolean(5),
                Activo = reader.GetBoolean(6)
            };
        }

        return null;
    }

    public async Task<List<PlanCuenta>> GetImputables(int idEmpresa)
    {
        var cuentas = new List<PlanCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdCuenta, IdEmpresa, Codigo, Descripcion, IdTipoCuenta, Imputable, Activo
            FROM PLAN_CUENTAS
            WHERE IdEmpresa = @IdEmpresa AND Activo = 1 AND Imputable = 1
            ORDER BY Codigo";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            cuentas.Add(new PlanCuenta
            {
                IdCuenta = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Codigo = reader.GetString(2),
                Descripcion = reader.GetString(3),
                IdTipoCuenta = reader.GetInt32(4),
                Imputable = reader.GetBoolean(5),
                Activo = reader.GetBoolean(6)
            });
        }

        return cuentas;
    }
}

public class GrupoCuentasDAL : IGrupoCuentasDAL
{
    private readonly IConfiguration _configuration;

    public GrupoCuentasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<GrupoCuenta>> GetByEmpresa(int idEmpresa)
    {
        var grupos = new List<GrupoCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdGrupo, IdEmpresa, Nombre, Descripcion, Activo
            FROM GRUPO_CUENTAS
            WHERE IdEmpresa = @IdEmpresa AND Activo = 1
            ORDER BY Nombre";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            grupos.Add(new GrupoCuenta
            {
                IdGrupo = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Nombre = reader.GetString(2),
                Descripcion = reader.GetString(3),
                Activo = reader.GetBoolean(4)
            });
        }

        return grupos;
    }

    public async Task<GrupoCuenta?> GetByPk(int idGrupo, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdGrupo, IdEmpresa, Nombre, Descripcion, Activo
            FROM GRUPO_CUENTAS
            WHERE IdGrupo = @IdGrupo AND IdEmpresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdGrupo", idGrupo);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new GrupoCuenta
            {
                IdGrupo = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Nombre = reader.GetString(2),
                Descripcion = reader.GetString(3),
                Activo = reader.GetBoolean(4)
            };
        }

        return null;
    }
}

public class TipoMovimientoCuentaDAL : ITipoMovimientoCuentaDAL
{
    private readonly IConfiguration _configuration;

    public TipoMovimientoCuentaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<TipoMovimientoCuenta>> GetAll()
    {
        var tipos = new List<TipoMovimientoCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdTipoMovimiento, Descripcion, TipoOperacion, Activo
            FROM TIPOS_MOVIMIENTOS_CUENTAS
            WHERE Activo = 1
            ORDER BY Descripcion";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tipos.Add(new TipoMovimientoCuenta
            {
                IdTipoMovimiento = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                TipoOperacion = reader.GetString(2),
                Activo = reader.GetBoolean(3)
            });
        }

        return tipos;
    }

    public async Task<TipoMovimientoCuenta?> GetByPk(int id)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdTipoMovimiento, Descripcion, TipoOperacion, Activo
            FROM TIPOS_MOVIMIENTOS_CUENTAS
            WHERE IdTipoMovimiento = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new TipoMovimientoCuenta
            {
                IdTipoMovimiento = reader.GetInt32(0),
                Descripcion = reader.GetString(1),
                TipoOperacion = reader.GetString(2),
                Activo = reader.GetBoolean(3)
            };
        }

        return null;
    }
}

public class MovimientosCuentaDAL : IMovimientosCuentaDAL
{
    private readonly IConfiguration _configuration;

    public MovimientosCuentaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<MovimientoCuenta>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta)
    {
        var movimientos = new List<MovimientoCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT m.IdMovimiento, m.IdEmpresa, m.IdSucursal, m.IdCuenta, m.IdTipoMovimiento,
                   m.FechaMovimiento, m.Importe, m.Concepto, m.IdUsuario,
                   pc.Descripcion AS NombreCuenta, tm.Descripcion AS TipoMovimientoDesc
            FROM MOVIMIENTOS_CUENTAS m
            INNER JOIN PLAN_CUENTAS pc ON m.IdCuenta = pc.IdCuenta AND m.IdEmpresa = pc.IdEmpresa
            INNER JOIN TIPOS_MOVIMIENTOS_CUENTAS tm ON m.IdTipoMovimiento = tm.IdTipoMovimiento
            WHERE m.IdEmpresa = @IdEmpresa 
              AND m.IdSucursal = @IdSucursal
              AND m.FechaMovimiento >= @FechaDesde
              AND m.FechaMovimiento < @FechaHasta
            ORDER BY m.FechaMovimiento DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@FechaDesde", fechaDesde);
        command.Parameters.AddWithValue("@FechaHasta", fechaHasta.AddDays(1));

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            movimientos.Add(new MovimientoCuenta
            {
                IdMovimiento = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdCuenta = reader.GetInt32(3),
                IdTipoMovimiento = reader.GetInt32(4),
                FechaMovimiento = reader.GetDateTime(5),
                Importe = reader.GetDecimal(6),
                Concepto = reader.GetString(7),
                IdUsuario = reader.GetInt32(8),
                NombreCuenta = reader.GetString(9),
                TipoMovimientoDesc = reader.GetString(10)
            });
        }

        return movimientos;
    }

    public async Task<List<MovimientoCuenta>> GetByCuenta(int idCuenta, int idEmpresa, DateTime fechaDesde, DateTime fechaHasta)
    {
        var movimientos = new List<MovimientoCuenta>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT m.IdMovimiento, m.IdEmpresa, m.IdSucursal, m.IdCuenta, m.IdTipoMovimiento,
                   m.FechaMovimiento, m.Importe, m.Concepto, m.IdUsuario,
                   pc.Descripcion AS NombreCuenta, tm.Descripcion AS TipoMovimientoDesc
            FROM MOVIMIENTOS_CUENTAS m
            INNER JOIN PLAN_CUENTAS pc ON m.IdCuenta = pc.IdCuenta AND m.IdEmpresa = pc.IdEmpresa
            INNER JOIN TIPOS_MOVIMIENTOS_CUENTAS tm ON m.IdTipoMovimiento = tm.IdTipoMovimiento
            WHERE m.IdCuenta = @IdCuenta 
              AND m.IdEmpresa = @IdEmpresa
              AND m.FechaMovimiento >= @FechaDesde
              AND m.FechaMovimiento < @FechaHasta
            ORDER BY m.FechaMovimiento DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCuenta", idCuenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@FechaDesde", fechaDesde);
        command.Parameters.AddWithValue("@FechaHasta", fechaHasta.AddDays(1));

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            movimientos.Add(new MovimientoCuenta
            {
                IdMovimiento = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdCuenta = reader.GetInt32(3),
                IdTipoMovimiento = reader.GetInt32(4),
                FechaMovimiento = reader.GetDateTime(5),
                Importe = reader.GetDecimal(6),
                Concepto = reader.GetString(7),
                IdUsuario = reader.GetInt32(8),
                NombreCuenta = reader.GetString(9),
                TipoMovimientoDesc = reader.GetString(10)
            });
        }

        return movimientos;
    }

    public async Task<int> Insert(MovimientoCuenta movimiento, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO MOVIMIENTOS_CUENTAS 
            (IdEmpresa, IdSucursal, IdCuenta, IdTipoMovimiento, FechaMovimiento, 
             Importe, Concepto, IdUsuario)
            VALUES 
            (@IdEmpresa, @IdSucursal, @IdCuenta, @IdTipoMovimiento, @FechaMovimiento,
             @Importe, @Concepto, @IdUsuario);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdEmpresa", movimiento.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", movimiento.IdSucursal);
        command.Parameters.AddWithValue("@IdCuenta", movimiento.IdCuenta);
        command.Parameters.AddWithValue("@IdTipoMovimiento", movimiento.IdTipoMovimiento);
        command.Parameters.AddWithValue("@FechaMovimiento", movimiento.FechaMovimiento);
        command.Parameters.AddWithValue("@Importe", movimiento.Importe);
        command.Parameters.AddWithValue("@Concepto", movimiento.Concepto);
        command.Parameters.AddWithValue("@IdUsuario", movimiento.IdUsuario);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }
}

public class LotesFacturaDAL : ILotesFacturaDAL
{
    private readonly IConfiguration _configuration;

    public LotesFacturaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<LoteFactura>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta)
    {
        var lotes = new List<LoteFactura>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdLote, IdEmpresa, IdSucursal, FechaLote, CantidadComprobantes, 
                   ImporteTotal, Procesado, FechaProceso, Observaciones
            FROM LOTE_FACTURA
            WHERE IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal
              AND FechaLote >= @FechaDesde
              AND FechaLote < @FechaHasta
            ORDER BY FechaLote DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@FechaDesde", fechaDesde);
        command.Parameters.AddWithValue("@FechaHasta", fechaHasta.AddDays(1));

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lotes.Add(new LoteFactura
            {
                IdLote = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                FechaLote = reader.GetDateTime(3),
                CantidadComprobantes = reader.GetInt32(4),
                ImporteTotal = reader.GetDecimal(5),
                Procesado = reader.GetBoolean(6),
                FechaProceso = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                Observaciones = reader.IsDBNull(8) ? null : reader.GetString(8)
            });
        }

        return lotes;
    }

    public async Task<LoteFactura?> GetByPk(int idLote, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdLote, IdEmpresa, IdSucursal, FechaLote, CantidadComprobantes, 
                   ImporteTotal, Procesado, FechaProceso, Observaciones
            FROM LOTE_FACTURA
            WHERE IdLote = @IdLote 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdLote", idLote);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new LoteFactura
            {
                IdLote = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                FechaLote = reader.GetDateTime(3),
                CantidadComprobantes = reader.GetInt32(4),
                ImporteTotal = reader.GetDecimal(5),
                Procesado = reader.GetBoolean(6),
                FechaProceso = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                Observaciones = reader.IsDBNull(8) ? null : reader.GetString(8)
            };
        }

        return null;
    }
}
