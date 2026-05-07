using SimpleResto.API.Entities;
using System.Data;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IEmpresasDAL
{
    Task<List<Empresa>> GetEmpresasActivas();
    Task<Empresa?> GetByPk(int idEmpresa);
}

public class EmpresasDAL : IEmpresasDAL
{
    private readonly DALBase _dal;
    private readonly ILogger<EmpresasDAL> _logger;

    public EmpresasDAL(DALBase dal, ILogger<EmpresasDAL> logger)
    {
        _dal = dal;
        _logger = logger;
    }

    public async Task<List<Empresa>> GetEmpresasActivas()
    {
        var empresas = new List<Empresa>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT
                ID,                               -- 0 IdEmpresa
                RAZON_SOCIAL,                     -- 1 RazonSocial
                ISNULL(NOMBRE_FANTASIA,''),        -- 2 NombreFantasia
                CUIT,                             -- 3 CUIT
                ISNULL(DIRECCION,''),              -- 4 Direccion
                ISNULL(LOCALIDAD,''),              -- 5 Localidad
                ISNULL(PROVINCIA,''),              -- 6 Provincia
                CAST(NULL AS NVARCHAR(50)),        -- 7 Telefono
                CAST(NULL AS NVARCHAR(200)),       -- 8 Email
                CAST(NULL AS NVARCHAR(500)),       -- 9 Logo
                CAST(1 AS BIT),                   -- 10 Activo (todas activas)
                ISNULL(FECHA_ALTA, GETDATE()),     -- 11 FechaAlta
                FECHA_BAJA                        -- 12 FechaBaja
            FROM EMPRESA
            ORDER BY ISNULL(NOMBRE_FANTASIA, RAZON_SOCIAL)";

        using var command = new SqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            empresas.Add(new Empresa
            {
                IdEmpresa = reader.GetInt32(0),
                RazonSocial = reader.GetString(1),
                NombreFantasia = reader.GetString(2),
                CUIT = reader.GetString(3),
                Direccion = reader.IsDBNull(4) ? null : reader.GetString(4),
                Localidad = reader.IsDBNull(5) ? null : reader.GetString(5),
                Provincia = reader.IsDBNull(6) ? null : reader.GetString(6),
                Telefono = reader.IsDBNull(7) ? null : reader.GetString(7),
                Email = reader.IsDBNull(8) ? null : reader.GetString(8),
                Logo = reader.IsDBNull(9) ? null : reader.GetString(9),
                Activo = reader.GetBoolean(10),
                FechaAlta = reader.GetDateTime(11),
                FechaBaja = reader.IsDBNull(12) ? null : reader.GetDateTime(12)
            });
        }

        _logger.LogInformation("📋 Obtenidas {Count} empresas activas", empresas.Count);
        return empresas;
    }

    public async Task<Empresa?> GetByPk(int idEmpresa)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT
                ID,                               -- 0 IdEmpresa
                RAZON_SOCIAL,                     -- 1 RazonSocial
                ISNULL(NOMBRE_FANTASIA,''),        -- 2 NombreFantasia
                CUIT,                             -- 3 CUIT
                ISNULL(DIRECCION,''),              -- 4 Direccion
                ISNULL(LOCALIDAD,''),              -- 5 Localidad
                ISNULL(PROVINCIA,''),              -- 6 Provincia
                CAST(NULL AS NVARCHAR(50)),        -- 7 Telefono
                CAST(NULL AS NVARCHAR(200)),       -- 8 Email
                CAST(NULL AS NVARCHAR(500)),       -- 9 Logo
                CAST(1 AS BIT),                   -- 10 Activo
                ISNULL(FECHA_ALTA, GETDATE()),     -- 11 FechaAlta
                FECHA_BAJA                        -- 12 FechaBaja
            FROM EMPRESA
            WHERE ID = @IdEmpresa";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Empresa
            {
                IdEmpresa = reader.GetInt32(0),
                RazonSocial = reader.GetString(1),
                NombreFantasia = reader.GetString(2),
                CUIT = reader.GetString(3),
                Direccion = reader.IsDBNull(4) ? null : reader.GetString(4),
                Localidad = reader.IsDBNull(5) ? null : reader.GetString(5),
                Provincia = reader.IsDBNull(6) ? null : reader.GetString(6),
                Telefono = reader.IsDBNull(7) ? null : reader.GetString(7),
                Email = reader.IsDBNull(8) ? null : reader.GetString(8),
                Logo = reader.IsDBNull(9) ? null : reader.GetString(9),
                Activo = reader.GetBoolean(10),
                FechaAlta = reader.GetDateTime(11),
                FechaBaja = reader.IsDBNull(12) ? null : reader.GetDateTime(12)
            };
        }

        return null;
    }
}

public interface ISucursalesDAL
{
    Task<Sucursal?> GetByPk(int idSucursal, int idEmpresa);
}

public class SucursalesDAL : ISucursalesDAL
{
    private readonly DALBase _dal;

    public SucursalesDAL(DALBase dal)
    {
        _dal = dal;
    }

    public async Task<Sucursal?> GetByPk(int idSucursal, int idEmpresa)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT ID, id_empresa, NOMBRE, ISNULL(DIRECCION,''), ISNULL(TELEFONO,''), ACTIVO, ISNULL(FECHA_ALTA, GETDATE())
            FROM SUCURSALES
            WHERE ID = @IdSucursal AND id_empresa = @IdEmpresa";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Sucursal
            {
                IdSucursal = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                Nombre = reader.GetString(2),
                Direccion = reader.IsDBNull(3) ? null : reader.GetString(3),
                Telefono = reader.IsDBNull(4) ? null : reader.GetString(4),
                Activo = reader.GetBoolean(5),
                FechaAlta = reader.GetDateTime(6)
            };
        }

        return null;
    }
}
