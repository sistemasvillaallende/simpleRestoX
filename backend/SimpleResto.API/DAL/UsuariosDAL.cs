using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IUsuariosDAL
{
    Task<Usuario?> GetByUsuarioYEmpresa(string nombreUsuario, int idEmpresa);
    Task<Usuario?> GetByPk(int idUsuario, int idEmpresa, int idSucursal);

    // Login en 2 pasos con CUIT
    Task<Usuario?> GetByUsuarioYCuit(string nombreUsuario, string cuit);
    Task<Usuario?> GetByUsuarioConEmpresaSucursal(int idUsuario, int idEmpresa, int idSucursal);
}

public class UsuariosDAL : IUsuariosDAL
{
    private readonly ILogger<UsuariosDAL> _logger;
    private readonly DALBase _dal;

    public UsuariosDAL(ILogger<UsuariosDAL> logger, DALBase dal)
    {
        _logger = logger;
        _dal = dal;
    }

    public async Task<Usuario?> GetByUsuarioYEmpresa(string nombreUsuario, int idEmpresa)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT u.ID, u.ID_EMPRESA, u.ID_SUCURSAL, u.USUARIO, u.PASS,
                   u.APELLIDO + ' ' + u.NOMBRE as NombreCompleto, u.MAIL,
                   COALESCE(
                       CASE r.Codigo
                           WHEN 'SUPERADMIN_SISTEMA' THEN 1
                           WHEN 'ADMIN_EMPRESA' THEN 1
                           WHEN 'ADMIN_SUCURSAL' THEN 1
                           WHEN 'CAJA' THEN 2
                           WHEN 'MOZO' THEN 3
                           WHEN 'COCINA' THEN 4
                           WHEN 'CONSULTA' THEN 5
                           ELSE NULL
                       END,
                       u.ROL
                   ) as ROL_EFECTIVO,
                   COALESCE(
                       r.Codigo,
                       CASE u.ROL
                           WHEN 1 THEN 'ADMIN_EMPRESA'
                           WHEN 2 THEN 'CAJA'
                           WHEN 3 THEN 'MOZO'
                           WHEN 4 THEN 'COCINA'
                           ELSE 'CONSULTA'
                       END
                   ) as ROL_CODIGO,
                   u.ACTIVO, u.FECHA_ALTA,
                   u.CUIT, e.NOMBRE_FANTASIA as NombreEmpresa,
                   s.NOMBRE as NombreSucursal
            FROM USUARIOS u
            INNER JOIN EMPRESA e ON u.ID_EMPRESA = e.ID
            INNER JOIN SUCURSALES s ON u.ID_SUCURSAL = s.ID AND u.ID_EMPRESA = s.id_empresa
            OUTER APPLY (
                SELECT TOP 1 ur.IdRol
                FROM dbo.USUARIOS_ROLES ur
                WHERE ur.IdUsuario = u.ID
                  AND ur.Activo = 1
                  AND ISNULL(ur.IdEmpresa, u.ID_EMPRESA) = u.ID_EMPRESA
                  AND ISNULL(ur.IdSucursal, u.ID_SUCURSAL) = u.ID_SUCURSAL
                ORDER BY ur.IdUsuarioRol DESC
            ) ur1
            LEFT JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur1.IdRol
            WHERE u.USUARIO = @NombreUsuario
              AND u.ID_EMPRESA = @IdEmpresa
              AND u.ACTIVO = 1";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Usuario
            {
                IdUsuario = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                NombreUsuario = reader.GetString(3),
                Password = reader.GetString(4),
                NombreCompleto = reader.GetString(5),
                Email = reader.IsDBNull(6) ? null : reader.GetString(6),
                Rol = reader.GetInt32(7),
                RolCodigo = reader.IsDBNull(8) ? "CONSULTA" : reader.GetString(8),
                Activo = reader.GetBoolean(9),
                FechaAlta = reader.IsDBNull(10) ? DateTime.Now : reader.GetDateTime(10),
                Cuit = reader.IsDBNull(11) ? null : reader.GetString(11),
                NombreEmpresa = reader.GetString(12),
                NombreSucursal = reader.GetString(13)
            };
        }

        return null;
    }

    public async Task<Usuario?> GetByPk(int idUsuario, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT u.ID, u.ID_EMPRESA, u.ID_SUCURSAL, u.USUARIO, u.PASS,
                   u.APELLIDO + ' ' + u.NOMBRE as NombreCompleto, u.MAIL,
                   COALESCE(
                       CASE r.Codigo
                           WHEN 'SUPERADMIN_SISTEMA' THEN 1
                           WHEN 'ADMIN_EMPRESA' THEN 1
                           WHEN 'ADMIN_SUCURSAL' THEN 1
                           WHEN 'CAJA' THEN 2
                           WHEN 'MOZO' THEN 3
                           WHEN 'COCINA' THEN 4
                           WHEN 'CONSULTA' THEN 5
                           ELSE NULL
                       END,
                       u.ROL
                   ) as ROL_EFECTIVO,
                   COALESCE(
                       r.Codigo,
                       CASE u.ROL
                           WHEN 1 THEN 'ADMIN_EMPRESA'
                           WHEN 2 THEN 'CAJA'
                           WHEN 3 THEN 'MOZO'
                           WHEN 4 THEN 'COCINA'
                           ELSE 'CONSULTA'
                       END
                   ) as ROL_CODIGO,
                   u.ACTIVO, u.FECHA_ALTA,
                   u.CUIT, e.NOMBRE_FANTASIA as NombreEmpresa,
                   s.NOMBRE as NombreSucursal
            FROM USUARIOS u
            INNER JOIN EMPRESA e ON u.ID_EMPRESA = e.ID
            INNER JOIN SUCURSALES s ON u.ID_SUCURSAL = s.ID AND u.ID_EMPRESA = s.id_empresa
            OUTER APPLY (
                SELECT TOP 1 ur.IdRol
                FROM dbo.USUARIOS_ROLES ur
                WHERE ur.IdUsuario = u.ID
                  AND ur.Activo = 1
                  AND ISNULL(ur.IdEmpresa, u.ID_EMPRESA) = u.ID_EMPRESA
                  AND ISNULL(ur.IdSucursal, u.ID_SUCURSAL) = u.ID_SUCURSAL
                ORDER BY ur.IdUsuarioRol DESC
            ) ur1
            LEFT JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur1.IdRol
            WHERE u.ID = @IdUsuario
              AND u.ID_EMPRESA = @IdEmpresa
              AND u.ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Usuario
            {
                IdUsuario = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                NombreUsuario = reader.GetString(3),
                Password = reader.GetString(4),
                NombreCompleto = reader.GetString(5),
                Email = reader.IsDBNull(6) ? null : reader.GetString(6),
                Rol = reader.GetInt32(7),
                RolCodigo = reader.IsDBNull(8) ? "CONSULTA" : reader.GetString(8),
                Activo = reader.GetBoolean(9),
                FechaAlta = reader.IsDBNull(10) ? DateTime.Now : reader.GetDateTime(10),
                Cuit = reader.IsDBNull(11) ? null : reader.GetString(11),
                NombreEmpresa = reader.GetString(12),
                NombreSucursal = reader.GetString(13)
            };
        }

        return null;
    }

    public async Task<Usuario?> GetByUsuarioYCuit(string nombreUsuario, string cuit)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT TOP 1
                u.ID,
                u.ID_EMPRESA,
                u.ID_SUCURSAL,
                u.USUARIO,
                u.PASS,
                u.APELLIDO + ' ' + u.NOMBRE as NombreCompleto,
                u.MAIL,
                COALESCE(
                    CASE r.Codigo
                        WHEN 'SUPERADMIN_SISTEMA' THEN 1
                        WHEN 'ADMIN_EMPRESA' THEN 1
                        WHEN 'ADMIN_SUCURSAL' THEN 1
                        WHEN 'CAJA' THEN 2
                        WHEN 'MOZO' THEN 3
                        WHEN 'COCINA' THEN 4
                        WHEN 'CONSULTA' THEN 5
                        ELSE NULL
                    END,
                    u.ROL
                ) AS RolEfectivo,
                COALESCE(
                    r.Codigo,
                    CASE u.ROL
                        WHEN 1 THEN 'ADMIN_EMPRESA'
                        WHEN 2 THEN 'CAJA'
                        WHEN 3 THEN 'MOZO'
                        WHEN 4 THEN 'COCINA'
                        ELSE 'CONSULTA'
                    END
                ) AS RolCodigo,
                u.ACTIVO,
                u.FECHA_ALTA,
                u.CUIT,
                e.NOMBRE_FANTASIA as NombreEmpresa,
                s.NOMBRE as NombreSucursal
            FROM USUARIOS u
            INNER JOIN EMPRESA e ON u.ID_EMPRESA = e.ID
            LEFT JOIN SUCURSALES s ON u.ID_SUCURSAL = s.ID
            OUTER APPLY (
                SELECT TOP 1 ur.IdRol
                FROM dbo.USUARIOS_ROLES ur
                WHERE ur.IdUsuario = u.ID
                  AND ur.Activo = 1
                  AND ISNULL(ur.IdEmpresa, u.ID_EMPRESA) = u.ID_EMPRESA
                  AND ISNULL(ur.IdSucursal, u.ID_SUCURSAL) = u.ID_SUCURSAL
                ORDER BY ur.IdUsuarioRol DESC
            ) ur1
            LEFT JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur1.IdRol
            WHERE u.USUARIO = @NombreUsuario
              AND u.CUIT = @Cuit
              AND u.ACTIVO = 1";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
        command.Parameters.AddWithValue("@Cuit", cuit);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Usuario
            {
                IdUsuario = reader.GetInt32(0),
                IdEmpresa = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                IdSucursal = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                NombreUsuario = reader.GetString(3),
                Password = reader.GetString(4),
                NombreCompleto = reader.GetString(5),
                Email = reader.IsDBNull(6) ? null : reader.GetString(6),
                Rol = reader.GetInt32(7),
                RolCodigo = reader.IsDBNull(8) ? "CONSULTA" : reader.GetString(8),
                Activo = reader.GetBoolean(9),
                FechaAlta = reader.IsDBNull(10) ? DateTime.Now : reader.GetDateTime(10),
                Cuit = reader.IsDBNull(11) ? null : reader.GetString(11),
                NombreEmpresa = reader.IsDBNull(12) ? null : reader.GetString(12),
                NombreSucursal = reader.IsDBNull(13) ? null : reader.GetString(13)
            };
        }

        return null;
    }

    public async Task<Usuario?> GetByUsuarioConEmpresaSucursal(int idUsuario, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT
                u.ID,
                @IdEmpresa as IdEmpresa,
                @IdSucursal as IdSucursal,
                u.USUARIO,
                u.PASS,
                u.APELLIDO + ' ' + u.NOMBRE as NombreCompleto,
                u.MAIL,
                COALESCE(
                    CASE r.Codigo
                        WHEN 'SUPERADMIN_SISTEMA' THEN 1
                        WHEN 'ADMIN_EMPRESA' THEN 1
                        WHEN 'ADMIN_SUCURSAL' THEN 1
                        WHEN 'CAJA' THEN 2
                        WHEN 'MOZO' THEN 3
                        WHEN 'COCINA' THEN 4
                        WHEN 'CONSULTA' THEN 5
                        ELSE NULL
                    END,
                    u.ROL
                ) AS RolEfectivo,
                COALESCE(
                    r.Codigo,
                    CASE u.ROL
                        WHEN 1 THEN 'ADMIN_EMPRESA'
                        WHEN 2 THEN 'CAJA'
                        WHEN 3 THEN 'MOZO'
                        WHEN 4 THEN 'COCINA'
                        ELSE 'CONSULTA'
                    END
                ) AS RolCodigo,
                u.ACTIVO,
                u.FECHA_ALTA,
                u.CUIT,
                e.NOMBRE_FANTASIA as NombreEmpresa,
                s.NOMBRE as NombreSucursal
            FROM USUARIOS u
            INNER JOIN EMPRESA e ON e.ID = @IdEmpresa
            INNER JOIN SUCURSALES s ON s.ID = @IdSucursal
            OUTER APPLY (
                SELECT TOP 1 ur.IdRol
                FROM dbo.USUARIOS_ROLES ur
                WHERE ur.IdUsuario = u.ID
                  AND ur.Activo = 1
                  AND ISNULL(ur.IdEmpresa, @IdEmpresa) = @IdEmpresa
                  AND ISNULL(ur.IdSucursal, @IdSucursal) = @IdSucursal
                ORDER BY ur.IdUsuarioRol DESC
            ) ur1
            LEFT JOIN dbo.ROLES_SISTEMA r ON r.IdRol = ur1.IdRol
            WHERE u.ID = @IdUsuario";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Usuario
            {
                IdUsuario = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                NombreUsuario = reader.GetString(3),
                Password = reader.GetString(4),
                NombreCompleto = reader.GetString(5),
                Email = reader.IsDBNull(6) ? null : reader.GetString(6),
                Rol = reader.GetInt32(7),
                RolCodigo = reader.IsDBNull(8) ? "CONSULTA" : reader.GetString(8),
                Activo = reader.GetBoolean(9),
                FechaAlta = reader.IsDBNull(10) ? DateTime.Now : reader.GetDateTime(10),
                Cuit = reader.IsDBNull(11) ? null : reader.GetString(11),
                NombreEmpresa = reader.GetString(12),
                NombreSucursal = reader.GetString(13)
            };
        }

        return null;
    }
}
