using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

// ============================================
// DAL - CATÁLOGOS DE REFERENCIA
// ============================================

public interface IPaisesDAL
{
    Task<List<Pais>> GetAll();
    Task<Pais?> GetByPk(int id);
}

public interface IProvinciasDAL
{
    Task<List<Provincia>> GetByPais(int idPais);
    Task<Provincia?> GetByPk(int idProvincia);
}

public interface ICondicionIvaDAL
{
    Task<List<CondicionIva>> GetAll();
    Task<CondicionIva?> GetByPk(int id);
    Task<int> Insert(CondicionIva condicion);
    Task Update(CondicionIva condicion);
}

public interface ITiposComprobanteDAL
{
    Task<List<TipoComprobante>> GetAll();
    Task<TipoComprobante?> GetByPk(int id);
}

// ============================================
// IMPLEMENTACIONES
// ============================================

public class PaisesDAL : IPaisesDAL
{
    private readonly IConfiguration _configuration;

    public PaisesDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Pais>> GetAll()
    {
        var paises = new List<Pais>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT id, code, iso3166a1, iso3166a2, nombre FROM paises ORDER BY nombre";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            paises.Add(new Pais
            {
                Id = reader.GetInt32(0),
                Code = reader.GetInt32(1),
                Iso3166A1 = reader.GetString(2),
                Iso3166A2 = reader.GetString(3),
                Nombre = reader.GetString(4)
            });
        }

        return paises;
    }

    public async Task<Pais?> GetByPk(int id)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT id, code, iso3166a1, iso3166a2, nombre FROM paises WHERE id = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Pais
            {
                Id = reader.GetInt32(0),
                Code = reader.GetInt32(1),
                Iso3166A1 = reader.GetString(2),
                Iso3166A2 = reader.GetString(3),
                Nombre = reader.GetString(4)
            };
        }

        return null;
    }
}

public class ProvinciasDAL : IProvinciasDAL
{
    private readonly IConfiguration _configuration;

    public ProvinciasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Provincia>> GetByPais(int idPais)
    {
        var provincias = new List<Provincia>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT id_provincia, provincia, id_pais 
            FROM provincias 
            WHERE id_pais = @IdPais 
            ORDER BY provincia";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdPais", idPais);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            provincias.Add(new Provincia
            {
                IdProvincia = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                IdPais = reader.GetInt32(2)
            });
        }

        return provincias;
    }

    public async Task<Provincia?> GetByPk(int idProvincia)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT id_provincia, provincia, id_pais FROM provincias WHERE id_provincia = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", idProvincia);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Provincia
            {
                IdProvincia = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                IdPais = reader.GetInt32(2)
            };
        }

        return null;
    }
}

public class CondicionIvaDAL : ICondicionIvaDAL
{
    private readonly IConfiguration _configuration;

    public CondicionIvaDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<CondicionIva>> GetAll()
    {
        var condiciones = new List<CondicionIva>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT ID, DESCRIPCION FROM CONDICION_IVA ORDER BY DESCRIPCION";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            condiciones.Add(new CondicionIva
            {
                Id = reader.GetInt32(0),
                Descripcion = reader.GetString(1)
            });
        }

        return condiciones;
    }

    public async Task<CondicionIva?> GetByPk(int id)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "SELECT ID, DESCRIPCION FROM CONDICION_IVA WHERE ID = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new CondicionIva
            {
                Id = reader.GetInt32(0),
                Descripcion = reader.GetString(1)
            };
        }

        return null;
    }

    public async Task<int> Insert(CondicionIva condicion)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO CONDICION_IVA (DESCRIPCION)
            VALUES (@Descripcion);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Descripcion", condicion.Descripcion);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task Update(CondicionIva condicion)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE CONDICION_IVA SET
                DESCRIPCION = @Descripcion
            WHERE ID = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", condicion.Id);
        command.Parameters.AddWithValue("@Descripcion", condicion.Descripcion);

        await command.ExecuteNonQueryAsync();
    }
}

public class TiposComprobanteDAL : ITiposComprobanteDAL
{
    private readonly IConfiguration _configuration;

    public TiposComprobanteDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<TipoComprobante>> GetAll()
    {
        var tipos = new List<TipoComprobante>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdTipoComprobante, Codigo, Descripcion, Activo
            FROM TIPOS_COMPROBANTES
            WHERE Activo = 1
            ORDER BY Codigo";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tipos.Add(new TipoComprobante
            {
                IdTipoComprobante = reader.GetInt32(0),
                Codigo = reader.GetString(1),
                Descripcion = reader.GetString(2),
                Activo = reader.GetBoolean(3)
            });
        }

        return tipos;
    }

    public async Task<TipoComprobante?> GetByPk(int id)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdTipoComprobante, Codigo, Descripcion, Activo
            FROM TIPOS_COMPROBANTES
            WHERE IdTipoComprobante = @Id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new TipoComprobante
            {
                IdTipoComprobante = reader.GetInt32(0),
                Codigo = reader.GetString(1),
                Descripcion = reader.GetString(2),
                Activo = reader.GetBoolean(3)
            };
        }

        return null;
    }
}
