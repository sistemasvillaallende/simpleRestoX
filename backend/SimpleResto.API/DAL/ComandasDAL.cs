using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IComandasDAL
{
    Task<int> Insert(Comanda comanda, SqlConnection connection, SqlTransaction transaction);
    Task<Comanda?> GetByPk(int idComanda, int idEmpresa, int idSucursal);
    Task<Comanda?> GetByPk(int idComanda, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
    //Task<int> UpdateImporteTotal(int idComanda, decimal importeTotal, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
    Task Delete(int idComanda, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
    Task UpdateEstado(int idComanda, int idUsuario, int estado, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
}

public class ComandasDAL : IComandasDAL
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ComandasDAL> _logger;

    public ComandasDAL(IConfiguration configuration, ILogger<ComandasDAL> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<int> Insert(Comanda comanda, SqlConnection connection, SqlTransaction transaction)
    {
        try
        {
            // MULTI-TENANT: INSERT incluye ID_EMPRESA e ID_SUCURSAL (MAYÚSCULAS en sistema legacy)
            var query = @"
                INSERT INTO COMANDA (FECHA_APERTURA, USUARIO_APERTURA, ID_MESA, ID_CLIENTE, ESTADO, CANT_PERSONAS, OBS, ID_EMPRESA, ID_SUCURSAL)
                VALUES (@FechaApertura, @IdUsuarioApertura, @IdMesa, @IdCliente, @IdEstado, @CantidadPersonas, @Observaciones, @IdEmpresa, @IdSucursal);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            _logger.LogInformation("🔍 Insertando comanda - Mesa:{Mesa}, Empresa:{Emp}, Sucursal:{Suc}, Usuario:{Usr}",
                comanda.IdMesa, comanda.IdEmpresa, comanda.IdSucursal, comanda.IdUsuarioApertura);

            using var command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@FechaApertura", comanda.FechaApertura);
            command.Parameters.AddWithValue("@IdUsuarioApertura", comanda.IdUsuarioApertura);
            command.Parameters.AddWithValue("@IdMesa", comanda.IdMesa);
            command.Parameters.AddWithValue("@IdCliente", (object?)comanda.IdCliente ?? DBNull.Value);
            command.Parameters.AddWithValue("@IdEstado", comanda.IdEstado);
            command.Parameters.AddWithValue("@CantidadPersonas", comanda.CantidadPersonas);
            command.Parameters.AddWithValue("@Observaciones", (object?)comanda.Observaciones ?? DBNull.Value);
            command.Parameters.AddWithValue("@IdEmpresa", comanda.IdEmpresa);
            command.Parameters.AddWithValue("@IdSucursal", comanda.IdSucursal);

            var idComanda = (int)(await command.ExecuteScalarAsync())!;
            _logger.LogInformation("✅ Comanda creada: IdComanda={IdComanda}, Mesa={IdMesa}", idComanda, comanda.IdMesa);

            return idComanda;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al insertar comanda - Mesa:{Mesa}, Error:{Error}",
                comanda.IdMesa, ex.Message);
            throw;
        }
    }

    public async Task<Comanda?> GetByPk(int idComanda, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        // MULTI-TENANT: Filtro obligatorio - Usar nombres de columnas del sistema legacy
        // CLIENTES no tiene RAZON_SOCIAL, tiene APELLIDO + NOMBRE
        var query = @"
            SELECT c.ID, c.ID_EMPRESA, c.ID_SUCURSAL, c.ID_MESA, c.USUARIO_APERTURA, 
                   c.FECHA_APERTURA, c.ID_CLIENTE, c.CANT_PERSONAS, c.OBS, 
                   c.ESTADO, c.FECHA_CIERRE, c.USUARIO_CIERRE,
                   ISNULL((SELECT SUM(d.PRECIO) 
                           FROM DETALLE_COMANDA d 
                           WHERE d.ID_COMANDA = c.ID AND 
                                 d.ID_EMPRESA = c.ID_EMPRESA AND 
                                 d.ID_SUCURSAL = c.ID_SUCURSAL), 0) AS ImporteTotal,
                   m.NUMERO_MESA,
                   ISNULL(u.NOMBRE + ' ' + u.APELLIDO, '') as NombreUsuarioApertura,
                   ISNULL(cl.APELLIDO + ' ' + cl.NOMBRE, '') as NombreCliente
            FROM COMANDA c
            INNER JOIN MESAS m ON c.ID_MESA = m.ID_MESA 
                AND c.ID_EMPRESA = m.id_empresa 
                AND c.ID_SUCURSAL = m.id_sucursal
            LEFT JOIN USUARIOS u ON c.USUARIO_APERTURA = u.ID 
                AND c.ID_EMPRESA = u.id_empresa 
                AND c.ID_SUCURSAL = u.id_sucursal
            LEFT JOIN CLIENTES cl ON c.ID_CLIENTE = cl.ID
            WHERE c.ID = @IdComanda 
              AND c.ID_EMPRESA = @IdEmpresa 
              AND c.ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        //command.Parameters.AddWithValue("@observaciones", observaciones);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Comanda
            {
                IdComanda = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdMesa = reader.GetInt32(3),
                IdUsuarioApertura = reader.GetInt32(4),
                FechaApertura = reader.GetDateTime(5),
                IdCliente = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                CantidadPersonas = reader.GetInt32(7),
                Observaciones = reader.IsDBNull(8) ? null : reader.GetString(8),
                IdEstado = reader.GetInt32(9),
                FechaCierre = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                IdUsuarioCierre = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                ImporteTotal = reader.IsDBNull(12) ? 0 : reader.GetDecimal(12),
                NumeroMesa = reader.GetInt32(13),
                NombreUsuarioApertura = reader.GetString(14),
                NombreCliente = reader.IsDBNull(15) ? null : reader.GetString(15)
            };
        }

        return null;
    }

    //public async Task<int> UpdateImporteTotal(int idComanda, decimal importeTotal, int idEmpresa, int idSucursal,
    //                                           SqlConnection connection, SqlTransaction transaction)
    //{
    //    // MULTI-TENANT: UPDATE con filtro de seguridad
    //    var query = @"
    //        UPDATE COMANDA 
    //        SET ImporteTotal = @ImporteTotal
    //        WHERE IdComanda = @IdComanda 
    //          AND IdEmpresa = @IdEmpresa 
    //          AND IdSucursal = @IdSucursal";

    //    using var command = new SqlCommand(query, connection, transaction);
    //    command.Parameters.AddWithValue("@ImporteTotal", importeTotal);
    //    command.Parameters.AddWithValue("@IdComanda", idComanda);
    //    command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
    //    command.Parameters.AddWithValue("@IdSucursal", idSucursal);

    //    return await command.ExecuteNonQueryAsync();
    //}

    public async Task<Comanda?> GetByPk(int idComanda, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        // MULTI-TENANT: Filtro obligatorio
        var query = @"
            SELECT c.ID, c.ID_EMPRESA, c.ID_SUCURSAL, c.ID_MESA, c.USUARIO_APERTURA, 
                   c.FECHA_APERTURA, c.ID_CLIENTE, c.CANT_PERSONAS, c.OBS, 
                   c.ESTADO, c.FECHA_CIERRE, c.USUARIO_CIERRE,
                   m.NUMERO_MESA,
                   ISNULL(u.NOMBRE + ' ' + u.APELLIDO, '') as NombreUsuarioApertura,
                   ISNULL(cl.APELLIDO + ' ' + cl.NOMBRE, '') as NombreCliente
            FROM COMANDA c
            INNER JOIN MESAS m ON c.ID_MESA = m.ID_MESA 
                AND c.ID_EMPRESA = m.id_empresa 
                AND c.ID_SUCURSAL = m.id_sucursal
            LEFT JOIN USUARIOS u ON c.USUARIO_APERTURA = u.ID 
                AND c.ID_EMPRESA = u.id_empresa 
                AND c.ID_SUCURSAL = u.id_sucursal
            LEFT JOIN CLIENTES cl ON c.ID_CLIENTE = cl.ID
            WHERE c.ID = @IdComanda 
              AND c.ID_EMPRESA = @IdEmpresa 
              AND c.ID_SUCURSAL = @IdSucursal";

        using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Comanda
            {
                IdComanda = reader.GetInt32(0),
                IdEmpresa = reader.GetInt32(1),
                IdSucursal = reader.GetInt32(2),
                IdMesa = reader.GetInt32(3),
                IdUsuarioApertura = reader.GetInt32(4),
                FechaApertura = reader.GetDateTime(5),
                IdCliente = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                CantidadPersonas = reader.GetInt32(7),
                Observaciones = reader.IsDBNull(8) ? null : reader.GetString(8),
                IdEstado = reader.GetInt32(9),
                ImporteTotal = 0,
                FechaCierre = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                IdUsuarioCierre = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                NumeroMesa = reader.GetInt32(12),
                NombreUsuarioApertura = reader.GetString(13),
                NombreCliente = reader.IsDBNull(14) ? null : reader.GetString(14)
            };
        }

        return null;
    }

    public async Task Delete(int idComanda, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        try
        {
            // MULTI-TENANT: DELETE con filtros obligatorios
            var query = @"
                DELETE FROM COMANDA 
                WHERE ID = @IdComanda 
                  AND ID_EMPRESA = @IdEmpresa 
                  AND ID_SUCURSAL = @IdSucursal";

            using var command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@IdComanda", idComanda);
            command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
            command.Parameters.AddWithValue("@IdSucursal", idSucursal);

            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
            {
                throw new InvalidOperationException("No se pudo eliminar la comanda. Verifique que exista y pertenezca a la empresa/sucursal.");
            }

            _logger.LogInformation("✅ Comanda eliminada: IdComanda={IdComanda}", idComanda);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al eliminar comanda - IdComanda:{IdComanda}, Error:{Error}",
                idComanda, ex.Message);
            throw;
        }
    }

    public async Task UpdateEstado(int idComanda, int idUsuario, int estado, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        try
        {
            // Implementación: Actualizar estado de comanda en la base de datos
            // Ejemplo:
            var query = @"UPDATE COMANDA SET ESTADO=@ESTADO, 
                           USUARIO_CIERRE=@USUARIO_CIERRE, 
                           FECHA_CIERRE=GETDATE() 
                          WHERE ID=@ID_COMANDA AND ID_EMPRESA=@ID_EMPRESA AND ID_SUCURSAL=@ID_SUCURSAL";
            using var command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@ESTADO", estado);
            command.Parameters.AddWithValue("@USUARIO_CIERRE", idUsuario);
            command.Parameters.AddWithValue("@ID_COMANDA", idComanda);
            command.Parameters.AddWithValue("@ID_EMPRESA", idEmpresa);
            command.Parameters.AddWithValue("@ID_SUCURSAL", idSucursal);
            await command.ExecuteNonQueryAsync();
        }
        catch (SqlException sqlEx)
        {
            _logger.LogError(sqlEx, "SQL Exception en UpdateEstado: {Message}", sqlEx.Message);
            throw new Exception($"SQL Error en UpdateEstado: {sqlEx.Message}", sqlEx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception en UpdateEstado: {Message}", ex.Message);
            throw;
        }
    }
}

