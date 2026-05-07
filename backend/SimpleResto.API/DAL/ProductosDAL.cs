using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.DAL;

public interface IProductosDAL
{
    Task<List<Producto>> GetByEmpresa(int idEmpresa, int idSucursal);
    Task<Producto?> GetByPk(int idProducto, int idEmpresa, int idSucursal);
    Task<List<ProductoGestionDTO>> GetAllFiltrado(int idEmpresa, int idSucursal, int? categoriaId, int? tipoProducto, bool? activo, string? search);
    Task<ProductoGestionDTO?> GetGestionByPk(int idProducto, int idEmpresa, int idSucursal);
    Task<int> Insert(int idEmpresa, int idSucursal, UpsertProductoRequest req);
    Task Update(int idProducto, int idEmpresa, int idSucursal, UpsertProductoRequest req);
    Task BajaLogica(int idProducto, int idEmpresa, int idSucursal);
    Task<List<UnidadMedidaDTO>> GetUnidadesMedida(int idEmpresa);
}

public class ProductosDAL : IProductosDAL
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ProductosDAL> _logger;

    public ProductosDAL(IConfiguration configuration, ILogger<ProductosDAL> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    // ─────────────────────────────────────────────────────────────────────
    // Queries de lectura heredadas (usadas por TomarPedidoModal, etc.)
    // ─────────────────────────────────────────────────────────────────────

    public async Task<List<Producto>> GetByEmpresa(int idEmpresa, int idSucursal)
    {
        var productos = new List<Producto>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var query = @"
            SELECT p.ID, p.ID_EMPRESA, p.COD_BARRA, p.NOMBRE, p.CARACTERISTICAS,
                   p.ID_CATE_PRODUCTO, p.PRECIO, p.GESTIONA_STOCK, p.STOCK_ACTUAL, p.ACTIVO,
                   c.DESCRIPCION as NombreCategoria
            FROM PRODUCTOS p
            LEFT JOIN CATEGORIA_PRODUCTOS c ON p.ID_CATE_PRODUCTO = c.ID_CATE_PRODUCTO AND p.ID_EMPRESA = c.id_empresa
            WHERE p.id_empresa = @IdEmpresa
              AND p.id_sucursal = @IdSucursal
              AND p.ACTIVO = 1
            ORDER BY c.DESCRIPCION, p.NOMBRE";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            productos.Add(new Producto
            {
                IdProducto      = reader.GetInt32(0),
                IdEmpresa       = reader.GetInt32(1),
                IdSucursal      = idSucursal,
                Codigo          = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Nombre          = reader.GetString(3),
                Descripcion     = reader.IsDBNull(4) ? null : reader.GetString(4),
                IdCategoria     = reader.GetInt32(5),
                Precio          = reader.GetDecimal(6),
                ControlaStock   = reader.GetBoolean(7),
                Stock           = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                Activo          = reader.GetBoolean(9),
                NombreCategoria = reader.IsDBNull(10) ? null : reader.GetString(10)
            });
        }

        _logger.LogInformation("📦 Obtenidos {Count} productos para empresa {IdEmpresa}", productos.Count, idEmpresa);
        return productos;
    }

    public async Task<Producto?> GetByPk(int idProducto, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var query = @"
            SELECT p.ID, p.ID_EMPRESA, p.COD_BARRA, p.NOMBRE, p.CARACTERISTICAS,
                   p.ID_CATE_PRODUCTO, p.PRECIO, p.GESTIONA_STOCK, p.STOCK_ACTUAL, p.ACTIVO,
                   c.DESCRIPCION as NombreCategoria
            FROM PRODUCTOS p
            LEFT JOIN CATEGORIA_PRODUCTOS c ON p.ID_CATE_PRODUCTO = c.ID_CATE_PRODUCTO AND p.ID_EMPRESA = c.id_empresa
            WHERE p.ID = @IdProducto
              AND p.id_empresa = @IdEmpresa
              AND p.id_sucursal = @IdSucursal";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@IdProducto", idProducto);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Producto
            {
                IdProducto      = reader.GetInt32(0),
                IdEmpresa       = reader.GetInt32(1),
                IdSucursal      = idSucursal,
                Codigo          = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Nombre          = reader.GetString(3),
                Descripcion     = reader.IsDBNull(4) ? null : reader.GetString(4),
                IdCategoria     = reader.GetInt32(5),
                Precio          = reader.GetDecimal(6),
                ControlaStock   = reader.GetBoolean(7),
                Stock           = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                Activo          = reader.GetBoolean(9),
                NombreCategoria = reader.IsDBNull(10) ? null : reader.GetString(10)
            };
        }

        return null;
    }

    // ─────────────────────────────────────────────────────────────────────
    // CRUD de gestión
    // ─────────────────────────────────────────────────────────────────────

    public async Task<List<ProductoGestionDTO>> GetAllFiltrado(
        int idEmpresa, int idSucursal,
        int? categoriaId, int? tipoProducto, bool? activo, string? search)
    {
        var result = new List<ProductoGestionDTO>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT
                p.ID,
                p.COD_BARRA,
                p.NOMBRE,
                p.CARACTERISTICAS,
                p.ID_CATE_PRODUCTO,
                c.DESCRIPCION     AS NombreCategoria,
                ISNULL(p.TIPO_PRODUCTO, 1),
                p.PRECIO,
                p.COSTO,
                p.ID_PROVEEDOR,
                pv.RAZON_SOCIAL   AS NombreProveedor,
                p.ID_UNIDAD_MEDIDA,
                um.Nombre         AS NombreUnidadMedida,
                p.GESTIONA_STOCK,
                p.STOCK_ACTUAL,
                p.STOCK_MINIMO,
                p.ACTIVO
            FROM PRODUCTOS p
            LEFT JOIN CATEGORIA_PRODUCTOS c  ON p.ID_CATE_PRODUCTO  = c.ID_CATE_PRODUCTO AND p.ID_EMPRESA = c.id_empresa
            LEFT JOIN PROVEEDORES pv         ON p.ID_PROVEEDOR      = pv.ID             AND p.ID_EMPRESA = pv.ID_EMPRESA
            LEFT JOIN UNIDADES_MEDIDA um     ON p.ID_UNIDAD_MEDIDA  = um.IdUnidadMedida AND p.ID_EMPRESA = um.IdEmpresa
            WHERE p.id_empresa  = @IdEmpresa
              AND p.id_sucursal = @IdSucursal
              " +
            (categoriaId.HasValue   ? "AND p.ID_CATE_PRODUCTO        = @CategoriaId\n"          : "") +
            (tipoProducto.HasValue  ? "AND ISNULL(p.TIPO_PRODUCTO,1) = @TipoProducto\n"         : "") +
            (activo.HasValue        ? "AND p.ACTIVO                  = @Activo\n"               : "") +
            (!string.IsNullOrWhiteSpace(search) ?
                "AND (p.NOMBRE LIKE @Search OR p.COD_BARRA LIKE @Search OR p.CARACTERISTICAS LIKE @Search)\n" : "") +
            "ORDER BY c.DESCRIPCION, p.NOMBRE";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);
        if (categoriaId.HasValue)   command.Parameters.AddWithValue("@CategoriaId",   categoriaId.Value);
        if (tipoProducto.HasValue)  command.Parameters.AddWithValue("@TipoProducto",  tipoProducto.Value);
        if (activo.HasValue)        command.Parameters.AddWithValue("@Activo",         activo.Value ? 1 : 0);
        if (!string.IsNullOrWhiteSpace(search))
            command.Parameters.AddWithValue("@Search", $"%{search}%");

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new ProductoGestionDTO
            {
                IdProducto         = reader.GetInt32(0),
                Codigo             = reader.IsDBNull(1) ? "" : reader.GetString(1),
                Nombre             = reader.GetString(2),
                Descripcion        = reader.IsDBNull(3) ? null : reader.GetString(3),
                IdCategoria        = reader.GetInt32(4),
                NombreCategoria    = reader.IsDBNull(5) ? null : reader.GetString(5),
                TipoProducto       = reader.GetByte(6),
                Precio             = reader.GetDecimal(7),
                Costo              = reader.IsDBNull(8)  ? null : reader.GetDecimal(8),
                IdProveedor        = reader.IsDBNull(9)  ? null : reader.GetInt32(9),
                NombreProveedor    = reader.IsDBNull(10) ? null : reader.GetString(10),
                IdUnidadMedida     = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                NombreUnidadMedida = reader.IsDBNull(12) ? null : reader.GetString(12),
                GestionaStock      = !reader.IsDBNull(13) && reader.GetBoolean(13),
                StockActual        = reader.IsDBNull(14) ? null : (decimal)reader.GetInt32(14),
                StockMinimo        = reader.IsDBNull(15) ? null : (decimal?)reader.GetInt32(15),
                Activo             = !reader.IsDBNull(16) && reader.GetBoolean(16)
            });
        }

        _logger.LogInformation("📦 Filtrado: {Count} productos para empresa {IdEmpresa}", result.Count, idEmpresa);
        return result;
    }

    public async Task<ProductoGestionDTO?> GetGestionByPk(int idProducto, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT
                p.ID,
                p.COD_BARRA,
                p.NOMBRE,
                p.CARACTERISTICAS,
                p.ID_CATE_PRODUCTO,
                c.DESCRIPCION     AS NombreCategoria,
                ISNULL(p.TIPO_PRODUCTO, 1),
                p.PRECIO,
                p.COSTO,
                p.ID_PROVEEDOR,
                pv.RAZON_SOCIAL   AS NombreProveedor,
                p.ID_UNIDAD_MEDIDA,
                um.Nombre         AS NombreUnidadMedida,
                p.GESTIONA_STOCK,
                p.STOCK_ACTUAL,
                p.STOCK_MINIMO,
                p.ACTIVO
            FROM PRODUCTOS p
            LEFT JOIN CATEGORIA_PRODUCTOS c  ON p.ID_CATE_PRODUCTO  = c.ID_CATE_PRODUCTO AND p.ID_EMPRESA = c.id_empresa
            LEFT JOIN PROVEEDORES pv         ON p.ID_PROVEEDOR      = pv.ID             AND p.ID_EMPRESA = pv.ID_EMPRESA
            LEFT JOIN UNIDADES_MEDIDA um     ON p.ID_UNIDAD_MEDIDA  = um.IdUnidadMedida AND p.ID_EMPRESA = um.IdEmpresa
            WHERE p.ID          = @IdProducto
              AND p.id_empresa  = @IdEmpresa
              AND p.id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdProducto", idProducto);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new ProductoGestionDTO
        {
            IdProducto         = reader.GetInt32(0),
            Codigo             = reader.IsDBNull(1) ? "" : reader.GetString(1),
            Nombre             = reader.GetString(2),
            Descripcion        = reader.IsDBNull(3) ? null : reader.GetString(3),
            IdCategoria        = reader.GetInt32(4),
            NombreCategoria    = reader.IsDBNull(5) ? null : reader.GetString(5),
            TipoProducto       = reader.GetByte(6),
            Precio             = reader.GetDecimal(7),
            Costo              = reader.IsDBNull(8)  ? null : reader.GetDecimal(8),
            IdProveedor        = reader.IsDBNull(9)  ? null : reader.GetInt32(9),
            NombreProveedor    = reader.IsDBNull(10) ? null : reader.GetString(10),
            IdUnidadMedida     = reader.IsDBNull(11) ? null : reader.GetInt32(11),
            NombreUnidadMedida = reader.IsDBNull(12) ? null : reader.GetString(12),
            GestionaStock      = !reader.IsDBNull(13) && reader.GetBoolean(13),
            StockActual        = reader.IsDBNull(14) ? null : (decimal)reader.GetInt32(14),
            StockMinimo        = reader.IsDBNull(15) ? null : (decimal?)reader.GetInt32(15),
            Activo             = !reader.IsDBNull(16) && reader.GetBoolean(16)
        };
    }

    public async Task<int> Insert(int idEmpresa, int idSucursal, UpsertProductoRequest req)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            INSERT INTO PRODUCTOS
                (ID_EMPRESA, id_sucursal, COD_BARRA, NOMBRE, CARACTERISTICAS,
                 ID_CATE_PRODUCTO, PRECIO, COSTO, TIPO_PRODUCTO,
                 ID_PROVEEDOR, ID_UNIDAD_MEDIDA,
                 GESTIONA_STOCK, STOCK_MINIMO, ACTIVO)
            OUTPUT INSERTED.ID
            VALUES
                (@IdEmpresa, @IdSucursal, @Codigo, @Nombre, @Descripcion,
                 @IdCategoria, @Precio, @Costo, @TipoProducto,
                 @IdProveedor, @IdUnidadMedida,
                 @GestionaStock, @StockMinimo, @Activo)";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa",      idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal",     idSucursal);
        command.Parameters.AddWithValue("@Codigo",         (object?)req.Codigo ?? DBNull.Value);
        command.Parameters.AddWithValue("@Nombre",         req.Nombre);
        command.Parameters.AddWithValue("@Descripcion",    (object?)req.Descripcion ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdCategoria",    req.IdCategoria);
        command.Parameters.AddWithValue("@Precio",         req.Precio);
        command.Parameters.AddWithValue("@Costo",          (object?)req.Costo ?? DBNull.Value);
        command.Parameters.AddWithValue("@TipoProducto",   req.TipoProducto);
        command.Parameters.AddWithValue("@IdProveedor",    (object?)req.IdProveedor ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdUnidadMedida", (object?)req.IdUnidadMedida ?? DBNull.Value);
        command.Parameters.AddWithValue("@GestionaStock",  req.GestionaStock);
        command.Parameters.AddWithValue("@StockMinimo",    (object?)req.StockMinimo ?? DBNull.Value);
        command.Parameters.AddWithValue("@Activo",         req.Activo);

        var result = await command.ExecuteScalarAsync();
        _logger.LogInformation("✅ Producto creado: {Nombre} (empresa {IdEmpresa})", req.Nombre, idEmpresa);
        return Convert.ToInt32(result);
    }

    public async Task Update(int idProducto, int idEmpresa, int idSucursal, UpsertProductoRequest req)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE PRODUCTOS SET
                COD_BARRA        = @Codigo,
                NOMBRE           = @Nombre,
                CARACTERISTICAS  = @Descripcion,
                ID_CATE_PRODUCTO = @IdCategoria,
                PRECIO           = @Precio,
                COSTO            = @Costo,
                TIPO_PRODUCTO    = @TipoProducto,
                ID_PROVEEDOR     = @IdProveedor,
                ID_UNIDAD_MEDIDA = @IdUnidadMedida,
                GESTIONA_STOCK   = @GestionaStock,
                STOCK_MINIMO     = @StockMinimo,
                ACTIVO           = @Activo
            WHERE ID          = @IdProducto
              AND id_empresa  = @IdEmpresa
              AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdProducto",     idProducto);
        command.Parameters.AddWithValue("@IdEmpresa",      idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal",     idSucursal);
        command.Parameters.AddWithValue("@Codigo",         (object?)req.Codigo ?? DBNull.Value);
        command.Parameters.AddWithValue("@Nombre",         req.Nombre);
        command.Parameters.AddWithValue("@Descripcion",    (object?)req.Descripcion ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdCategoria",    req.IdCategoria);
        command.Parameters.AddWithValue("@Precio",         req.Precio);
        command.Parameters.AddWithValue("@Costo",          (object?)req.Costo ?? DBNull.Value);
        command.Parameters.AddWithValue("@TipoProducto",   req.TipoProducto);
        command.Parameters.AddWithValue("@IdProveedor",    (object?)req.IdProveedor ?? DBNull.Value);
        command.Parameters.AddWithValue("@IdUnidadMedida", (object?)req.IdUnidadMedida ?? DBNull.Value);
        command.Parameters.AddWithValue("@GestionaStock",  req.GestionaStock);
        command.Parameters.AddWithValue("@StockMinimo",    (object?)req.StockMinimo ?? DBNull.Value);
        command.Parameters.AddWithValue("@Activo",         req.Activo);

        await command.ExecuteNonQueryAsync();
        _logger.LogInformation("✅ Producto actualizado: ID {IdProducto}", idProducto);
    }

    public async Task BajaLogica(int idProducto, int idEmpresa, int idSucursal)
    {
        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            UPDATE PRODUCTOS SET ACTIVO = 0
            WHERE ID = @IdProducto AND id_empresa = @IdEmpresa AND id_sucursal = @IdSucursal";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdProducto", idProducto);
        command.Parameters.AddWithValue("@IdEmpresa",  idEmpresa);
        command.Parameters.AddWithValue("@IdSucursal", idSucursal);

        await command.ExecuteNonQueryAsync();
        _logger.LogInformation("🗑️ Producto dado de baja: ID {IdProducto}", idProducto);
    }

    public async Task<List<UnidadMedidaDTO>> GetUnidadesMedida(int idEmpresa)
    {
        var result = new List<UnidadMedidaDTO>();

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();

        var sql = @"
            SELECT IdUnidadMedida, Nombre, Abreviatura, Activo
            FROM UNIDADES_MEDIDA
            WHERE IdEmpresa = @IdEmpresa AND Activo = 1
            ORDER BY Nombre";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdEmpresa", idEmpresa);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            result.Add(new UnidadMedidaDTO
            {
                IdUnidadMedida = reader.GetInt32(0),
                Nombre         = reader.GetString(1),
                Abreviatura    = reader.GetString(2),
                Activo         = reader.GetBoolean(3)
            });
        }

        return result;
    }
}
