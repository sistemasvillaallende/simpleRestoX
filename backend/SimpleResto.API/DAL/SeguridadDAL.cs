using SimpleResto.API.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface ISeguridadDAL
{
    Task<List<RolSistemaDTO>> GetRolesActivos();
    Task<List<RolSistemaDTO>> GetRoles(bool incluirInactivos);
    Task<int> UpsertRol(int? idRol, UpsertRolSistemaRequest request);
    Task BajaRol(int idRol);
    Task<List<UsuarioGestionDTO>> GetUsuarios(int? idEmpresa, int? idSucursal, bool incluirInactivos);
    Task<int> UpsertUsuario(UpsertUsuarioGestionRequest request, int idUsuarioActor);
    Task BajaUsuario(int idUsuario, int idEmpresa, int idUsuarioActor);
    Task ResetPassword(int idUsuario, int idEmpresa, string nuevaPassword, bool forzarCambio, int idUsuarioActor);
    Task<(int IdEmpresa, int IdSucursal, int IdUsuarioAdmin)> AltaEmpresaSucursalAdmin(AltaEmpresaSucursalAdminRequest request, int idUsuarioActor);
    Task<List<EmpresaGestionDTO>> GetEmpresas(int? idEmpresa);
    Task<int> UpsertEmpresa(int? idEmpresa, UpsertEmpresaRequest request);
    Task BajaEmpresa(int idEmpresa);
    Task<List<SucursalGestionDTO>> GetSucursales(int? idEmpresa);
    Task<int> UpsertSucursal(int? idSucursal, UpsertSucursalRequest request);
    Task BajaSucursal(int idSucursal, int idEmpresa);
}

public class SeguridadDAL : ISeguridadDAL
{
    private readonly DALBase _dal;

    public SeguridadDAL(DALBase dal)
    {
        _dal = dal;
    }

    public async Task<List<RolSistemaDTO>> GetRolesActivos()
    {
        return await GetRoles(false);
    }

