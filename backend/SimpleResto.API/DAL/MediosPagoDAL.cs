using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IMediosPagoDAL
{
    Task<List<MedioPago>> GetByEmpresa(int idEmpresa);
    Task<MedioPago?> GetByPk(int idMedioPago, int idEmpresa);
}

public class MediosPagoDAL : IMediosPagoDAL
{
    private readonly IConfiguration _configuration;

    public MediosPagoDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<MedioPago>> GetByEmpresa(int idEmpresa)
    {
        var medios = new List<MedioPago>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID, NOMBRE, ACTIVA, POR_DEFECTO, CUPON, DIAS_ACREDITACION
            FROM TB_MEDIOS_PAGO
            WHERE ACTIVA = 1
            ORDER BY POR_DEFECTO DESC, NOMBRE";

        using var command = new SqlCommand(sql, connection);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            medios.Add(new MedioPago
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                IdEmpresa = idEmpresa,
                Nombre = reader.GetString(reader.GetOrdinal("NOMBRE")),
                Activo = reader.GetBoolean(reader.GetOrdinal("ACTIVA")),
                PorDefecto = reader.GetBoolean(reader.GetOrdinal("POR_DEFECTO")),
                RequiereCupon = reader.GetBoolean(reader.GetOrdinal("CUPON")),
                DiasAcreditacion = reader.GetInt32(reader.GetOrdinal("DIAS_ACREDITACION"))
            });
        }

        return medios;
    }

    public async Task<MedioPago?> GetByPk(int idMedioPago, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT ID, NOMBRE, ACTIVA, POR_DEFECTO, CUPON, DIAS_ACREDITACION
            FROM TB_MEDIOS_PAGO
            WHERE ID = @IdMedioPago";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdMedioPago", idMedioPago);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new MedioPago
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                IdEmpresa = idEmpresa,
                Nombre = reader.GetString(reader.GetOrdinal("NOMBRE")),
                Activo = reader.GetBoolean(reader.GetOrdinal("ACTIVA")),
                PorDefecto = reader.GetBoolean(reader.GetOrdinal("POR_DEFECTO")),
                RequiereCupon = reader.GetBoolean(reader.GetOrdinal("CUPON")),
                DiasAcreditacion = reader.GetInt32(reader.GetOrdinal("DIAS_ACREDITACION"))
            };
        }

        return null;
    }
}
