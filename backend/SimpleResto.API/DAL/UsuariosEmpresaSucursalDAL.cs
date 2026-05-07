using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IUsuariosEmpresaSucursalDAL
{
    Task<List<UsuarioEmpresaSucursal>> GetByUsuario(int idUsuario);
    Task<List<EmpresaSucursalInfo>> GetEmpresasSucursalesByUsuario(int idUsuario);
    Task<bool> ValidateAccess(int idUsuario, int idEmpresa, int idSucursal);
}

public class UsuariosEmpresaSucursalDAL : IUsuariosEmpresaSucursalDAL
{
    private readonly IConfiguration _configuration;

    public UsuariosEmpresaSucursalDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<List<UsuarioEmpresaSucursal>> GetByUsuario(int idUsuario)
    {
        var asignaciones = new List<UsuarioEmpresaSucursal>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT 
                ues.IdRelacion,
                ues.IdUsuario,
                ues.IdEmpresa,
                ues.IdSucursal,
                ues.FechaAsignacion,
                ues.Activo,
                e.NOMBRE_FANTASIA as NombreEmpresa,
                s.NOMBRE as NombreSucursal
            FROM USUARIOS_X_EMPRESA_SUCURSAL ues
            INNER JOIN EMPRESA e ON ues.IdEmpresa = e.ID
            INNER JOIN SUCURSALES s ON ues.IdSucursal = s.ID
            WHERE ues.IdUsuario = @IdUsuario AND ues.Activo = 1
            ORDER BY e.NOMBRE_FANTASIA, s.NOMBRE";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            asignaciones.Add(new UsuarioEmpresaSucursal
            {
                IdRelacion = reader.GetInt32(0),
                IdUsuario = reader.GetInt32(1),
                IdEmpresa = reader.GetInt32(2),
                IdSucursal = reader.GetInt32(3),
                FechaAsignacion = reader.GetDateTime(4),
                Activo = reader.GetBoolean(5),
                NombreEmpresa = reader.GetString(6),
                NombreSucursal = reader.GetString(7)
            });
        }

        return asignaciones;
    }

    public async Task<List<EmpresaSucursalInfo>> GetEmpresasSucursalesByUsuario(int idUsuario)
    {
        var asignaciones = await GetByUsuario(idUsuario);
        
        // Agrupar por empresa
        var empresasDict = new Dictionary<int, EmpresaSucursalInfo>();

        foreach (var asignacion in asignaciones)
        {
            if (!empresasDict.ContainsKey(asignacion.IdEmpresa))
            {
                empresasDict[asignacion.IdEmpresa] = new EmpresaSucursalInfo
                {
                    IdEmpresa = asignacion.IdEmpresa,
                    NombreEmpresa = asignacion.NombreEmpresa!,
                    Sucursales = new List<SucursalInfo>()
                };
            }

            empresasDict[asignacion.IdEmpresa].Sucursales.Add(new SucursalInfo
            {
                IdSucursal = asignacion.IdSucursal,
                NombreSucursal = asignacion.NombreSucursal!
            });
        }

        return empresasDict.Values.ToList();
    }

    public async Task<bool> ValidateAccess(int idUsuario, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT COUNT(*)
            FROM USUARIOS_X_EMPRESA_SUCURSAL
            WHERE IdUsuario = @IdUsuario 
              AND IdEmpresa = @IdEmpresa 
              AND IdSucursal = @IdSucursal 
              AND Activo = 1";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdUsuario", idUsuario);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        var count = (int)await command.ExecuteScalarAsync()!;
        return count > 0;
    }
}
