using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

// ============================================
// DAL - TAGS Y CARACTERÍSTICAS
// ============================================

public interface ITagsProductoDAL
{
    Task<List<TagProducto>> GetByEmpresa(int idEmpresa);
    Task<TagProducto?> GetByPk(int idTag, int idEmpresa);
}

public interface ITagsComandaDAL
{
    Task<List<TagComanda>> GetByIdComanda(int idComanda, int idEmpresa, int idSucursal);
    Task<int> Insert(int idComanda, int idTag, SqlConnection connection, SqlTransaction transaction);
}

public interface ICocinasDAL
{
    Task<List<Cocina>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal);
    Task<Cocina?> GetByPk(int idCocina, int idEmpresa, int idSucursal);
}

public interface IMesasCajeroDAL
{
    Task<List<MesaCajero>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal);
    Task<List<MesaCajero>> GetByUsuario(int idUsuario, int idEmpresa, int idSucursal);
}

public interface IPlanesPagoDAL
{
    Task<List<PlanPago>> GetByEmpresa(int idEmpresa);
    Task<PlanPago?> GetByPk(int idPlan, int idEmpresa);
}

// ============================================
// IMPLEMENTACIONES
// ============================================

public class TagsProductoDAL : ITagsProductoDAL
{
    private readonly IConfiguration _configuration;

    public TagsProductoDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<TagProducto>> GetByEmpresa(int idEmpresa)
    {
        var tags = new List<TagProducto>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdTag, IdEmpresa, Nombre, Color, Activo
            FROM TAGS_PRODUCTOS
            WHERE IdEmpresa = @IdEmpresa AND Activo = 1
            ORDER BY Nombre";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tags.Add(new TagProducto
            {
                IdTag = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Nombre = reader.GetString(2),
                Color = reader.GetString(3),
                Activo = reader.GetBoolean(4)
            });
        }

        return tags;
    }

    public async Task<TagProducto?> GetByPk(int idTag, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdTag, IdEmpresa, Nombre, Color, Activo
            FROM TAGS_PRODUCTOS
            WHERE IdTag = @IdTag AND IdEmpresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdTag", idTag);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new TagProducto
            {
                IdTag = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Nombre = reader.GetString(2),
                Color = reader.GetString(3),
                Activo = reader.GetBoolean(4)
            };
        }

        return null;
    }
}

public class TagsComandaDAL : ITagsComandaDAL
{
    private readonly IConfiguration _configuration;

    public TagsComandaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<TagComanda>> GetByIdComanda(int idComanda, int idEmpresa, int idSucursal)
    {
        var tags = new List<TagComanda>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT tc.IdTagComanda, tc.IdComanda, tc.IdTag, tc.FechaAsignacion, tp.Nombre
            FROM TAGS_X_COMANDA tc
            INNER JOIN TAGS_PRODUCTOS tp ON tc.IdTag = tp.IdTag AND tc.IdEmpresa = tp.IdEmpresa
            INNER JOIN COMANDA c ON tc.IdComanda = c.IdComanda 
                AND tc.IdEmpresa = c.IdEmpresa 
                AND tc.IdSucursal = c.IdSucursal
            WHERE tc.IdComanda = @IdComanda 
              AND tc.IdEmpresa = @IdEmpresa 
              AND tc.IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tags.Add(new TagComanda
            {
                IdTagComanda = reader.GetInt32(0),
                IdComanda = reader.GetInt32(1),
                IdTag = reader.GetInt32(2),
                FechaAsignacion = reader.GetDateTime(3),
                NombreTag = reader.GetString(4)
            });
        }

        return tags;
    }

    public async Task<int> Insert(int idComanda, int idTag, SqlConnection connection, SqlTransaction transaction)
    {
        var sql = @"
            INSERT INTO TAGS_X_COMANDA (IdComanda, IdTag, FechaAsignacion, IdEmpresa, IdSucursal)
            SELECT @IdComanda, @IdTag, GETDATE(), IdEmpresa, IdSucursal
            FROM COMANDA WHERE IdComanda = @IdComanda;
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdTag", idTag);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }
}

public class CocinasDAL : ICocinasDAL
{
    private readonly IConfiguration _configuration;

    public CocinasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Cocina>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal)
    {
        var cocinas = new List<Cocina>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdCocina, IdEmpresa, IdSucursal, Nombre, IpImpresora, Puerto, Activo
            FROM COCINAS
            WHERE IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal 
              AND Activo = 1
            ORDER BY Nombre";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            cocinas.Add(new Cocina
            {
                IdCocina = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                Nombre = reader.GetString(3),
                IpImpresora = reader.GetString(4),
                Puerto = reader.GetInt32(5),
                Activo = reader.GetBoolean(6)
            });
        }

        return cocinas;
    }

    public async Task<Cocina?> GetByPk(int idCocina, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdCocina, IdEmpresa, IdSucursal, Nombre, IpImpresora, Puerto, Activo
            FROM COCINAS
            WHERE IdCocina = @IdCocina 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCocina", idCocina);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Cocina
            {
                IdCocina = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                Nombre = reader.GetString(3),
                IpImpresora = reader.GetString(4),
                Puerto = reader.GetInt32(5),
                Activo = reader.GetBoolean(6)
            };
        }

        return null;
    }
}

