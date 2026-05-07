using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

// Columnas reales de CATEGORIA_PRODUCTOS:
// PK: ID_CATE_PRODUCTO | nombre en DESCRIPCION | tenant: id_empresa, id_sucursal
// SUBCATEGORIAS: bit (1=categoría principal, 0=subcategoría) | ID_CATEGORIA_PADRE | ORDEN | IMAGEN | ACTIVO

public interface ICategoriasDAL
{
    Task<List<CategoriaProducto>> GetByEmpresa(int idEmpresa);
    Task<CategoriaProducto?> GetByPk(int idCategoria, int idEmpresa);
    Task<List<CategoriaGestionDTO>> GetGestion(int idEmpresa, bool incluirInactivas);
    Task<int> Insert(int idEmpresa, UpsertCategoriaRequest req);
    Task Update(int idCategoria, int idEmpresa, UpsertCategoriaRequest req);
    Task Baja(int idCategoria, int idEmpresa);
}

public class CategoriasDAL : ICategoriasDAL
{
    private readonly IConfiguration _configuration;

    public CategoriasDAL(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    private static CategoriaProducto MapEntity(SqlDataReader r) => new()
    {
        IdCategoria     = r.GetInt32(0),           // ID_CATE_PRODUCTO
        IdEmpresa       = r.GetInt32(1),           // id_empresa
        Nombre          = r.GetString(2),          // DESCRIPCION → nombre visible
        Descripcion     = null,                    // no hay columna descripcion separada
        Subcategorias   = r.GetBoolean(3),         // SUBCATEGORIAS (1=principal, 0=sub)
        IdCategoriaPadre = r.IsDBNull(4) || r.GetInt32(4) == 0 ? null : (int?)r.GetInt32(4),
        Orden           = r.IsDBNull(5) ? 0 : r.GetInt32(5),
        Imagen          = r.IsDBNull(6) ? null : r.GetString(6),
        Activo          = r.GetBoolean(7)
    };

    public async Task<List<CategoriaProducto>> GetByEmpresa(int idEmpresa)
    {
        var categorias = new List<CategoriaProducto>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT
                ID_CATE_PRODUCTO,
                id_empresa,
                DESCRIPCION,
                SUBCATEGORIAS,
                ID_CATEGORIA_PADRE,
                ORDEN,
                IMAGEN,
                ACTIVO
            FROM CATEGORIA_PRODUCTOS
            WHERE id_empresa = @IdEmpresa AND ACTIVO = 1
            ORDER BY SUBCATEGORIAS DESC, ORDEN, DESCRIPCION";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            categorias.Add(MapEntity(reader));

        return categorias;
    }

    public async Task<CategoriaProducto?> GetByPk(int idCategoria, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT
                ID_CATE_PRODUCTO,
                id_empresa,
                DESCRIPCION,
                SUBCATEGORIAS,
                ID_CATEGORIA_PADRE,
                ORDEN,
                IMAGEN,
                ACTIVO
            FROM CATEGORIA_PRODUCTOS
            WHERE ID_CATE_PRODUCTO = @IdCategoria AND id_empresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCategoria", idCategoria);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapEntity(reader) : null;
    }

    public async Task<List<CategoriaGestionDTO>> GetGestion(int idEmpresa, bool incluirInactivas)
    {
        var result = new List<CategoriaGestionDTO>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT
                c.ID_CATE_PRODUCTO,
                c.DESCRIPCION,
                c.SUBCATEGORIAS,
                c.ID_CATEGORIA_PADRE,
                padre.DESCRIPCION        AS NombrePadre,
                c.ORDEN,
                c.ACTIVO,
                COUNT(p.ID)              AS CantidadProductos
            FROM CATEGORIA_PRODUCTOS c
            LEFT JOIN CATEGORIA_PRODUCTOS padre
                ON c.ID_CATEGORIA_PADRE = padre.ID_CATE_PRODUCTO
            LEFT JOIN PRODUCTOS p
                ON p.ID_CATE_PRODUCTO = c.ID_CATE_PRODUCTO
               AND p.ID_EMPRESA = c.id_empresa
               AND p.ACTIVO = 1
            WHERE c.id_empresa = @IdEmpresa
            " + (incluirInactivas ? "" : "AND c.ACTIVO = 1") + @"
            GROUP BY c.ID_CATE_PRODUCTO, c.DESCRIPCION, c.SUBCATEGORIAS,
                     c.ID_CATEGORIA_PADRE, padre.DESCRIPCION, c.ORDEN, c.ACTIVO
            ORDER BY c.ID_CATEGORIA_PADRE, c.ORDEN, c.DESCRIPCION";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new CategoriaGestionDTO
            {
                IdCategoria       = reader.GetInt32(0),
                Nombre            = reader.GetString(1),
                Descripcion       = null,
                EsSubcategoria    = !reader.GetBoolean(2),    // SUBCATEGORIAS=1 → principal → EsSub=false
                IdCategoriaPadre  = reader.IsDBNull(3) || reader.GetInt32(3) == 0 ? null : (int?)reader.GetInt32(3),
                NombrePadre       = reader.IsDBNull(4) ? null : reader.GetString(4),
                Orden             = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                Activo            = reader.GetBoolean(6),
                CantidadProductos = reader.GetInt32(7)
            });
        }

