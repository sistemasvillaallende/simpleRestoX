using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IClientesDAL
{
    Task<List<Cliente>> GetByEmpresa(int idEmpresa);
    Task<Cliente?> GetByPk(int idCliente, int idEmpresa);
    Task<int> Insert(Cliente cliente);
    Task Update(Cliente cliente);
    Task Delete(int idCliente, int idEmpresa);
}

public class ClientesDAL : IClientesDAL
{
    private readonly IConfiguration _configuration;

    public ClientesDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<Cliente>> GetByEmpresa(int idEmpresa)
    {
        var clientes = new List<Cliente>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT c.*, 
                   P.provincia AS NombreProvincia, 
                   CI.DESCRIPCION AS NombreCondicionIva
            FROM CLIENTES c
            LEFT JOIN PROVINCIAS P ON c.PROVINCIA = P.id_provincia
            LEFT JOIN CONDICION_IVA CI ON c.ID_CONDICION_IVA = CI.ID
            WHERE c.IdEmpresa = @IdEmpresa 
              AND c.ACTIVO = 1
            ORDER BY c.APELLIDO, c.NOMBRE";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            clientes.Add(new Cliente
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                IdEmpresa = reader.GetInt32(reader.GetOrdinal("IdEmpresa")),
                Apellido = reader.IsDBNull(reader.GetOrdinal("APELLIDO")) ? string.Empty : reader.GetString(reader.GetOrdinal("APELLIDO")),
                Nombre = reader.IsDBNull(reader.GetOrdinal("NOMBRE")) ? string.Empty : reader.GetString(reader.GetOrdinal("NOMBRE")),
                CUIT = reader.IsDBNull(reader.GetOrdinal("CUIT")) ? string.Empty : reader.GetString(reader.GetOrdinal("CUIT")),
                Telefono = reader.IsDBNull(reader.GetOrdinal("TELEFONO")) ? string.Empty : reader.GetString(reader.GetOrdinal("TELEFONO")),
                Email = reader.IsDBNull(reader.GetOrdinal("MAIL")) ? string.Empty : reader.GetString(reader.GetOrdinal("MAIL")),
                Direccion = reader.IsDBNull(reader.GetOrdinal("CALLE")) ? string.Empty : reader.GetString(reader.GetOrdinal("CALLE")),
                Localidad = reader.IsDBNull(reader.GetOrdinal("LOCALIDAD")) ? string.Empty : reader.GetString(reader.GetOrdinal("LOCALIDAD")),
                IdCondicionIva = reader.GetInt32(reader.GetOrdinal("ID_CONDICION_IVA")),
                Activo = reader.GetBoolean(reader.GetOrdinal("ACTIVO")),
                NombreProvincia = reader.IsDBNull(reader.GetOrdinal("NombreProvincia")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreProvincia")),
                NombreCondicionIva = reader.IsDBNull(reader.GetOrdinal("NombreCondicionIva")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreCondicionIva"))
            });
        }

