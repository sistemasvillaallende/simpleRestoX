using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

// Columnas reales de PROVEEDORES (tabla legacy):
// PK: ID | RAZON_SOCIAL | NOMBRE_FANTASIA | CUIT | MAIL | TEL | LOCALIDAD | ACTIVO | FECHA_ALTA
// ID_EMPRESA fue agregada por migración (nullable int) para hacer la tabla multi-tenant

public interface IProveedoresDAL
{
    Task<List<ProveedorDTO>> GetByEmpresa(int idEmpresa, bool incluirInactivos);
    Task<ProveedorDTO?> GetByPk(int idProveedor, int idEmpresa);
    Task<int> Insert(int idEmpresa, UpsertProveedorRequest req);
    Task Update(int idProveedor, int idEmpresa, UpsertProveedorRequest req);
    Task Baja(int idProveedor, int idEmpresa);
}

public class ProveedoresDAL : IProveedoresDAL
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ProveedoresDAL> _logger;

    public ProveedoresDAL(IConfiguration configuration, ILogger<ProveedoresDAL> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    private static ProveedorDTO MapRow(SqlDataReader r) => new()
    {
        IdProveedor    = r.GetInt32(0),                          // ID
        RazonSocial    = r.GetString(1),                         // RAZON_SOCIAL
        NombreFantasia = r.IsDBNull(2) ? null : r.GetString(2),  // NOMBRE_FANTASIA
        CUIT           = r.IsDBNull(3) ? null : r.GetString(3),  // CUIT
        Email          = r.IsDBNull(4) ? null : r.GetString(4),  // MAIL
        Telefono       = r.IsDBNull(5) ? null : r.GetString(5),  // TEL
        Localidad      = r.IsDBNull(6) ? null : r.GetString(6),  // LOCALIDAD
        Activo         = r.GetBoolean(7)                         // ACTIVO
    };

    public async Task<List<ProveedorDTO>> GetByEmpresa(int idEmpresa, bool incluirInactivos)
    {
        var result = new List<ProveedorDTO>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID, RAZON_SOCIAL, NOMBRE_FANTASIA, CUIT, MAIL, TEL, LOCALIDAD, ACTIVO
            FROM PROVEEDORES
            WHERE ID_EMPRESA = @IdEmpresa
            " + (incluirInactivos ? "" : "AND ACTIVO = 1") + @"
            ORDER BY RAZON_SOCIAL";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            result.Add(MapRow(reader));

        _logger.LogInformation("📦 Obtenidos {Count} proveedores para empresa {IdEmpresa}", result.Count, idEmpresa);
        return result;
    }

    public async Task<ProveedorDTO?> GetByPk(int idProveedor, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID, RAZON_SOCIAL, NOMBRE_FANTASIA, CUIT, MAIL, TEL, LOCALIDAD, ACTIVO
            FROM PROVEEDORES
            WHERE ID = @IdProveedor AND ID_EMPRESA = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdProveedor", idProveedor);
        command.Parameters.AddWithValue("@IdEmpresa",   idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapRow(reader) : null;
    }

    public async Task<int> Insert(int idEmpresa, UpsertProveedorRequest req)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        // Tabla legacy: ID no tiene IDENTITY, se calcula manualmente
        var sql = @"
            INSERT INTO PROVEEDORES
                (ID, ID_EMPRESA, RAZON_SOCIAL, NOMBRE_FANTASIA, CUIT, MAIL, TEL, LOCALIDAD, ACTIVO, FECHA_ALTA, USUARIO_ALTA)
            OUTPUT INSERTED.ID
            VALUES
                ((SELECT ISNULL(MAX(ID),0)+1 FROM PROVEEDORES),
                 @IdEmpresa, @RazonSocial, @NombreFantasia, @CUIT, @Mail, @Tel, @Localidad, @Activo, GETDATE(), 0)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa",      idEmpresa);
        command.Parameters.AddWithValue("@RazonSocial",    req.RazonSocial);
        command.Parameters.AddWithValue("@NombreFantasia", (object?)req.NombreFantasia ?? DBNull.Value);
        command.Parameters.AddWithValue("@CUIT",           (object?)req.CUIT ?? DBNull.Value);
        command.Parameters.AddWithValue("@Mail",           (object?)req.Email ?? DBNull.Value);
        command.Parameters.AddWithValue("@Tel",            (object?)req.Telefono ?? DBNull.Value);
        command.Parameters.AddWithValue("@Localidad",      (object?)req.Localidad ?? DBNull.Value);
        command.Parameters.AddWithValue("@Activo",         req.Activo);

        var result = await command.ExecuteScalarAsync();
        _logger.LogInformation("✅ Proveedor creado: {RazonSocial} (empresa {IdEmpresa})", req.RazonSocial, idEmpresa);
        return Convert.ToInt32(result);
    }

    public async Task Update(int idProveedor, int idEmpresa, UpsertProveedorRequest req)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE PROVEEDORES SET
                RAZON_SOCIAL    = @RazonSocial,
                NOMBRE_FANTASIA = @NombreFantasia,
                CUIT            = @CUIT,
                MAIL            = @Mail,
                TEL             = @Tel,
                LOCALIDAD       = @Localidad,
                ACTIVO          = @Activo
            WHERE ID = @IdProveedor AND ID_EMPRESA = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdProveedor",    idProveedor);
        command.Parameters.AddWithValue("@IdEmpresa",      idEmpresa);
        command.Parameters.AddWithValue("@RazonSocial",    req.RazonSocial);
        command.Parameters.AddWithValue("@NombreFantasia", (object?)req.NombreFantasia ?? DBNull.Value);
        command.Parameters.AddWithValue("@CUIT",           (object?)req.CUIT ?? DBNull.Value);
        command.Parameters.AddWithValue("@Mail",           (object?)req.Email ?? DBNull.Value);
        command.Parameters.AddWithValue("@Tel",            (object?)req.Telefono ?? DBNull.Value);
        command.Parameters.AddWithValue("@Localidad",      (object?)req.Localidad ?? DBNull.Value);
        command.Parameters.AddWithValue("@Activo",         req.Activo);

        await command.ExecuteNonQueryAsync();
        _logger.LogInformation("✅ Proveedor actualizado: ID {IdProveedor}", idProveedor);
    }

    public async Task Baja(int idProveedor, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "UPDATE PROVEEDORES SET ACTIVO = 0 WHERE ID = @IdProveedor AND ID_EMPRESA = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdProveedor", idProveedor);
        command.Parameters.AddWithValue("@IdEmpresa",   idEmpresa);

        await command.ExecuteNonQueryAsync();
        _logger.LogInformation("🗑️ Proveedor dado de baja: ID {IdProveedor}", idProveedor);
    }
}