        return result;
    }

    public async Task<int> Insert(int idEmpresa, UpsertCategoriaRequest req)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        // SUBCATEGORIAS=1 → categoría principal (no es subcategoría)
        var sql = @"
            INSERT INTO CATEGORIA_PRODUCTOS
                (id_empresa, DESCRIPCION, SUBCATEGORIAS, ID_CATEGORIA_PADRE, ORDEN, ACTIVO, FECHA_ALTA, USUARIO_ALTA)
            OUTPUT INSERTED.ID_CATE_PRODUCTO
            VALUES
                (@IdEmpresa, @Nombre, @EsPrincipal, @IdCategoriaPadre, @Orden, @Activo, GETDATE(), 0)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa",        idEmpresa);
        command.Parameters.AddWithValue("@Nombre",           req.Nombre);
        command.Parameters.AddWithValue("@EsPrincipal",      !req.EsSubcategoria);   // SUBCATEGORIAS=1 si es principal
        command.Parameters.AddWithValue("@IdCategoriaPadre", (object?)req.IdCategoriaPadre ?? DBNull.Value);
        command.Parameters.AddWithValue("@Orden",            req.Orden);
        command.Parameters.AddWithValue("@Activo",           req.Activo);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    public async Task Update(int idCategoria, int idEmpresa, UpsertCategoriaRequest req)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE CATEGORIA_PRODUCTOS SET
                DESCRIPCION         = @Nombre,
                SUBCATEGORIAS       = @EsPrincipal,
                ID_CATEGORIA_PADRE  = @IdCategoriaPadre,
                ORDEN               = @Orden,
                ACTIVO              = @Activo
            WHERE ID_CATE_PRODUCTO = @IdCategoria AND id_empresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCategoria",      idCategoria);
        command.Parameters.AddWithValue("@IdEmpresa",        idEmpresa);
        command.Parameters.AddWithValue("@Nombre",           req.Nombre);
        command.Parameters.AddWithValue("@EsPrincipal",      !req.EsSubcategoria);
        command.Parameters.AddWithValue("@IdCategoriaPadre", (object?)req.IdCategoriaPadre ?? DBNull.Value);
        command.Parameters.AddWithValue("@Orden",            req.Orden);
        command.Parameters.AddWithValue("@Activo",           req.Activo);

        await command.ExecuteNonQueryAsync();
    }

    public async Task Baja(int idCategoria, int idEmpresa)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = "UPDATE CATEGORIA_PRODUCTOS SET ACTIVO = 0 WHERE ID_CATE_PRODUCTO = @IdCategoria AND id_empresa = @IdEmpresa";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdCategoria", idCategoria);
        command.Parameters.AddWithValue("@IdEmpresa",   idEmpresa);

        await command.ExecuteNonQueryAsync();
    }
}