    public async Task<List<RolSistemaDTO>> GetRoles(bool incluirInactivos)
    {
        var roles = new List<RolSistemaDTO>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT IdRol, Codigo, Nombre, Descripcion, EsGlobal, Activo
            FROM dbo.ROLES_SISTEMA
            WHERE (@IncluirInactivos = 1 OR Activo = 1)
            ORDER BY EsGlobal DESC, Nombre ASC;";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IncluirInactivos", incluirInactivos);
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            roles.Add(new RolSistemaDTO
            {
                IdRol = reader.GetInt32(0),
                Codigo = reader.GetString(1),
                Nombre = reader.GetString(2),
                Descripcion = reader.IsDBNull(3) ? null : reader.GetString(3),
                EsGlobal = reader.GetBoolean(4),
                Activo = reader.GetBoolean(5)
            });
        }

        return roles;
    }

    public async Task<int> UpsertRol(int? idRol, UpsertRolSistemaRequest request)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        if (idRol is null)
        {
            var insertSql = @"
                INSERT INTO dbo.ROLES_SISTEMA (Codigo, Nombre, Descripcion, EsGlobal, Activo)
                VALUES (@Codigo, @Nombre, @Descripcion, @EsGlobal, @Activo);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var insert = new SqlCommand(insertSql, connection);
            insert.Parameters.AddWithValue("@Codigo", request.Codigo.Trim().ToUpperInvariant());
            insert.Parameters.AddWithValue("@Nombre", request.Nombre.Trim());
            insert.Parameters.AddWithValue("@Descripcion", (object?)request.Descripcion ?? DBNull.Value);
            insert.Parameters.AddWithValue("@EsGlobal", request.EsGlobal);
            insert.Parameters.AddWithValue("@Activo", request.Activo);
            var result = await insert.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        var updateSql = @"
            UPDATE dbo.ROLES_SISTEMA
            SET Codigo = @Codigo,
                Nombre = @Nombre,
                Descripcion = @Descripcion,
                EsGlobal = @EsGlobal,
                Activo = @Activo
            WHERE IdRol = @IdRol;
            SELECT @IdRol;";

        using var update = new SqlCommand(updateSql, connection);
        update.Parameters.AddWithValue("@IdRol", idRol.Value);
        update.Parameters.AddWithValue("@Codigo", request.Codigo.Trim().ToUpperInvariant());
        update.Parameters.AddWithValue("@Nombre", request.Nombre.Trim());
        update.Parameters.AddWithValue("@Descripcion", (object?)request.Descripcion ?? DBNull.Value);
        update.Parameters.AddWithValue("@EsGlobal", request.EsGlobal);
        update.Parameters.AddWithValue("@Activo", request.Activo);
        var updated = await update.ExecuteScalarAsync();
        return Convert.ToInt32(updated);
    }

    public async Task BajaRol(int idRol)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = "UPDATE dbo.ROLES_SISTEMA SET Activo = 0 WHERE IdRol = @IdRol;";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdRol", idRol);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<UsuarioGestionDTO>> GetUsuarios(int? idEmpresa, int? idSucursal, bool incluirInactivos)
    {
        var usuarios = new List<UsuarioGestionDTO>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT
                u.ID,
                u.USUARIO,
                ISNULL(u.APELLIDO, ''),
                ISNULL(u.NOMBRE, ''),
                u.MAIL,
                CASE WHEN COL_LENGTH('dbo.USUARIOS', 'TELEFONO') IS NOT NULL THEN u.TELEFONO ELSE NULL END AS TELEFONO,
                u.CUIT,
                u.ID_EMPRESA,
                e.NOMBRE_FANTASIA,
                u.ID_SUCURSAL,
                s.NOMBRE,
                u.ACTIVO,
                COALESCE(r.Codigo,
                    CASE u.ROL
                        WHEN 1 THEN 'ADMIN_EMPRESA'
                        WHEN 2 THEN 'CAJA'
                        WHEN 3 THEN 'MOZO'
                        WHEN 4 THEN 'COCINA'
                        ELSE 'CONSULTA'
                    END
                ) AS RolCodigo,
                COALESCE(r.Nombre,
                    CASE u.ROL
                        WHEN 1 THEN 'Admin Empresa'
                        WHEN 2 THEN 'Caja'
                        WHEN 3 THEN 'Mozo'
                        WHEN 4 THEN 'Cocina'
                        ELSE 'Consulta'
                    END
                ) AS RolNombre
            FROM dbo.USUARIOS u
            INNER JOIN dbo.EMPRESA e ON e.ID = u.ID_EMPRESA
            INNER JOIN dbo.SUCURSALES s ON s.ID = u.ID_SUCURSAL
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
            WHERE (@IdEmpresa IS NULL OR u.ID_EMPRESA = @IdEmpresa)
              AND (@IdSucursal IS NULL OR u.ID_SUCURSAL = @IdSucursal)
              AND (@IncluirInactivos = 1 OR u.ACTIVO = 1)
            ORDER BY u.ACTIVO DESC, u.APELLIDO, u.NOMBRE, u.USUARIO;";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", (object?)idEmpresa ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdSucursal", (object?)idSucursal ?? DBNull.Value);
        command.Parameters.AddWithValue("@IncluirInactivos", incluirInactivos);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            usuarios.Add(new UsuarioGestionDTO
            {
                IdUsuario = reader.GetInt32(0),
                Usuario = reader.GetString(1),
                Apellido = reader.GetString(2),
                Nombre = reader.GetString(3),
                Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                Telefono = reader.IsDBNull(5) ? null : reader.GetString(5),
                Cuit = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                IdEmpresa = reader.GetInt32(7),
                NombreEmpresa = reader.IsDBNull(8) ? null : reader.GetString(8),
                IdSucursal = reader.GetInt32(9),
                NombreSucursal = reader.IsDBNull(10) ? null : reader.GetString(10),
                Activo = reader.GetBoolean(11),
                RolCodigo = reader.GetString(12),
                RolNombre = reader.GetString(13)
            });
        }

        return usuarios;
    }

    public async Task<int> UpsertUsuario(UpsertUsuarioGestionRequest request, int idUsuarioActor)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_seg_upsert_usuario", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@IdUsuario", (object?)request.IdUsuario ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdEmpresa", request.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", request.IdSucursal);
        command.Parameters.AddWithValue("@Usuario", request.Usuario);
        command.Parameters.AddWithValue("@Apellido", request.Apellido);
        command.Parameters.AddWithValue("@Nombre", request.Nombre);
        command.Parameters.AddWithValue("@Email", (object?)request.Email ?? DBNull.Value);
        command.Parameters.AddWithValue("@Telefono", (object?)request.Telefono ?? DBNull.Value);
        command.Parameters.AddWithValue("@RolCodigo", request.RolCodigo);
        command.Parameters.AddWithValue("@Activo", request.Activo);
        command.Parameters.AddWithValue("@IdUsuarioActor", idUsuarioActor == 0 ? DBNull.Value : idUsuarioActor);

        var result = await command.ExecuteScalarAsync();
        var idUsuario = Convert.ToInt32(result);

        if (request.Cuit is not null)
        {
            var updateCuitSql = @"
                IF COL_LENGTH('dbo.USUARIOS', 'CUIT') IS NOT NULL
                BEGIN
                    UPDATE dbo.USUARIOS
                    SET CUIT = @Cuit
                    WHERE ID = @IdUsuario
                      AND ID_EMPRESA = @IdEmpresa;
                END";

            using var updateCuit = new SqlCommand(updateCuitSql, connection);
            updateCuit.Parameters.AddWithValue("@Cuit", (object?)request.Cuit ?? DBNull.Value);
            updateCuit.Parameters.AddWithValue("@IdUsuario", idUsuario);
            updateCuit.Parameters.AddWithValue("@IdEmpresa", request.IdEmpresa);
            await updateCuit.ExecuteNonQueryAsync();
        }

        return idUsuario;
    }

    public async Task BajaUsuario(int idUsuario, int idEmpresa, int idUsuarioActor)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_seg_baja_usuario", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdUsuarioActor", idUsuarioActor == 0 ? DBNull.Value : idUsuarioActor);

        await command.ExecuteNonQueryAsync();
    }

    public async Task ResetPassword(int idUsuario, int idEmpresa, string nuevaPassword, bool forzarCambio, int idUsuarioActor)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_seg_reset_password", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@NuevaPasswordPlano", nuevaPassword);
        command.Parameters.AddWithValue("@ForzarCambio", forzarCambio);
        command.Parameters.AddWithValue("@IdUsuarioActor", idUsuarioActor == 0 ? DBNull.Value : idUsuarioActor);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<(int IdEmpresa, int IdSucursal, int IdUsuarioAdmin)> AltaEmpresaSucursalAdmin(AltaEmpresaSucursalAdminRequest request, int idUsuarioActor)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        using var command = new SqlCommand("dbo.sp_seg_alta_empresa_sucursal_admin", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@Cuit", request.Cuit);
        command.Parameters.AddWithValue("@RazonSocial", request.RazonSocial);
        command.Parameters.AddWithValue("@NombreFantasia", request.NombreFantasia);
        command.Parameters.AddWithValue("@DireccionEmpresa", (object?)request.DireccionEmpresa ?? DBNull.Value);
        command.Parameters.AddWithValue("@TelefonoEmpresa", (object?)request.TelefonoEmpresa ?? DBNull.Value);
        command.Parameters.AddWithValue("@EmailEmpresa", (object?)request.EmailEmpresa ?? DBNull.Value);
        command.Parameters.AddWithValue("@NombreSucursal", request.NombreSucursal);
        command.Parameters.AddWithValue("@DireccionSucursal", (object?)request.DireccionSucursal ?? DBNull.Value);
        command.Parameters.AddWithValue("@TelefonoSucursal", (object?)request.TelefonoSucursal ?? DBNull.Value);
        command.Parameters.AddWithValue("@UsuarioAdmin", request.UsuarioAdmin);
        command.Parameters.AddWithValue("@PasswordPlano", request.PasswordAdmin);
        command.Parameters.AddWithValue("@ApellidoAdmin", request.ApellidoAdmin);
        command.Parameters.AddWithValue("@NombreAdmin", request.NombreAdmin);
        command.Parameters.AddWithValue("@EmailAdmin", (object?)request.EmailAdmin ?? DBNull.Value);
        command.Parameters.AddWithValue("@TelefonoAdmin", (object?)request.TelefonoAdmin ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdUsuarioActor", idUsuarioActor == 0 ? DBNull.Value : idUsuarioActor);

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException("No se recibió resultado del alta de empresa/sucursal/admin.");
        }

        return (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2));
    }

    public async Task<List<EmpresaGestionDTO>> GetEmpresas(int? idEmpresa)
    {
        var empresas = new List<EmpresaGestionDTO>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // Detectar columnas opcionales para armar el SELECT dinámicamente
        var existCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var colCmd = new SqlCommand(
            "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='EMPRESA' AND COLUMN_NAME IN ('DIRECCION','LOCALIDAD','PROVINCIA','ING_BRUTOS','INICIO_ACTIVIDADES','CONDICION_IVA','IMPRESORA','FECHA_ALTA','FECHA_BAJA')",
            connection))
        using (var colReader = await colCmd.ExecuteReaderAsync())
            while (await colReader.ReadAsync())
                existCols.Add(colReader.GetString(0));

        // Índices fijos: 0=ID 1=CUIT 2=RAZON_SOCIAL 3=NOMBRE_FANTASIA 4=DIRECCION
        // 5=LOCALIDAD 6=PROVINCIA 7=ING_BRUTOS 8=INICIO_ACTIVIDADES 9=CONDICION_IVA
        // 10=IMPRESORA 11=FECHA_ALTA 12=FECHA_BAJA 13=ACTIVO
        var sb = new System.Text.StringBuilder(@"
            SELECT
                ID,
                ISNULL(CUIT, '') AS CUIT,
                ISNULL(RAZON_SOCIAL, '') AS RAZON_SOCIAL,
                ISNULL(NOMBRE_FANTASIA, '') AS NOMBRE_FANTASIA");

        sb.Append(existCols.Contains("DIRECCION")          ? ", ISNULL(DIRECCION, '')"                                        : ", '' AS DIRECCION");
        sb.Append(existCols.Contains("LOCALIDAD")          ? ", ISNULL(LOCALIDAD, '')"                                        : ", '' AS LOCALIDAD");
        sb.Append(existCols.Contains("PROVINCIA")          ? ", ISNULL(PROVINCIA, '')"                                        : ", '' AS PROVINCIA");
        sb.Append(existCols.Contains("ING_BRUTOS")         ? ", ISNULL(ING_BRUTOS, '')"                                       : ", '' AS ING_BRUTOS");
        sb.Append(existCols.Contains("INICIO_ACTIVIDADES") ? ", ISNULL(CONVERT(VARCHAR(10), INICIO_ACTIVIDADES, 103), '')"     : ", '' AS INICIO_ACTIVIDADES");
        sb.Append(existCols.Contains("CONDICION_IVA")      ? ", ISNULL(CONDICION_IVA, '')"                                    : ", '' AS CONDICION_IVA");
        sb.Append(existCols.Contains("IMPRESORA")          ? ", ISNULL(IMPRESORA, '')"                                        : ", '' AS IMPRESORA");
        sb.Append(existCols.Contains("FECHA_ALTA")         ? ", ISNULL(CONVERT(VARCHAR(10), FECHA_ALTA, 103), '')"             : ", '' AS FECHA_ALTA");
        sb.Append(existCols.Contains("FECHA_BAJA")         ? ", ISNULL(CONVERT(VARCHAR(10), FECHA_BAJA, 103), '')"             : ", '' AS FECHA_BAJA");

        sb.Append(@",
                CAST(1 AS BIT) AS ACTIVO
            FROM dbo.EMPRESA
            WHERE (@IdEmpresa IS NULL OR ID = @IdEmpresa)
            ORDER BY NOMBRE_FANTASIA, RAZON_SOCIAL;");

        using var command = new SqlCommand(sb.ToString(), connection);
        command.Parameters.AddWithValue("@IdEmpresa", (object?)idEmpresa ?? DBNull.Value);
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            empresas.Add(new EmpresaGestionDTO
            {
                IdEmpresa        = reader.GetInt32(0),
                Cuit             = reader.IsDBNull(1)  ? string.Empty : reader.GetString(1),
                RazonSocial      = reader.IsDBNull(2)  ? string.Empty : reader.GetString(2),
                NombreFantasia   = reader.IsDBNull(3)  ? string.Empty : reader.GetString(3),
                Direccion        = reader.IsDBNull(4)  ? null : reader.GetString(4),
                Localidad        = reader.IsDBNull(5)  ? null : reader.GetString(5),
                Provincia        = reader.IsDBNull(6)  ? null : reader.GetString(6),
                IngBrutos        = reader.IsDBNull(7)  ? null : reader.GetString(7),
                InicioActividades= reader.IsDBNull(8)  ? null : reader.GetString(8),
                CondicionIva     = reader.IsDBNull(9)  ? null : reader.GetString(9),
                Impresora        = reader.IsDBNull(10) ? null : reader.GetString(10),
                FechaAlta        = reader.IsDBNull(11) ? null : reader.GetString(11),
                FechaBaja        = reader.IsDBNull(12) ? null : reader.GetString(12),
                Activo           = reader.GetBoolean(13)
            });
        }

        return empresas;
    }

    public async Task<int> UpsertEmpresa(int? idEmpresa, UpsertEmpresaRequest request)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        if (idEmpresa is null)
        {
            var insertSql = @"
                INSERT INTO dbo.EMPRESA (CUIT, RAZON_SOCIAL, NOMBRE_FANTASIA, DIRECCION, LOCALIDAD, PROVINCIA, ING_BRUTOS, INICIO_ACTIVIDADES, CONDICION_IVA, IMPRESORA, FECHA_ALTA)
                VALUES (@Cuit, @RazonSocial, @NombreFantasia, @Direccion, @Localidad, @Provincia, @IngBrutos, @InicioActividades, @CondicionIva, @Impresora, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var insert = new SqlCommand(insertSql, connection);
            insert.Parameters.AddWithValue("@Cuit", request.Cuit.Trim());
            insert.Parameters.AddWithValue("@RazonSocial", request.RazonSocial.Trim());
            insert.Parameters.AddWithValue("@NombreFantasia", request.NombreFantasia.Trim());
            insert.Parameters.AddWithValue("@Direccion", (object?)request.Direccion.NullIfEmpty() ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Localidad", (object?)request.Localidad.NullIfEmpty() ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Provincia", (object?)request.Provincia.NullIfEmpty() ?? DBNull.Value);
            insert.Parameters.AddWithValue("@IngBrutos", (object?)request.IngBrutos.NullIfEmpty() ?? DBNull.Value);
            insert.Parameters.AddWithValue("@InicioActividades", ParseFecha(request.InicioActividades) ?? (object)DBNull.Value);
            insert.Parameters.AddWithValue("@CondicionIva", (object?)request.CondicionIva.NullIfEmpty() ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Impresora", (object?)request.Impresora.NullIfEmpty() ?? DBNull.Value);
            var result = await insert.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        var updateSql = @"
            UPDATE dbo.EMPRESA
            SET CUIT = @Cuit,
                RAZON_SOCIAL = @RazonSocial,
                NOMBRE_FANTASIA = @NombreFantasia,
                DIRECCION = @Direccion,
                LOCALIDAD = @Localidad,
                PROVINCIA = @Provincia,
                ING_BRUTOS = @IngBrutos,
                INICIO_ACTIVIDADES = @InicioActividades,
                CONDICION_IVA = @CondicionIva,
                IMPRESORA = @Impresora
            WHERE ID = @IdEmpresa;
            SELECT @IdEmpresa;";

        using var update = new SqlCommand(updateSql, connection);
        update.Parameters.AddWithValue("@IdEmpresa", idEmpresa.Value);
        update.Parameters.AddWithValue("@Cuit", request.Cuit.Trim());
        update.Parameters.AddWithValue("@RazonSocial", request.RazonSocial.Trim());
        update.Parameters.AddWithValue("@NombreFantasia", request.NombreFantasia.Trim());
        update.Parameters.AddWithValue("@Direccion", (object?)request.Direccion.NullIfEmpty() ?? DBNull.Value);
        update.Parameters.AddWithValue("@Localidad", (object?)request.Localidad.NullIfEmpty() ?? DBNull.Value);
        update.Parameters.AddWithValue("@Provincia", (object?)request.Provincia.NullIfEmpty() ?? DBNull.Value);
        update.Parameters.AddWithValue("@IngBrutos", (object?)request.IngBrutos.NullIfEmpty() ?? DBNull.Value);
        update.Parameters.AddWithValue("@InicioActividades", ParseFecha(request.InicioActividades) ?? (object)DBNull.Value);
        update.Parameters.AddWithValue("@CondicionIva", (object?)request.CondicionIva.NullIfEmpty() ?? DBNull.Value);
        update.Parameters.AddWithValue("@Impresora", (object?)request.Impresora.NullIfEmpty() ?? DBNull.Value);
        var updated = await update.ExecuteScalarAsync();
        return Convert.ToInt32(updated);
    }

    public async Task BajaEmpresa(int idEmpresa)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = "UPDATE dbo.EMPRESA SET ACTIVO = 0 WHERE ID = @IdEmpresa;";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<SucursalGestionDTO>> GetSucursales(int? idEmpresa)
    {
        var sucursales = new List<SucursalGestionDTO>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // Detectar columnas opcionales para armar el SELECT dinámicamente
        var existCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var colCmd = new SqlCommand(
            "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME='SUCURSALES' AND COLUMN_NAME IN ('DIRECCION','LOCALIDAD','PROVINCIA','TELEFONO','CUIT','FECHA_ALTA','FECHA_BAJA')",
            connection))
        using (var colReader = await colCmd.ExecuteReaderAsync())
            while (await colReader.ReadAsync())
                existCols.Add(colReader.GetString(0));

        // Índices fijos: 0=ID 1=ID_EMPRESA 2=NOMBRE_FANTASIA 3=NOMBRE
        // 4=DIRECCION 5=LOCALIDAD 6=PROVINCIA 7=TELEFONO 8=CUIT
        // 9=FECHA_ALTA 10=FECHA_BAJA 11=ACTIVO
        var sb = new System.Text.StringBuilder(@"
            SELECT
                s.ID,
                s.ID_EMPRESA,
                ISNULL(e.NOMBRE_FANTASIA, '') AS NOMBRE_FANTASIA,
                ISNULL(s.NOMBRE, '') AS NOMBRE");

        sb.Append(existCols.Contains("DIRECCION")  ? ", ISNULL(s.DIRECCION, '')"                                        : ", '' AS DIRECCION");
        sb.Append(existCols.Contains("LOCALIDAD")  ? ", ISNULL(s.LOCALIDAD, '')"                                        : ", '' AS LOCALIDAD");
        sb.Append(existCols.Contains("PROVINCIA")  ? ", ISNULL(s.PROVINCIA, '')"                                        : ", '' AS PROVINCIA");
        sb.Append(existCols.Contains("TELEFONO")   ? ", ISNULL(s.TELEFONO, '')"                                         : ", '' AS TELEFONO");
        sb.Append(existCols.Contains("CUIT")       ? ", ISNULL(s.CUIT, '')"                                             : ", '' AS CUIT");
        sb.Append(existCols.Contains("FECHA_ALTA") ? ", ISNULL(CONVERT(VARCHAR(10), s.FECHA_ALTA, 103), '')"             : ", '' AS FECHA_ALTA");
        sb.Append(existCols.Contains("FECHA_BAJA") ? ", ISNULL(CONVERT(VARCHAR(10), s.FECHA_BAJA, 103), '')"             : ", '' AS FECHA_BAJA");

        sb.Append(@",
                CAST(1 AS BIT) AS ACTIVO
            FROM dbo.SUCURSALES s
            INNER JOIN dbo.EMPRESA e ON e.ID = s.ID_EMPRESA
            WHERE (@IdEmpresa IS NULL OR s.ID_EMPRESA = @IdEmpresa)
            ORDER BY e.NOMBRE_FANTASIA, s.NOMBRE;");

        using var command = new SqlCommand(sb.ToString(), connection);
        command.Parameters.AddWithValue("@IdEmpresa", (object?)idEmpresa ?? DBNull.Value);
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            sucursales.Add(new SucursalGestionDTO
            {
                IdSucursal    = reader.GetInt32(0),
                IdEmpresa     = reader.GetInt32(1),
                NombreEmpresa = reader.IsDBNull(2)  ? null         : reader.GetString(2),
                Nombre        = reader.IsDBNull(3)  ? string.Empty : reader.GetString(3),
                Direccion     = reader.IsDBNull(4)  ? null         : reader.GetString(4),
                Localidad     = reader.IsDBNull(5)  ? null         : reader.GetString(5),
                Provincia     = reader.IsDBNull(6)  ? null         : reader.GetString(6),
                Telefono      = reader.IsDBNull(7)  ? null         : reader.GetString(7),
                Cuit          = reader.IsDBNull(8)  ? null         : reader.GetString(8),
                FechaAlta     = reader.IsDBNull(9)  ? null         : reader.GetString(9),
                FechaBaja     = reader.IsDBNull(10) ? null         : reader.GetString(10),
                Activo        = reader.GetBoolean(11)
            });
        }

        return sucursales;
    }

    public async Task<int> UpsertSucursal(int? idSucursal, UpsertSucursalRequest request)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        if (idSucursal is null)
        {
            var insertSql = @"
                INSERT INTO dbo.SUCURSALES (ID_EMPRESA, NOMBRE, DIRECCION, LOCALIDAD, PROVINCIA, TELEFONO, CUIT, FECHA_ALTA)
                VALUES (@IdEmpresa, @Nombre, @Direccion, @Localidad, @Provincia, @Telefono, @Cuit, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var insert = new SqlCommand(insertSql, connection);
            insert.Parameters.AddWithValue("@IdEmpresa",  request.IdEmpresa);
            insert.Parameters.AddWithValue("@Nombre",     request.Nombre.Trim());
            insert.Parameters.AddWithValue("@Direccion",  (object?)request.Direccion.NullIfEmpty()  ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Localidad",  (object?)request.Localidad.NullIfEmpty()  ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Provincia",  (object?)request.Provincia.NullIfEmpty()  ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Telefono",   (object?)request.Telefono.NullIfEmpty()   ?? DBNull.Value);
            insert.Parameters.AddWithValue("@Cuit",       (object?)request.Cuit.NullIfEmpty()       ?? DBNull.Value);
            var result = await insert.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        var updateSql = @"
            UPDATE dbo.SUCURSALES
            SET NOMBRE    = @Nombre,
                DIRECCION = @Direccion,
                LOCALIDAD = @Localidad,
                PROVINCIA = @Provincia,
                TELEFONO  = @Telefono,
                CUIT      = @Cuit
            WHERE ID = @IdSucursal
              AND ID_EMPRESA = @IdEmpresa;
            SELECT @IdSucursal;";

        using var update = new SqlCommand(updateSql, connection);
        update.Parameters.AddWithValue("@IdSucursal", idSucursal.Value);
        update.Parameters.AddWithValue("@IdEmpresa",  request.IdEmpresa);
        update.Parameters.AddWithValue("@Nombre",     request.Nombre.Trim());
        update.Parameters.AddWithValue("@Direccion",  (object?)request.Direccion.NullIfEmpty()  ?? DBNull.Value);
        update.Parameters.AddWithValue("@Localidad",  (object?)request.Localidad.NullIfEmpty()  ?? DBNull.Value);
        update.Parameters.AddWithValue("@Provincia",  (object?)request.Provincia.NullIfEmpty()  ?? DBNull.Value);
        update.Parameters.AddWithValue("@Telefono",   (object?)request.Telefono.NullIfEmpty()   ?? DBNull.Value);
        update.Parameters.AddWithValue("@Cuit",       (object?)request.Cuit.NullIfEmpty()       ?? DBNull.Value);
        var updated = await update.ExecuteScalarAsync();
        return Convert.ToInt32(updated);
    }

    public async Task BajaSucursal(int idSucursal, int idEmpresa)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = "UPDATE dbo.SUCURSALES SET ACTIVO = 0 WHERE ID = @IdSucursal AND ID_EMPRESA = @IdEmpresa;";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        await command.ExecuteNonQueryAsync();
    }

    private static DateTime? ParseFecha(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return null;
        if (DateTime.TryParseExact(s.Trim(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt)) return dt;
        if (DateTime.TryParse(s.Trim(), out dt)) return dt;
        return null;
    }
}

internal static class StringExtensions
{
    internal static string? NullIfEmpty(this string? s) => string.IsNullOrWhiteSpace(s) ? null : s;
}