public interface IDetalleComandasDAL
{
    Task<int> Insert(DetalleComanda detalle, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction);
    Task<List<DetalleComanda>> GetByIdComanda(int idComanda, int idEmpresa, int idSucursal);
    Task<List<DetalleComanda>> GetByComanda(int idComanda, SqlConnection connection, SqlTransaction transaction);
}

public class DetalleComandasDAL : IDetalleComandasDAL
{
    private readonly IConfiguration _configuration;

    public DetalleComandasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<int> Insert(DetalleComanda detalle, int idEmpresa, int idSucursal, SqlConnection connection, SqlTransaction transaction)
    {
        if (detalle.EsNuevo)
        {
            var query = @"
            INSERT INTO DETALLE_COMANDA (
                ID_COMANDA, ID_PRODUCTO, FECHA_AGREGA, USUARIO_AGREGA, OBS, PRECIO, ESTADO, USUARIO_ESTADO, LOTE, IMPRESO, ANULADO, id_empresa, id_sucursal
            ) VALUES (
                @ID_COMANDA, @ID_PRODUCTO, @FECHA_AGREGA, @USUARIO_AGREGA, @OBS, @PRECIO, @ESTADO, @USUARIO_ESTADO, @LOTE, @IMPRESO, @ANULADO, @id_empresa, @id_sucursal
            );
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var command = new SqlCommand(query, connection, transaction);
            command.Parameters.AddWithValue("@ID_COMANDA", detalle.IdComanda);
            command.Parameters.AddWithValue("@ID_PRODUCTO", detalle.IdProducto);
            command.Parameters.AddWithValue("@FECHA_AGREGA", detalle.FechaHora);
            command.Parameters.AddWithValue("@USUARIO_AGREGA", detalle.IdUsuario);
            command.Parameters.AddWithValue("@OBS", (object?)detalle.Observaciones ?? DBNull.Value);
            command.Parameters.AddWithValue("@PRECIO", detalle.Precio);
            command.Parameters.AddWithValue("@ESTADO", DBNull.Value); // Asignar valor real si corresponde
            command.Parameters.AddWithValue("@USUARIO_ESTADO", DBNull.Value); // Asignar valor real si corresponde
            command.Parameters.AddWithValue("@LOTE", DBNull.Value); // Asignar valor real si corresponde
            command.Parameters.AddWithValue("@IMPRESO", false); // O el valor real si corresponde
            command.Parameters.AddWithValue("@ANULADO", false); // O el valor real si corresponde
            command.Parameters.AddWithValue("@id_empresa", idEmpresa); // Asignar valor real si corresponde
            command.Parameters.AddWithValue("@id_sucursal", idSucursal); // Asignar valor real si corresponde

            var result = await command.ExecuteScalarAsync();
            return result != null ? Convert.ToInt32(result) : 0;
        }
        return 0; // No se inserta si no es nuevo

    }

