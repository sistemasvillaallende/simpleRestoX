using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IMesasConfigDAL
{
    Task<List<MesaConfigDTO>> GetBySalon(int idSalon, int idEmpresa, int idSucursal);
    Task<MesaConfigDTO?> GetById(int idMesa, int idEmpresa, int idSucursal);
    Task<bool> ValidarDisponibilidad(int numeroMesa, int idSalon, int idEmpresa, int idSucursal);
    Task<int> Insert(MesaCreateRequest request, int idEmpresa, int idSucursal);
    Task Update(MesaUpdateRequest request, int idEmpresa, int idSucursal);
    Task UpdatePosicion(int idMesa, int nuevaPosicion, int idEmpresa, int idSucursal);
    Task Delete(int idMesa, int idEmpresa, int idSucursal);
    Task Ocultar(int idMesa, int idEmpresa, int idSucursal);
}

public class MesasConfigDAL : IMesasConfigDAL
{
    private readonly DALBase _dal;
    private readonly ILogger<MesasConfigDAL> _logger;

    public MesasConfigDAL(DALBase dal, ILogger<MesasConfigDAL> logger)
    {
        _dal = dal;
        _logger = logger;
    }

    public async Task<List<MesaConfigDTO>> GetBySalon(int idSalon, int idEmpresa, int idSucursal)
    {
        var mesas = new List<MesaConfigDTO>();

        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT 
                m.ID_MESA,
                m.NUMERO_MESA,
                m.DESCRIPCION_MESA,
                m.ID_SALON,
                s.NOMBRE as NombreSalon,
                m.CANT_SILLAS,
                m.FORMA,
                m.POSICION,
                m.ESTADO,
                m.id_empresa,
                m.id_sucursal
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.ID
            WHERE m.ID_SALON = @IdSalon 
              AND m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal
            ORDER BY m.POSICION";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdSalon", idSalon);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            mesas.Add(new MesaConfigDTO
            {
                IdMesa = reader.GetInt32(0),
                NumeroMesa = reader.GetInt32(1),
                DescripcionMesa = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                IdSalon = reader.GetInt32(3),
                NombreSalon = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                CantSillas = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                Forma = reader.IsDBNull(6) ? 1 : reader.GetInt32(6),
                Posicion = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                Estado = reader.IsDBNull(8) ? 1 : reader.GetInt32(8)
            });
        }

        return mesas;
    }

    public async Task<MesaConfigDTO?> GetById(int idMesa, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT 
                m.ID_MESA,
                m.NUMERO_MESA,
                m.DESCRIPCION_MESA,
                m.ID_SALON,
                s.Nombre as NombreSalon,
                m.CANT_SILLAS,
                m.FORMA,
                m.POSICION,
                m.ESTADO,
                m.id_empresa,
                m.id_sucursal
            FROM MESAS m
            INNER JOIN SALONES s ON m.ID_SALON = s.IdSalon
            WHERE m.ID_MESA = @IdMesa 
              AND m.id_empresa = @IdEmpresa 
              AND m.id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new MesaConfigDTO
            {
                IdMesa = reader.GetInt32(0),
                NumeroMesa = reader.GetInt32(1),
                DescripcionMesa = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                IdSalon = reader.GetInt32(3),
                NombreSalon = reader.GetString(4),
                CantSillas = reader.GetInt32(5),
                Forma = reader.GetInt32(6),
                Posicion = reader.GetInt32(7),
                Estado = reader.GetInt32(8)
            };
        }

        return null;
    }

    public async Task<bool> ValidarDisponibilidad(int numeroMesa, int idSalon, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            SELECT COUNT(*)
            FROM MESAS
            WHERE NUMERO_MESA = @NumeroMesa 
              AND ID_SALON = @IdSalon
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@NumeroMesa", numeroMesa);
        command.Parameters.AddWithValue("@IdSalon", idSalon);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        var count = (int)await command.ExecuteScalarAsync()!;
        return count == 0; // true si está disponible
    }

    public async Task<int> Insert(MesaCreateRequest request, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO MESAS (NUMERO_MESA, DESCRIPCION_MESA, ID_SALON, CANT_SILLAS, FORMA, POSICION, ESTADO, id_empresa, id_sucursal)
            VALUES (@NumeroMesa, @DescripcionMesa, @IdSalon, @CantSillas, @Forma, @Posicion, 1, @IdEmpresa, @IdSucursal);
            SELECT CAST(SCOPE_IDENTITY() as int)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@NumeroMesa", request.NumeroMesa);
        command.Parameters.AddWithValue("@DescripcionMesa", string.IsNullOrWhiteSpace(request.DescripcionMesa) 
            ? (object)DBNull.Value 
            : request.DescripcionMesa);
        command.Parameters.AddWithValue("@IdSalon", request.IdSalon);
        command.Parameters.AddWithValue("@CantSillas", request.CantSillas);
        command.Parameters.AddWithValue("@Forma", request.Forma);
        command.Parameters.AddWithValue("@Posicion", request.Posicion);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task Update(MesaUpdateRequest request, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            UPDATE MESAS
            SET NUMERO_MESA = @NumeroMesa,
                DESCRIPCION_MESA = @DescripcionMesa,
                CANT_SILLAS = @CantSillas,
                FORMA = @Forma
            WHERE ID_MESA = @IdMesa 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdMesa", request.IdMesa);
        command.Parameters.AddWithValue("@NumeroMesa", request.NumeroMesa);
        command.Parameters.AddWithValue("@DescripcionMesa", string.IsNullOrWhiteSpace(request.DescripcionMesa) 
            ? (object)DBNull.Value 
            : request.DescripcionMesa);
        command.Parameters.AddWithValue("@CantSillas", request.CantSillas);
        command.Parameters.AddWithValue("@Forma", request.Forma);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdatePosicion(int idMesa, int nuevaPosicion, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            UPDATE MESAS
            SET POSICION = @NuevaPosicion
            WHERE ID_MESA = @IdMesa 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@NuevaPosicion", nuevaPosicion);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Delete(int idMesa, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            DELETE FROM MESAS
            WHERE ID_MESA = @IdMesa 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Ocultar(int idMesa, int idEmpresa, int idSucursal)
    {
        using var connection = _dal.GetConnection();
        await connection.OpenAsync();

        var sql = @"
            UPDATE MESAS
            SET ESTADO = CASE 
                WHEN ESTADO = -1 THEN 1 
                ELSE -1 
            END
            WHERE ID_MESA = @IdMesa 
              AND id_empresa = @IdEmpresa 
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdMesa", idMesa);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
    }
}
