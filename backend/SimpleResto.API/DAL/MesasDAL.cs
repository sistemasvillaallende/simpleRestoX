using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IMesasDAL
{
    Task<List<Mesa>> GetByIdSalon(int idSalon, int idEmpresa, int idSucursal);
    Task<List<Mesa>> GetLibres(int idSalon, int idEmpresa, int idSucursal);
    Task<List<Mesa>> GetOcupadas(int idEmpresa, int idSucursal);
    Task<List<Mesa>> GetEsperaFacturacion(int idEmpresa, int idSucursal);
    Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal);
    Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
    Task<int> Update(Mesa mesa, SqlConnection connection, SqlTransaction transaction);
    Task UpdateEstado(int idMesa, int estado, SqlConnection connection, SqlTransaction transaction, int idVenta, int idEmpresa, int idSucursal);
    Task UpdateEstado(int idMesa, int estado, int? idComanda, int idEmpresa, int idSucursal);
    Task CambioMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int idEmpresa, int idSucursal);
}

public class MesasDAL : IMesasDAL
{
    private readonly DALBase _dal;
    private readonly ILogger<MesasDAL> _logger;

    public MesasDAL(DALBase dal, ILogger<MesasDAL> logger)
    {
        _dal = dal;
        _logger = logger;
    }

    //Libre = 0
    //Ocupada = 1
    //EsperaFacturacion = 2
    //Deshabilitada = -1