    public async Task<List<DetalleComanda>> GetByIdComanda(int idComanda, int idEmpresa, int idSucursal)
    {
        var detalles = new List<DetalleComanda>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        // JOIN con tabla COMANDA para validar tenant
        //var query = @"
        //    SELECT dc.IdDetalleComanda, dc.IdComanda, dc.IdProducto, dc.Cantidad, dc.Precio, dc.Importe, 
        //           dc.Observaciones, dc.FechaHora, dc.IdUsuario, dc.Impreso,
        //           p.Nombre as NombreProducto
        //    FROM DETALLE_COMANDA dc
        //    INNER JOIN COMANDA c ON dc.IdComanda = c.IdComanda
        //    INNER JOIN PRODUCTOS p ON dc.IdProducto = p.IdProducto AND c.IdEmpresa = p.IdEmpresa
        //    WHERE dc.IdComanda = @IdComanda 
        //      AND c.IdEmpresa = @IdEmpresa 
        //      AND c.IdSucursal = @IdSucursal
        //    ORDER BY dc.FechaHora";

        var query = @"
                           SELECT dc.id, dc.ID_COMANDA, dc.ID_PRODUCTO, CAST(1 AS DECIMAL(18,2)) as Cantidad, 
                               dc.Precio, dc.Precio as Importe, dc.Obs, dc.Fecha_agrega, dc.USUARIO_AGREGA, dc.ANULADO, dc.IMPRESO,
                               p.Nombre as NombreProducto
                        FROM DETALLE_COMANDA dc
                        INNER JOIN COMANDA c ON dc.id_comanda = c.id
                        INNER JOIN PRODUCTOS p ON dc.id_producto = p.id AND c.id_empresa = p.id_empresa
                        WHERE dc.id_comanda = @IdComanda
                            AND c.id_empresa = @IdEmpresa
                            AND c.id_sucursal = @IdSucursal
                        ORDER BY dc.Fecha_agrega";


        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdComanda", idComanda);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            detalles.Add(new DetalleComanda
            {
                IdDetalleComanda = reader.GetInt32(0),
                IdComanda = reader.GetInt32(1),
                IdProducto = reader.GetInt32(2),
                Cantidad = reader.GetDecimal(3),
                Precio = reader.GetDecimal(4),
                Importe = reader.GetDecimal(5),
                Observaciones = reader.IsDBNull(6) ? null : reader.GetString(6),
                FechaHora = reader.GetDateTime(7),
                IdUsuario = reader.GetInt32(8),
                Anulado = reader.IsDBNull(9) ? false : reader.GetBoolean(9),
                Impreso = reader.IsDBNull(10) ? false : reader.GetBoolean(10),
                NombreProducto = reader.GetString(11),
                EsNuevo = false

            });
        }

        return detalles;
    }

    public async Task<List<DetalleComanda>> GetByComanda(int idComanda, SqlConnection connection, SqlTransaction transaction)
    {
        var detalles = new List<DetalleComanda>();

        // Consulta con JOIN para obtener el nombre del producto
        var query = @"
            SELECT dc.ID, dc.ID_COMANDA, dc.ID_PRODUCTO, dc.PRECIO, dc.OBS, dc.FECHA_AGREGA, dc.USUARIO_AGREGA, p.Nombre as NombreProducto
            FROM DETALLE_COMANDA dc
            INNER JOIN PRODUCTOS p ON dc.ID_PRODUCTO = p.ID AND dc.id_empresa = p.id_empresa
            WHERE dc.ID_COMANDA = @IdComanda
            ORDER BY dc.FECHA_AGREGA";

        using var command = new SqlCommand(query, connection, transaction);
        command.Parameters.AddWithValue("@IdComanda", idComanda);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            detalles.Add(new DetalleComanda
            {
                IdDetalleComanda = reader.GetInt32(0),
                IdComanda = reader.GetInt32(1),
                IdProducto = reader.GetInt32(2),
                Precio = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3),
                Observaciones = reader.IsDBNull(4) ? null : reader.GetString(4),
                FechaHora = reader.IsDBNull(5) ? DateTime.MinValue : reader.GetDateTime(5),
                IdUsuario = reader.IsDBNull(6) ? 0 : reader.GetInt32(6),
                NombreProducto = reader.IsDBNull(7) ? string.Empty : reader.GetString(7)
            });
        }

        return detalles;
    }
}