public class MesasCajeroDAL : IMesasCajeroDAL
{
    private readonly IConfiguration _configuration;

    public MesasCajeroDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<MesaCajero>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal)
    {
        var asignaciones = new List<MesaCajero>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT mc.IdMesaCajero, mc.IdEmpresa, mc.IdSucursal, mc.IdMesa, mc.IdUsuario, 
                   mc.FechaAsignacion, mc.Activo, m.NumeroMesa, u.NombreCompleto
            FROM MESAS_CAJERO mc
            INNER JOIN MESAS m ON mc.IdMesa = m.IdMesa 
                AND mc.IdEmpresa = m.IdEmpresa 
                AND mc.IdSucursal = m.IdSucursal
            INNER JOIN USUARIOS u ON mc.IdUsuario = u.IdUsuario 
                AND mc.IdEmpresa = u.IdEmpresa
            WHERE mc.IdEmpresa = @IdEmpresa 
              AND mc.IdSucursal = @IdSucursal 
              AND mc.Activo = 1";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            asignaciones.Add(new MesaCajero
            {
                IdMesaCajero = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdMesa = reader.GetInt32(3),
                IdUsuario = reader.GetInt32(4),
                FechaAsignacion = reader.GetDateTime(5),
                Activo = reader.GetBoolean(6),
                NumeroMesa = reader.GetString(7),
                NombreUsuario = reader.GetString(8)
            });
        }

        return asignaciones;
    }

    public async Task<List<MesaCajero>> GetByUsuario(int idUsuario, int idEmpresa, int idSucursal)
    {
        var asignaciones = new List<MesaCajero>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT mc.IdMesaCajero, mc.IdEmpresa, mc.IdSucursal, mc.IdMesa, mc.IdUsuario, 
                   mc.FechaAsignacion, mc.Activo, m.NumeroMesa, u.NombreCompleto
            FROM MESAS_CAJERO mc
            INNER JOIN MESAS m ON mc.IdMesa = m.IdMesa 
                AND mc.IdEmpresa = m.IdEmpresa 
                AND mc.IdSucursal = m.IdSucursal
            INNER JOIN USUARIOS u ON mc.IdUsuario = u.IdUsuario 
                AND mc.IdEmpresa = u.IdEmpresa
            WHERE mc.IdUsuario = @IdUsuario 
              AND mc.IdEmpresa = @IdEmpresa 
              AND mc.IdSucursal = @IdSucursal 
              AND mc.Activo = 1";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            asignaciones.Add(new MesaCajero
            {
                IdMesaCajero = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdMesa = reader.GetInt32(3),
                IdUsuario = reader.GetInt32(4),
                FechaAsignacion = reader.GetDateTime(5),
                Activo = reader.GetBoolean(6),
                NumeroMesa = reader.GetString(7),
                NombreUsuario = reader.GetString(8)
            });
        }

        return asignaciones;
    }
}

public class PlanesPagoDAL : IPlanesPagoDAL
{
    private readonly IConfiguration _configuration;

    public PlanesPagoDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<PlanPago>> GetByEmpresa(int idEmpresa)
    {
        var planes = new List<PlanPago>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID, DESCRIPCION, CANT_CUOTAS, RECARGO_CLIENTE, ACTIVO
            FROM TB_PLANES_PAGO
            WHERE ACTIVO = 1
            ORDER BY CANT_CUOTAS";

        using var command = new SqlCommand(sql, connection);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            planes.Add(new PlanPago
            {
                IdPlan = reader.GetInt32(reader.GetOrdinal("ID")),
                IdEmpresa = idEmpresa,
                Nombre = reader.GetString(reader.GetOrdinal("DESCRIPCION")),
                CantidadCuotas = reader.GetInt32(reader.GetOrdinal("CANT_CUOTAS")),
                PorcentajeInteres = reader.IsDBNull(reader.GetOrdinal("RECARGO_CLIENTE")) ? 0m : reader.GetDecimal(reader.GetOrdinal("RECARGO_CLIENTE")),
                Activo = reader.GetBoolean(reader.GetOrdinal("ACTIVO"))
            });
        }

        return planes;
    }

    public async Task<PlanPago?> GetByPk(int idPlan, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID, DESCRIPCION, CANT_CUOTAS, RECARGO_CLIENTE, ACTIVO
            FROM TB_PLANES_PAGO
            WHERE ID = @IdPlan";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdPlan", idPlan);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new PlanPago
            {
                IdPlan = reader.GetInt32(reader.GetOrdinal("ID")),
                IdEmpresa = idEmpresa,
                Nombre = reader.GetString(reader.GetOrdinal("DESCRIPCION")),
                CantidadCuotas = reader.GetInt32(reader.GetOrdinal("CANT_CUOTAS")),
                PorcentajeInteres = reader.IsDBNull(reader.GetOrdinal("RECARGO_CLIENTE")) ? 0m : reader.GetDecimal(reader.GetOrdinal("RECARGO_CLIENTE")),
                Activo = reader.GetBoolean(reader.GetOrdinal("ACTIVO"))
            };
        }

        return null;
    }
}