    public async Task<List<Mesa>> GetByIdSalon(int idSalon, int idEmpresa, int idSucursal)
    {
        var mesas = new List<Mesa>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // MULTI-TENANT: Filtro obligatorio por id_empresa e id_sucursal
        var query = @"
            SELECT m.ID_MESA, m.id_empresa, m.id_sucursal, m.ID_SALON, m.NUMERO_MESA,
                   m.DESCRIPCION_MESA,
                   ISNULL(c.CANT_PERSONAS, 0) as CantidadPersonas,
                   ISNULL(c.ESTADO, 0) as IdEstado,
                   c.ID as IdComanda,
                   m.ID_VTA as IdVenta,
                   c.USUARIO_APERTURA as IdUsuario,
                   c.FECHA_APERTURA as FechaApertura,
                   CAST(CASE WHEN m.ESTADO = 1 THEN 1 ELSE 0 END AS BIT) as Activo,
                   s.NOMBRE as NombreSalon,
                   CASE ISNULL(c.ESTADO, 0)
                       WHEN 0 THEN 'Libre'
                       WHEN 1 THEN 'Ocupada'
                       WHEN 2 THEN 'Por Facturar'
                       ELSE 'Desconocido'
                   END as NombreEstado,
                   ISNULL(u.NOMBRE + ' ' + u.APELLIDO, '') as NombreUsuario,
                   CAST(0 AS DECIMAL(18,2)) as ImporteTotal,
                   m.POSICION,
                   m.FORMA
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID 
                AND m.id_empresa = s.ID_EMPRESA 
                AND m.id_sucursal = s.ID_SUCURSAL
            LEFT JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
                AND m.id_empresa = c.ID_EMPRESA 
                AND m.id_sucursal = c.ID_SUCURSAL
                AND c.ESTADO IN (0, 1, 2)
            LEFT JOIN USUARIOS u ON c.USUARIO_APERTURA = u.ID 
                AND m.id_empresa = u.id_empresa 
                AND m.id_sucursal = u.id_sucursal
            WHERE m.ID_SALON = @IdSalon 
              AND m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal
              AND m.ESTADO in (0,1,2)
            ORDER BY m.NUMERO_MESA";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdSalon", idSalon);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            mesas.Add(new Mesa
            {
                IdMesa = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdSalon = reader.GetInt32(3),
                NumeroMesa = reader.GetInt32(4),
                DescripcionMesa = reader.IsDBNull(5) ? null : reader.GetString(5),
                CantidadPersonas = reader.GetInt32(6),
                IdEstado = reader.GetInt32(7),
                IdComanda = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IdVenta = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                IdUsuario = reader.IsDBNull(10) ? null : reader.GetInt32(10),
                FechaApertura = reader.IsDBNull(11) ? null : reader.GetDateTime(11),
                Activo = reader.GetBoolean(12),
                NombreSalon = reader.GetString(13),
                NombreEstado = reader.GetString(14),
                NombreUsuario = reader.IsDBNull(15) ? null : reader.GetString(15),
                ImporteTotal = reader.GetDecimal(16),
                Posicion = reader.GetInt32(17),
                Forma = reader.GetInt32(18)
            });
        }

        _logger.LogInformation("📋 Obtenidas {Count} mesas para salón {IdSalon}", mesas.Count, idSalon);
        return mesas;
    }

    public async Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // MULTI-TENANT: Filtro obligatorio
        var query = @"
            SELECT m.ID_MESA, m.id_empresa, m.id_sucursal, m.ID_SALON, m.NUMERO_MESA, 
                   m.DESCRIPCION_MESA,
                   ISNULL(c.CANT_PERSONAS, 0) as CantidadPersonas,
                   ISNULL(c.ESTADO, 0) as IdEstado,
                   c.ID as IdComanda,
                   c.USUARIO_APERTURA as IdUsuario,
                   c.FECHA_APERTURA as FechaApertura,
                   CAST(CASE WHEN m.ESTADO = 1 THEN 1 ELSE 0 END AS BIT) as Activo,
                   s.NOMBRE as NombreSalon
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID 
                AND m.id_empresa = s.ID_EMPRESA 
                AND m.id_sucursal = s.ID_SUCURSAL
            LEFT JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
                AND m.id_empresa = c.ID_EMPRESA 
                AND m.id_sucursal = c.ID_SUCURSAL
                AND c.ESTADO IN (0, 1, 2)
            WHERE m.ID_MESA = @IdMesa 
              AND m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Mesa
            {
                IdMesa = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdSalon = reader.GetInt32(3),
                NumeroMesa = reader.GetInt32(4),
                DescripcionMesa = reader.IsDBNull(5) ? null : reader.GetString(5),
                CantidadPersonas = reader.GetInt32(6),
                IdEstado = reader.GetInt32(7),
                IdComanda = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IdUsuario = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                FechaApertura = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                Activo = reader.GetBoolean(11),
                NombreSalon = reader.GetString(12)
            };
        }

        return null;
    }

    public async Task<Mesa?> GetByPk(int idMesa, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        // MULTI-TENANT: Filtro obligatorio - versión con transacción
        var query = @"
            SELECT m.ID_MESA, m.id_empresa, m.id_sucursal, m.ID_SALON, m.NUMERO_MESA, 
                   m.DESCRIPCION_MESA,
                   ISNULL(c.CANT_PERSONAS, 0) as CantidadPersonas,
                   ISNULL(c.ESTADO, 0) as IdEstado,
                   c.ID as IdComanda,
                   c.USUARIO_APERTURA as IdUsuario,
                   c.FECHA_APERTURA as FechaApertura,
                   CAST(CASE WHEN m.ESTADO = 1 THEN 1 ELSE 0 END AS BIT) as Activo,
                   s.NOMBRE as NombreSalon
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID 
                AND m.id_empresa = s.ID_EMPRESA 
                AND m.id_sucursal = s.ID_SUCURSAL
            LEFT JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
                AND m.id_empresa = c.ID_EMPRESA 
                AND m.id_sucursal = c.ID_SUCURSAL
                AND c.ESTADO IN (0, 1, 2)
            WHERE m.ID_MESA = @IdMesa 
              AND m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal";

        using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Mesa
            {
                IdMesa = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdSalon = reader.GetInt32(3),
                NumeroMesa = reader.GetInt32(4),
                DescripcionMesa = reader.IsDBNull(5) ? null : reader.GetString(5),
                CantidadPersonas = reader.GetInt32(6),
                IdEstado = reader.GetInt32(7),
                IdComanda = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IdUsuario = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                FechaApertura = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                Activo = reader.GetBoolean(11),
                NombreSalon = reader.GetString(12)
            };
        }

        return null;
    }

    public async Task<int> Update(Mesa mesa, SqlConnection connection, SqlTransaction transaction)
    {
        // NOTE: The operational state (Libre/Ocupada/Por Facturar) is stored in COMANDA table, not MESAS
        // MESAS only has physical state (ESTADO: 1=Active, -1=Disabled for physical configuration)
        // The IdEstado, IdComanda, IdUsuario, FechaApertura are calculated fields from JOIN with COMANDA
        // So this method doesn't need to do anything - the state is managed by inserting/updating COMANDA
        _logger.LogDebug("✓ Mesa operational state managed by COMANDA table - IdMesa: {IdMesa}, IdComanda: {IdComanda}",
            mesa.IdMesa, mesa.IdComanda);
        return 1;

        /* ORIGINAL CODE - TRIES TO UPDATE NON-EXISTENT COLUMNS IN MESAS
        // MULTI-TENANT: UPDATE también filtra por id_empresa e id_sucursal
        var query = @"
            UPDATE MESAS 
            SET IdEstado = @IdEstado,
                IdComanda = @IdComanda,
                IdUsuario = @IdUsuario,
                FechaApertura = @FechaApertura
            WHERE ID_MESA = @IdMesa 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.AddWithValue("@IdEstado", mesa.IdEstado);
        command.Parameters.AddWithValue("@IdComanda", (object?)mesa.IdComanda ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdUsuario", (object?)mesa.IdUsuario ?? DBNull.Value);
        command.Parameters.AddWithValue("@FechaApertura", (object?)mesa.FechaApertura ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdMesa", mesa.IdMesa);
        command.Parameters.AddWithValue("@IdEmpresa", mesa.IdEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", mesa.IdSucursal);

        return await command.ExecuteNonQueryAsync();
        */
    }

    public async Task UpdateEstado(int idMesa, int estado, SqlConnection connection, SqlTransaction transaction, int idVenta, int idEmpresa, int idSucursal)
    {

        try
        {
            // Implementación: Actualizar estado de mesa en la base de datos
            var query = @"UPDATE MESAS SET ESTADO=@ESTADO, ID_VTA=@ID_VENTA 
                      WHERE ID_MESA=@ID_MESA AND 
                        ID_EMPRESA=@ID_EMPRESA AND 
                        ID_SUCURSAL=@ID_SUCURSAL";
            using var command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@ESTADO", estado);
            command.Parameters.AddWithValue("@ID_VENTA", idVenta);
            command.Parameters.AddWithValue("@ID_MESA", idMesa);
            command.Parameters.AddWithValue("@ID_EMPRESA", idEmpresa);
            command.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
            await command.ExecuteNonQueryAsync();

        }
        catch (SqlException sqlEx)
        {
            _logger.LogError(sqlEx, "SQL Exception en UPDATE MESAS: {Message}", sqlEx.Message);
            throw new Exception($"SQL Error en UPDATE MESAS: {sqlEx.Message}", sqlEx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception en UPDATE MESAS: {Message}", ex.Message);
            throw;
        }
    }

    public async Task<List<Mesa>> GetLibres(int idSalon, int idEmpresa, int idSucursal)
    {
        var mesas = new List<Mesa>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT m.ID_MESA, m.id_empresa, m.id_sucursal, m.ID_SALON, m.NUMERO_MESA, 
                   m.DESCRIPCION_MESA,
                   0 as CantidadPersonas,
                   0 as IdEstado,
                   NULL as IdComanda,
                   NULL as IdUsuario,
                   NULL as FechaApertura,
                   CAST(CASE WHEN m.ESTADO = 1 THEN 1 ELSE 0 END AS BIT) as Activo,
                   s.NOMBRE as NombreSalon,
                   m.POSICION,
                   m.FORMA
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID 
                AND m.id_empresa = s.ID_EMPRESA 
                AND m.id_sucursal = s.ID_SUCURSAL
            WHERE m.ID_SALON = @IdSalon 
              AND NOT EXISTS (SELECT 1 FROM COMANDA c 
                              WHERE c.ID_MESA = m.ID_MESA 
                                AND c.ID_EMPRESA = m.id_empresa 
                                AND c.ID_SUCURSAL = m.id_sucursal
                                AND c.ESTADO IN (1, 2))
              AND m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal
              AND m.ESTADO = 1
            ORDER BY m.NUMERO_MESA";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdSalon", idSalon);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            mesas.Add(new Mesa
            {
                IdMesa = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdSalon = reader.GetInt32(3),
                NumeroMesa = reader.GetInt32(4),
                DescripcionMesa = reader.IsDBNull(5) ? null : reader.GetString(5),
                CantidadPersonas = reader.GetInt32(6),
                IdEstado = reader.GetInt32(7),
                IdComanda = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IdUsuario = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                FechaApertura = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                Activo = reader.GetBoolean(11),
                NombreSalon = reader.GetString(12),
                Posicion = reader.GetInt32(13),
                Forma = reader.GetInt32(14)
            });
        }

        return mesas;
    }

    public async Task<List<Mesa>> GetOcupadas(int idEmpresa, int idSucursal)
    {
        var mesas = new List<Mesa>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT m.ID_MESA, m.id_empresa, m.id_sucursal, m.ID_SALON, m.NUMERO_MESA, 
                   m.DESCRIPCION_MESA,
                   c.CANT_PERSONAS as CantidadPersonas,
                   c.ESTADO as IdEstado,
                   c.ID as IdComanda,
                   c.USUARIO_APERTURA as IdUsuario,
                   c.FECHA_APERTURA as FechaApertura,
                   CAST(1 AS BIT) as Activo,
                   s.NOMBRE as NombreSalon,
                   'Ocupada' as NombreEstado,
                   ISNULL(u.NOMBRE + ' ' + u.APELLIDO, '') as NombreUsuario,
                   CAST(0 AS DECIMAL(18,2)) as ImporteTotal
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID 
                AND m.id_empresa = s.ID_EMPRESA 
                AND m.id_sucursal = s.ID_SUCURSAL
            INNER JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
                AND m.id_empresa = c.ID_EMPRESA 
                AND m.id_sucursal = c.ID_SUCURSAL
                AND c.ESTADO = 1
            LEFT JOIN USUARIOS u ON c.USUARIO_APERTURA = u.ID 
                AND m.id_empresa = u.id_empresa 
                AND m.id_sucursal = u.id_sucursal
            WHERE m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal
              AND m.ESTADO = 1
            ORDER BY m.NUMERO_MESA";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            mesas.Add(new Mesa
            {
                IdMesa = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdSalon = reader.GetInt32(3),
                NumeroMesa = reader.GetInt32(4),
                DescripcionMesa = reader.IsDBNull(5) ? null : reader.GetString(5),
                CantidadPersonas = reader.GetInt32(6),
                IdEstado = reader.GetInt32(7),
                IdComanda = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IdUsuario = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                FechaApertura = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                Activo = reader.GetBoolean(11),
                NombreSalon = reader.GetString(12),
                NombreEstado = reader.GetString(13),
                NombreUsuario = reader.IsDBNull(14) ? null : reader.GetString(14),
                ImporteTotal = reader.GetDecimal(15)
            });
        }

        return mesas;
    }

    public async Task<List<Mesa>> GetEsperaFacturacion(int idEmpresa, int idSucursal)
    {
        var mesas = new List<Mesa>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT m.ID_MESA, m.id_empresa, m.id_sucursal, m.ID_SALON, m.NUMERO_MESA,
                   m.DESCRIPCION_MESA,
                   ISNULL(c.CANT_PERSONAS, 0) as CantidadPersonas,
                   c.ESTADO as IdEstado,
                   c.ID as IdComanda,
                   m.ID_VTA as IdVenta,
                   c.USUARIO_APERTURA as IdUsuario,
                   c.FECHA_APERTURA as FechaApertura,
                   CAST(1 AS BIT) as Activo,
                   s.NOMBRE as NombreSalon,
                   'Espera Facturación' as NombreEstado,
                   ISNULL(u.NOMBRE + ' ' + u.APELLIDO, '') as NombreUsuario,
                   CAST(0 AS DECIMAL(18,2)) as ImporteTotal
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID 
                AND m.id_empresa = s.ID_EMPRESA 
                AND m.id_sucursal = s.ID_SUCURSAL
            INNER JOIN COMANDA c ON m.ID_MESA = c.ID_MESA 
                AND m.id_empresa = c.ID_EMPRESA 
                AND m.id_sucursal = c.ID_SUCURSAL
                AND c.ESTADO = 2
            LEFT JOIN USUARIOS u ON c.USUARIO_APERTURA = u.ID 
                AND m.id_empresa = u.id_empresa 
                AND m.id_sucursal = u.id_sucursal
            WHERE m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal
              AND m.ESTADO = 2
            ORDER BY m.NUMERO_MESA";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            mesas.Add(new Mesa
            {
                IdMesa = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdSalon = reader.GetInt32(3),
                NumeroMesa = reader.GetInt32(4),
                DescripcionMesa = reader.IsDBNull(5) ? null : reader.GetString(5),
                CantidadPersonas = reader.GetInt32(6),
                IdEstado = reader.GetInt32(7),
                IdComanda = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                IdVenta = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                IdUsuario = reader.IsDBNull(10) ? null : reader.GetInt32(10),
                FechaApertura = reader.IsDBNull(11) ? null : reader.GetDateTime(11),
                Activo = reader.GetBoolean(12),
                NombreSalon = reader.GetString(13),
                NombreEstado = reader.GetString(14),
                NombreUsuario = reader.IsDBNull(15) ? null : reader.GetString(15),
                ImporteTotal = reader.IsDBNull(16) ? 0m : Convert.ToDecimal(reader[16])
            });
        }

        return mesas;
    }

    public async Task UpdateEstado(int idMesa, int estado, int? idComanda, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // Estado 1 = Ocupada -> Crear nueva COMANDA si no existe
        if (estado == 1 && !idComanda.HasValue)
        {
            // Verificar si ya existe una comanda abierta para esta mesa
            var checkQuery = @"
                SELECT TOP 1 ID 
                FROM COMANDA 
                WHERE ID_MESA = @IdMesa 
                  AND ESTADO = 1
                  AND id_empresa = @IdEmpresa 
                  AND id_sucursal = @IdSucursal";

            using var checkCmd = new SqlCommand(checkQuery, connection);
            checkCmd.Parameters.AddWithValue("@IdMesa", idMesa);
            checkCmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            checkCmd.Parameters.AddWithValue("@IdSucursal", idSucursal);

            var existingComanda = await checkCmd.ExecuteScalarAsync();
            if (existingComanda != null)
            {
                _logger.LogInformation("✅ Mesa {IdMesa} ya tiene comanda abierta {IdComanda}", idMesa, existingComanda);
                return;
            }

            // Crear nueva COMANDA (ESTADO 1=Abierta en legacy)
            var insertQuery = @"
                INSERT INTO COMANDA (
                    id_empresa, id_sucursal, ID_MESA, USUARIO_APERTURA,
                    ESTADO, FECHA_APERTURA, CANT_PERSONAS
                )
                VALUES (
                    @IdEmpresa, @IdSucursal, @IdMesa, 1,
                    1, GETDATE(), 1
                )";

            using var insertCmd = new SqlCommand(insertQuery, connection);
            insertCmd.Parameters.AddWithValue("@IdMesa", idMesa);
            insertCmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            insertCmd.Parameters.AddWithValue("@IdSucursal", idSucursal);

            await insertCmd.ExecuteNonQueryAsync();
            _logger.LogInformation("✅ Nueva comanda creada para mesa {IdMesa}", idMesa);
        }
        // Estado 1 = Ocupada -> Cerrar COMANDA existente
        // Nota: En legacy, cerrar una comanda se hace actualizando su ESTADO a 2 (Por Facturar) y seteando FECHA_CIERRE
        else if (estado == 1 && idComanda.HasValue)
        {
            var closeQuery = @"
                UPDATE COMANDA 
                SET ESTADO = 2,
                    FECHA_CIERRE = GETDATE()
                WHERE ID = @IdComanda 
                  AND id_empresa = @IdEmpresa 
                  AND id_sucursal = @IdSucursal";

            using var closeCmd = new SqlCommand(closeQuery, connection);
            closeCmd.Parameters.AddWithValue("@IdComanda", idComanda.Value);
            closeCmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            closeCmd.Parameters.AddWithValue("@IdSucursal", idSucursal);

            await closeCmd.ExecuteNonQueryAsync();
            _logger.LogInformation("✅ Comanda {IdComanda} cerrada para mesa {IdMesa}", idComanda, idMesa);
        }
    }

    public async Task CambioMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // Verificar que la comanda existe y está en la mesa origen
        var verifyQuery = @"
            SELECT ID_MESA, ESTADO 
            FROM COMANDA 
            WHERE ID = @IdComanda 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var verifyCmd = new SqlCommand(verifyQuery, connection);
        verifyCmd.Parameters.AddWithValue("@IdComanda", idComanda);
        verifyCmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        verifyCmd.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await verifyCmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            throw new Exception($"Comanda {idComanda} no encontrada");
        }

        var currentMesa = reader.GetInt32(0);
        var estadoComanda = reader.GetInt32(1);
        await reader.CloseAsync();

        if (currentMesa != idMesaLiberar)
        {
            throw new Exception($"La comanda {idComanda} no está en la mesa {idMesaLiberar}");
        }

        if (estadoComanda != 1) // 1 = Abierta en legacy
        {
            throw new Exception($"La comanda {idComanda} no está abierta (estado: {estadoComanda})");
        }

        // Actualizar ID_MESA en COMANDA
        var updateQuery = @"
            UPDATE COMANDA 
            SET ID_MESA = @IdMesaOcupar
            WHERE ID = @IdComanda 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var updateCmd = new SqlCommand(updateQuery, connection);
        updateCmd.Parameters.AddWithValue("@IdMesaOcupar", idMesaOcupar);
        updateCmd.Parameters.AddWithValue("@IdComanda", idComanda);
        updateCmd.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        updateCmd.Parameters.AddWithValue("@IdSucursal", idSucursal);

        var rowsAffected = await updateCmd.ExecuteNonQueryAsync();
        if (rowsAffected == 0)
        {
            throw new Exception($"No se pudo actualizar la comanda {idComanda}");
        }

        _logger.LogInformation("✅ Comanda {IdComanda} movida de mesa {MesaOrigen} a mesa {MesaDestino}",
            idComanda, idMesaLiberar, idMesaOcupar);

        /* ORIGINAL CODE - TRIES TO UPDATE NON-EXISTENT COLUMNS IN MESAS
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();
        
        using var transaction = connection.BeginTransaction();

        try
        {
            // 1. Liberar mesa original
            var queryLiberar = @"
                UPDATE MESAS 
                SET IdEstado = 0, IdComanda = NULL 
                WHERE ID_MESA = @IdMesa 
                  AND id_empresa = @IdEmpresa 
                  AND id_sucursal = @IdSucursal";

            using var cmdLiberar = new SqlCommand(queryLiberar, connection, transaction);
            cmdLiberar.Parameters.AddWithValue("@IdMesa", idMesaLiberar);
            cmdLiberar.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            cmdLiberar.Parameters.AddWithValue("@IdSucursal", idSucursal);
            await cmdLiberar.ExecuteNonQueryAsync();

            // 2. Ocupar nueva mesa
            var queryOcupar = @"
                UPDATE MESAS 
                SET IdEstado = 1, IdComanda = @IdComanda 
                WHERE ID_MESA = @IdMesa 
                  AND id_empresa = @IdEmpresa 
                  AND id_sucursal = @IdSucursal";

            using var cmdOcupar = new SqlCommand(queryOcupar, connection, transaction);
            cmdOcupar.Parameters.AddWithValue("@IdComanda", idComanda);
            cmdOcupar.Parameters.AddWithValue("@IdMesa", idMesaOcupar);
            cmdOcupar.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            cmdOcupar.Parameters.AddWithValue("@IdSucursal", idSucursal);
            await cmdOcupar.ExecuteNonQueryAsync();

            // 3. Actualizar comanda
            var queryComanda = @"
                UPDATE COMANDA 
                SET IdMesa = @IdMesa 
                WHERE IdComanda = @IdComanda 
                  AND IdEmpresa = @IdEmpresa 
                  AND IdSucursal = @IdSucursal";

            using var cmdComanda = new SqlCommand(queryComanda, connection, transaction);
            cmdComanda.Parameters.AddWithValue("@IdMesa", idMesaOcupar);
            cmdComanda.Parameters.AddWithValue("@IdComanda", idComanda);
            cmdComanda.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            cmdComanda.Parameters.AddWithValue("@IdSucursal", idSucursal);
            await cmdComanda.ExecuteNonQueryAsync();

            transaction.Commit();

            _logger.LogInformation("✅ Cambio de mesa exitoso - Comanda: {IdComanda}, De: {IdMesaLiberar} a {IdMesaOcupar}",
                idComanda, idMesaLiberar, idMesaOcupar);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "❌ Error en cambio de mesa - Comanda: {IdComanda}", idComanda);
            throw;
        }
        */
    }
}

