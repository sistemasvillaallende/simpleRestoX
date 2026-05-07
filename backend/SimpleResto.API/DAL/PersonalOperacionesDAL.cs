using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

// ============================================
// DAL - PERSONAL Y OPERACIONES
// ============================================

public interface ICamarerosDAL
{
    Task<List<Camarero>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal);
    Task<Camarero?> GetByPk(int idCamarero, int idEmpresa, int idSucursal);
    Task<int> Insert(Camarero camarero);
    Task Update(Camarero camarero);
    Task Delete(int idCamarero, int idEmpresa, int idSucursal);
}

public interface IDescuentosDAL
{
    Task<List<Descuento>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal);
    Task<Descuento?> GetByPk(int idDescuento, int idEmpresa, int idSucursal);
    Task<Descuento?> GetByIdComanda(int idComanda, int idEmpresa, int idSucursal);
    Task<Descuento?> GetByIdVenta(int idVenta, int idEmpresa, int idSucursal);
    Task<int> Insert(Descuento descuento, SqlConnection connection, SqlTransaction transaction);
}

public interface IPlanillaCajaDAL
{
    Task<List<PlanillaCaja>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta);
    Task<PlanillaCaja?> GetByPk(int idPlanilla, int idEmpresa, int idSucursal);
    Task<PlanillaCaja?> GetAbierta(int idUsuario, int idEmpresa, int idSucursal);
    Task<int> AbrirCaja(PlanillaCaja planilla);
    Task CerrarCaja(int idPlanilla, decimal montoFinal, decimal diferencia, string? observaciones, int idEmpresa, int idSucursal);
}

// ============================================
// IMPLEMENTACIONES
// ============================================

public class CamarerosDAL : ICamarerosDAL
{
    private readonly IConfiguration _configuration;

    public CamarerosDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Camarero>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal)
    {
        var camareros = new List<Camarero>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID_CAMARERO, IdEmpresa, IdSucursal, NOMBRE, DOMICILIO, CELULAR, 
                   EMAIL, TEL_CONTACTO, ACTIVO, FECHA_ALTA, FECHA_BAJA
            FROM CAMAREROS
            WHERE IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal 
              AND ACTIVO = 1
            ORDER BY NOMBRE";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            camareros.Add(MapCamarero(reader));
        }

        return camareros;
    }

    public async Task<Camarero?> GetByPk(int idCamarero, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID_CAMARERO, IdEmpresa, IdSucursal, NOMBRE, DOMICILIO, CELULAR, 
                   EMAIL, TEL_CONTACTO, ACTIVO, FECHA_ALTA, FECHA_BAJA
            FROM CAMAREROS
            WHERE ID_CAMARERO = @IdCamarero 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCamarero", idCamarero);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapCamarero(reader);
        }

        return null;
    }

    public async Task<int> Insert(Camarero camarero)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO CAMAREROS 
            (IdEmpresa, IdSucursal, NOMBRE, DOMICILIO, CELULAR, EMAIL, TEL_CONTACTO, ACTIVO, FECHA_ALTA)
            VALUES 
            (@IdEmpresa, @IdSucursal, @Nombre, @Domicilio, @Celular, @Email, @TelContacto, @Activo, GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", camarero.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", camarero.IdSucursal);
        command.Parameters.AddWithValue("@Nombre", camarero.Nombre);
        command.Parameters.AddWithValue("@Domicilio", string.IsNullOrEmpty(camarero.Domicilio) ? (object)DBNull.Value : camarero.Domicilio);
        command.Parameters.AddWithValue("@Celular", string.IsNullOrEmpty(camarero.Celular) ? (object)DBNull.Value : camarero.Celular);
        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(camarero.Email) ? (object)DBNull.Value : camarero.Email);
        command.Parameters.AddWithValue("@TelContacto", string.IsNullOrEmpty(camarero.TelefonoContacto) ? (object)DBNull.Value : camarero.TelefonoContacto);
        command.Parameters.AddWithValue("@Activo", camarero.Activo);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task Update(Camarero camarero)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE CAMAREROS SET
                NOMBRE = @Nombre,
                DOMICILIO = @Domicilio,
                CELULAR = @Celular,
                EMAIL = @Email,
                TEL_CONTACTO = @TelContacto,
                ACTIVO = @Activo
            WHERE ID_CAMARERO = @IdCamarero 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCamarero", camarero.IdCamarero);
        command.Parameters.AddWithValue("@IdEmpresa", camarero.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", camarero.IdSucursal);
        command.Parameters.AddWithValue("@Nombre", camarero.Nombre);
        command.Parameters.AddWithValue("@Domicilio", string.IsNullOrEmpty(camarero.Domicilio) ? (object)DBNull.Value : camarero.Domicilio);
        command.Parameters.AddWithValue("@Celular", string.IsNullOrEmpty(camarero.Celular) ? (object)DBNull.Value : camarero.Celular);
        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(camarero.Email) ? (object)DBNull.Value : camarero.Email);
        command.Parameters.AddWithValue("@TelContacto", string.IsNullOrEmpty(camarero.TelefonoContacto) ? (object)DBNull.Value : camarero.TelefonoContacto);
        command.Parameters.AddWithValue("@Activo", camarero.Activo);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Delete(int idCamarero, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE CAMAREROS SET 
                ACTIVO = 0,
                FECHA_BAJA = GETDATE()
            WHERE ID_CAMARERO = @IdCamarero 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCamarero", idCamarero);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    private Camarero MapCamarero(SqlDataReader reader)
    {
        return new Camarero
        {
            IdCamarero = reader.GetInt32(0),
            IdEmpresa = reader.GetInt32(1),
            IdSucursal = reader.GetInt32(2),
            Nombre = reader.GetString(3),
            Domicilio = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
            Celular = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
            Email = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
            TelefonoContacto = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
            Activo = reader.GetBoolean(8),
            FechaAlta = reader.GetDateTime(9),
            FechaBaja = reader.IsDBNull(10) ? null : reader.GetDateTime(10)
        };
    }
}