        return clientes;
    }

    public async Task<Cliente?> GetByPk(int idCliente, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT c.*, 
                   P.provincia AS NombreProvincia, 
                   CI.DESCRIPCION AS NombreCondicionIva
            FROM CLIENTES c
            LEFT JOIN PROVINCIAS P ON c.PROVINCIA = P.id_provincia
            LEFT JOIN CONDICION_IVA CI ON c.ID_CONDICION_IVA = CI.ID
            WHERE c.ID = @IdCliente 
              AND c.IdEmpresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCliente", idCliente);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Cliente
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                IdEmpresa = reader.GetInt32(reader.GetOrdinal("IdEmpresa")),
                Apellido = reader.IsDBNull(reader.GetOrdinal("APELLIDO")) ? string.Empty : reader.GetString(reader.GetOrdinal("APELLIDO")),
                Nombre = reader.IsDBNull(reader.GetOrdinal("NOMBRE")) ? string.Empty : reader.GetString(reader.GetOrdinal("NOMBRE")),
                CUIT = reader.IsDBNull(reader.GetOrdinal("CUIT")) ? string.Empty : reader.GetString(reader.GetOrdinal("CUIT")),
                Telefono = reader.IsDBNull(reader.GetOrdinal("TELEFONO")) ? string.Empty : reader.GetString(reader.GetOrdinal("TELEFONO")),
                Email = reader.IsDBNull(reader.GetOrdinal("MAIL")) ? string.Empty : reader.GetString(reader.GetOrdinal("MAIL")),
                Direccion = reader.IsDBNull(reader.GetOrdinal("CALLE")) ? string.Empty : reader.GetString(reader.GetOrdinal("CALLE")),
                Localidad = reader.IsDBNull(reader.GetOrdinal("LOCALIDAD")) ? string.Empty : reader.GetString(reader.GetOrdinal("LOCALIDAD")),
                IdCondicionIva = reader.GetInt32(reader.GetOrdinal("ID_CONDICION_IVA")),
                Activo = reader.GetBoolean(reader.GetOrdinal("ACTIVO")),
                NombreProvincia = reader.IsDBNull(reader.GetOrdinal("NombreProvincia")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreProvincia")),
                NombreCondicionIva = reader.IsDBNull(reader.GetOrdinal("NombreCondicionIva")) ? string.Empty : reader.GetString(reader.GetOrdinal("NombreCondicionIva"))
            };
        }

        return null;
    }

    public async Task<int> Insert(Cliente cliente)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO CLIENTES 
            (IdEmpresa, APELLIDO, NOMBRE, CUIT, TELEFONO, MAIL, CALLE, LOCALIDAD, 
             PROVINCIA, ID_CONDICION_IVA, ACTIVO, FECHA_ALTA)
            VALUES 
            (@IdEmpresa, @Apellido, @Nombre, @CUIT, @Telefono, @Email, @Direccion, @Localidad,
             @Provincia, @IdCondicionIva, @Activo, GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", cliente.IdEmpresa);
        command.Parameters.AddWithValue("@Apellido", cliente.Apellido);
        command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        command.Parameters.AddWithValue("@CUIT", string.IsNullOrEmpty(cliente.CUIT) ? (object)DBNull.Value : cliente.CUIT);
        command.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(cliente.Telefono) ? (object)DBNull.Value : cliente.Telefono);
        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(cliente.Email) ? (object)DBNull.Value : cliente.Email);
        command.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(cliente.Direccion) ? (object)DBNull.Value : cliente.Direccion);
        command.Parameters.AddWithValue("@Localidad", string.IsNullOrEmpty(cliente.Localidad) ? (object)DBNull.Value : cliente.Localidad);
        command.Parameters.AddWithValue("@Provincia", cliente.Provincia);
        command.Parameters.AddWithValue("@IdCondicionIva", cliente.IdCondicionIva);
        command.Parameters.AddWithValue("@Activo", cliente.Activo);

        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task Update(Cliente cliente)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE CLIENTES SET
                APELLIDO = @Apellido,
                NOMBRE = @Nombre,
                CUIT = @CUIT,
                TELEFONO = @Telefono,
                MAIL = @Email,
                CALLE = @Direccion,
                LOCALIDAD = @Localidad,
                PROVINCIA = @Provincia,
                ID_CONDICION_IVA = @IdCondicionIva,
                ACTIVO = @Activo
            WHERE ID = @Id AND IdEmpresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", cliente.Id);
        command.Parameters.AddWithValue("@IdEmpresa", cliente.IdEmpresa);
        command.Parameters.AddWithValue("@Apellido", cliente.Apellido);
        command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
        command.Parameters.AddWithValue("@CUIT", string.IsNullOrEmpty(cliente.CUIT) ? (object)DBNull.Value : cliente.CUIT);
        command.Parameters.AddWithValue("@Telefono", string.IsNullOrEmpty(cliente.Telefono) ? (object)DBNull.Value : cliente.Telefono);
        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(cliente.Email) ? (object)DBNull.Value : cliente.Email);
        command.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(cliente.Direccion) ? (object)DBNull.Value : cliente.Direccion);
        command.Parameters.AddWithValue("@Localidad", string.IsNullOrEmpty(cliente.Localidad) ? (object)DBNull.Value : cliente.Localidad);
        command.Parameters.AddWithValue("@Provincia", cliente.Provincia);
        command.Parameters.AddWithValue("@IdCondicionIva", cliente.IdCondicionIva);
        command.Parameters.AddWithValue("@Activo", cliente.Activo);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Delete(int idCliente, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE CLIENTES SET 
                ACTIVO = 0,
                FECHA_BAJA = GETDATE()
            WHERE ID = @IdCliente AND IdEmpresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCliente", idCliente);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        await command.ExecuteNonQueryAsync();
    }
}