public interface ISalonesDAL
{
    Task<List<Salon>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal);
    Task<Salon?> GetById(int id, int idEmpresa, int idSucursal);
    Task<int> Insert(string nombre, int idEmpresa, int idSucursal);
    Task Update(int id, string nombre, int idEmpresa, int idSucursal);
    Task Delete(int id, int idEmpresa, int idSucursal);
}

public class SalonesDAL : ISalonesDAL
{
    private readonly DALBase _dal;

    public SalonesDAL(DALBase dal)
    {
        _dal = dal;
    }

    public async Task<List<Salon>> GetByEmpresaYSucursal(int idEmpresa, int idSucursal)
    {
        var salones = new List<Salon>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // MULTI-TENANT: Filtro obligatorio
        var query = @"
            SELECT ID, ID_EMPRESA, ID_SUCURSAL, NOMBRE
            FROM SALONES
            WHERE ID_EMPRESA = @IdEmpresa 
              AND ID_SUCURSAL = @IdSucursal
            ORDER BY NOMBRE";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            salones.Add(new Salon
            {
                IdSalon = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                Nombre = reader.GetString(3),
                Activo = true
            });
        }

        return salones;
    }

    public async Task<Salon?> GetById(int id, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            SELECT ID, ID_EMPRESA, ID_SUCURSAL, NOMBRE
            FROM SALONES
            WHERE ID = @Id AND ID_EMPRESA = @IdEmpresa AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Salon
            {
                IdSalon = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                Nombre = reader.GetString(3),
                Activo = true
            };
        }

        return null;
    }

    public async Task<int> Insert(string nombre, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            INSERT INTO SALONES (NOMBRE, ID_EMPRESA, ID_SUCURSAL)
            VALUES (@Nombre, @IdEmpresa, @IdSucursal);
            SELECT CAST(SCOPE_IDENTITY() as int)";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Nombre", nombre);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task Update(int id, string nombre, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var query = @"
            UPDATE SALONES
            SET NOMBRE = @Nombre
            WHERE ID = @Id AND ID_EMPRESA = @IdEmpresa AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Nombre", nombre);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Delete(int id, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        // Primero eliminar las mesas del salón
        var queryMesas = @"
            DELETE FROM MESAS
            WHERE ID_SALON = @Id AND id_empresa = @IdEmpresa AND id_sucursal = @IdSucursal";

        using var cmdMesas = new SqlCommand(queryMesas, connection);
        cmdMesas.Parameters.AddWithValue("@Id", id);
        cmdMesas.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        cmdMesas.Parameters.AddWithValue("@IdSucursal", idSucursal);
        await cmdMesas.ExecuteNonQueryAsync();

        // Luego eliminar el salón
        var query = @"
            DELETE FROM SALONES
            WHERE ID = @Id AND ID_EMPRESA = @IdEmpresa AND ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }
}