public class DescuentosDAL : IDescuentosDAL
{
    private readonly IConfiguration _configuration;

    public DescuentosDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Descuento>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal)
    {
        var descuentos = new List<Descuento>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT id_descuento, IdEmpresa, ID_SUCURSAL, fecha_descuento, id_comanda, id_venta,
                   opcion, tipo, total, descuento, montodescuento, montofinal, 
                   usuario, id_cupon, observaciones
            FROM DESCUENTOS
            WHERE IdEmpresa = @IdEmpresa AND ID_SUCURSAL = @IdSucursal
            ORDER BY fecha_descuento DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            descuentos.Add(MapDescuento(reader));
        }

        return descuentos;
    }

    public async Task<Descuento?> GetByPk(int idDescuento, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT id_descuento, IdEmpresa, ID_SUCURSAL, fecha_descuento, id_comanda, id_venta,
                   opcion, tipo, total, descuento, montodescuento, montofinal, 
                   usuario, id_cupon, observaciones
            FROM DESCUENTOS
            WHERE id_descuento = @IdDescuento 
              AND IdEmpresa = @IdEmpresa 
              AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdDescuento", idDescuento);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapDescuento(reader);
        }

        return null;
    }

    public async Task<Descuento?> GetByIdComanda(int idComanda, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT id_descuento, IdEmpresa, ID_SUCURSAL, fecha_descuento, id_comanda, id_venta,
                   opcion, tipo, total, descuento, montodescuento, montofinal, 
                   usuario, id_cupon, observaciones
            FROM DESCUENTOS
            WHERE id_comanda = @IdComanda 
              AND IdEmpresa = @IdEmpresa 
              AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapDescuento(reader);
        }

        return null;
    }

    public async Task<Descuento?> GetByIdVenta(int idVenta, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT id_descuento, IdEmpresa, ID_SUCURSAL, fecha_descuento, id_comanda, id_venta,
                   opcion, tipo, total, descuento, montodescuento, montofinal, 
                   usuario, id_cupon, observaciones
            FROM DESCUENTOS
            WHERE id_venta = @IdVenta 
              AND IdEmpresa = @IdEmpresa 
              AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdVenta", idVenta);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapDescuento(reader);
        }

        return null;
    }

    public async Task<int> Insert(Descuento descuento, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO DESCUENTOS 
            (IdEmpresa, ID_SUCURSAL, fecha_descuento, id_comanda, id_venta, opcion, tipo, 
             total, descuento, montodescuento, montofinal, usuario, id_cupon, observaciones)
            VALUES 
            (@IdEmpresa, @IdSucursal, @FechaDescuento, @IdComanda, @IdVenta, @Opcion, @Tipo,
             @Total, @Descuento, @MontoDescuento, @MontoFinal, @Usuario, @IdCupon, @Observaciones);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdEmpresa", descuento.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", descuento.IdSucursal);
        command.Parameters.AddWithValue("@FechaDescuento", descuento.FechaDescuento);
        command.Parameters.AddWithValue("@IdComanda", descuento.IdComanda);
        command.Parameters.AddWithValue("@IdVenta", descuento.IdVenta.HasValue ? descuento.IdVenta.Value : (object)DBNull.Value);
        command.Parameters.AddWithValue("@Opcion", descuento.Opcion);
        command.Parameters.AddWithValue("@Tipo", descuento.Tipo);
        command.Parameters.AddWithValue("@Total", descuento.Total);
        command.Parameters.AddWithValue("@Descuento", descuento.PorcentajeDescuento);
        command.Parameters.AddWithValue("@MontoDescuento", descuento.MontoDescuento);
        command.Parameters.AddWithValue("@MontoFinal", descuento.MontoFinal);
        command.Parameters.AddWithValue("@Usuario", descuento.Usuario);
        command.Parameters.AddWithValue("@IdCupon", string.IsNullOrEmpty(descuento.IdCupon) ? (object)DBNull.Value : descuento.IdCupon);
        command.Parameters.AddWithValue("@Observaciones", string.IsNullOrEmpty(descuento.Observaciones) ? (object)DBNull.Value : descuento.Observaciones);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    private Descuento MapDescuento(SqlDataReader reader)
    {
        return new Descuento
        {
            IdDescuento = reader.GetInt32(0),
            IdEmpresa = reader.GetInt32(1),
            IdSucursal = reader.GetInt32(2),
            FechaDescuento = reader.GetDateTime(3),
            IdComanda = reader.GetInt32(4),
            IdVenta = reader.IsDBNull(5) ? null : reader.GetInt32(5),
            Opcion = reader.GetInt16(6),
            Tipo = reader.GetInt16(7),
            Total = reader.GetDecimal(8),
            PorcentajeDescuento = reader.GetDecimal(9),
            MontoDescuento = reader.GetDecimal(10),
            MontoFinal = reader.GetDecimal(11),
            Usuario = reader.GetString(12),
            IdCupon = reader.IsDBNull(13) ? null : reader.GetString(13),
            Observaciones = reader.IsDBNull(14) ? null : reader.GetString(14)
        };
    }
}

public class PlanillaCajaDAL : IPlanillaCajaDAL
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<PlanillaCajaDAL> _logger;

    public PlanillaCajaDAL(IConfiguration configuration, ILogger<PlanillaCajaDAL> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<PlanillaCaja>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal, DateTime fechaDesde, DateTime fechaHasta)
    {
        var planillas = new List<PlanillaCaja>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT p.IdPlanilla, p.IdEmpresa, p.IdSucursal, p.IdUsuario, p.FechaApertura, 
                   p.FechaCierre, p.MontoInicial, p.TotalVentas, p.TotalEfectivo, 
                   p.TotalTarjetas, p.TotalOtros, p.MontoFinal, p.Diferencia, 
                   p.Cerrada, p.Observaciones, u.NombreCompleto
            FROM PLANILLA_CAJA p
            INNER JOIN USUARIOS u ON p.IdUsuario = u.IdUsuario 
                AND p.IdEmpresa = u.IdEmpresa
            WHERE p.IdEmpresa = @IdEmpresa 
              AND p.IdSucursal = @IdSucursal
              AND p.FechaApertura >= @FechaDesde
              AND p.FechaApertura < @FechaHasta
            ORDER BY p.FechaApertura DESC";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@FechaDesde", fechaDesde);
        command.Parameters.AddWithValue("@FechaHasta", fechaHasta.AddDays(1));

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            planillas.Add(MapPlanillaCaja(reader));
        }

        return planillas;
    }

    public async Task<PlanillaCaja?> GetByPk(int idPlanilla, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT p.IdPlanilla, p.IdEmpresa, p.IdSucursal, p.IdUsuario, p.FechaApertura, 
                   p.FechaCierre, p.MontoInicial, p.TotalVentas, p.TotalEfectivo, 
                   p.TotalTarjetas, p.TotalOtros, p.MontoFinal, p.Diferencia, 
                   p.Cerrada, p.Observaciones, u.NombreCompleto
            FROM PLANILLA_CAJA p
            INNER JOIN USUARIOS u ON p.IdUsuario = u.IdUsuario 
                AND p.IdEmpresa = u.IdEmpresa
            WHERE p.IdPlanilla = @IdPlanilla 
              AND p.IdEmpresa = @IdEmpresa 
              AND p.IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdPlanilla", idPlanilla);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapPlanillaCaja(reader);
        }

        return null;
    }

    public async Task<PlanillaCaja?> GetAbierta(int idUsuario, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT p.IdPlanilla, p.IdEmpresa, p.IdSucursal, p.IdUsuario, p.FechaApertura, 
                   p.FechaCierre, p.MontoInicial, p.TotalVentas, p.TotalEfectivo, 
                   p.TotalTarjetas, p.TotalOtros, p.MontoFinal, p.Diferencia, 
                   p.Cerrada, p.Observaciones, u.NombreCompleto
            FROM PLANILLA_CAJA p
            INNER JOIN USUARIOS u ON p.IdUsuario = u.IdUsuario 
                AND p.IdEmpresa = u.IdEmpresa
            WHERE p.IdUsuario = @IdUsuario 
              AND p.IdEmpresa = @IdEmpresa 
              AND p.IdSucursal = @IdSucursal
              AND p.Cerrada = 0";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapPlanillaCaja(reader);
        }

        return null;
    }

    public async Task<int> AbrirCaja(PlanillaCaja planilla)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO PLANILLA_CAJA 
            (IdEmpresa, IdSucursal, IdUsuario, FechaApertura, MontoInicial, Cerrada)
            VALUES 
            (@IdEmpresa, @IdSucursal, @IdUsuario, GETDATE(), @MontoInicial, 0);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", planilla.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", planilla.IdSucursal);
        command.Parameters.AddWithValue("@IdUsuario", planilla.IdUsuario);
        command.Parameters.AddWithValue("@MontoInicial", planilla.MontoInicial);

        var id = await command.ExecuteScalarAsync();
        _logger.LogInformation("✅ Caja abierta - Usuario: {IdUsuario}, Monto Inicial: {Monto}", 
            planilla.IdUsuario, planilla.MontoInicial);
        
        return Convert.ToInt32(id);
    }

    public async Task CerrarCaja(int idPlanilla, decimal montoFinal, decimal diferencia, string? observaciones, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE PLANILLA_CAJA SET
                FechaCierre = GETDATE(),
                MontoFinal = @MontoFinal,
                Diferencia = @Diferencia,
                Observaciones = @Observaciones,
                Cerrada = 1
            WHERE IdPlanilla = @IdPlanilla 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdPlanilla", idPlanilla);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@MontoFinal", montoFinal);
        command.Parameters.AddWithValue("@Diferencia", diferencia);
        command.Parameters.AddWithValue("@Observaciones", string.IsNullOrEmpty(observaciones) ? (object)DBNull.Value : observaciones);

        await command.ExecuteNonQueryAsync();
        
        _logger.LogInformation("✅ Caja cerrada - ID: {IdPlanilla}, Monto Final: {MontoFinal}, Diferencia: {Diferencia}", 
            idPlanilla, montoFinal, diferencia);
    }

    private PlanillaCaja MapPlanillaCaja(SqlDataReader reader)
    {
        return new PlanillaCaja
        {
            IdPlanilla = reader.GetInt32(0),
            IdEmpresa = reader.GetInt32(1),
            IdSucursal = reader.GetInt32(2),
            IdUsuario = reader.GetInt32(3),
            FechaApertura = reader.GetDateTime(4),
            FechaCierre = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
            MontoInicial = reader.GetDecimal(6),
            TotalVentas = reader.GetDecimal(7),
            TotalEfectivo = reader.GetDecimal(8),
            TotalTarjetas = reader.GetDecimal(9),
            TotalOtros = reader.GetDecimal(10),
            MontoFinal = reader.GetDecimal(11),
            Diferencia = reader.GetDecimal(12),
            Cerrada = reader.GetBoolean(13),
            Observaciones = reader.IsDBNull(14) ? null : reader.GetString(14),
            NombreUsuario = reader.GetString(15)
        };
    }
}
