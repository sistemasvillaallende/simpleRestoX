using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;

namespace SimpleResto.API.Services;

public interface IMesasService
{
    Task<List<MesaDTO>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal);
    Task<List<MesaDTO>> GetMesasLibres(int idSalon, int idEmpresa, int idSucursal);
    Task<List<MesaDTO>> GetMesasOcupadas(int idEmpresa, int idSucursal);
    Task<List<MesaDTO>> GetMesasEsperaFacturacion(int idEmpresa, int idSucursal);
    Task<MesaDTO?> GetMesaById(int idMesa, int idEmpresa, int idSucursal);
    Task ActualizarEstado(int idMesa, int estado, int? idComanda, int idEmpresa, int idSucursal);
    Task CambiarMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int idEmpresa, int idSucursal);
}

public class MesasService : IMesasService
{
    private readonly IMesasDAL _mesasDAL;
    private readonly ILogger<MesasService> _logger;

    public MesasService(IMesasDAL mesasDAL, ILogger<MesasService> logger)
    {
        _mesasDAL = mesasDAL;
        _logger = logger;
    }

    public async Task<List<MesaDTO>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("📊 Obteniendo mesas para Salón={IdSalon}, Empresa={IdEmpresa}, Sucursal={IdSucursal}",
            idSalon, idEmpresa, idSucursal);

        var mesas = await _mesasDAL.GetByIdSalon(idSalon, idEmpresa, idSucursal);

        return mesas.Select(m => new MesaDTO
        {
            IdMesa = m.IdMesa,
            NumeroMesa = m.NumeroMesa,
            DescripcionMesa = m.DescripcionMesa,
            IdSalon = m.IdSalon,
            NombreSalon = m.NombreSalon,
            CantidadPersonas = m.CantidadPersonas,
            IdEstado = m.IdEstado,
            NombreEstado = m.NombreEstado,
            IdComanda = m.IdComanda,
            IdVenta = m.IdVenta,
            IdUsuario = m.IdUsuario,
            NombreUsuario = m.NombreUsuario,
            FechaApertura = m.FechaApertura,
            ImporteTotal = m.ImporteTotal,
            Posicion = m.Posicion,
            Forma = m.Forma
        }).ToList();
    }

    public async Task<List<MesaDTO>> GetMesasLibres(int idSalon, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🟢 Obteniendo mesas libres - Salón: {IdSalon}", idSalon);

        var mesas = await _mesasDAL.GetLibres(idSalon, idEmpresa, idSucursal);

        return mesas.Select(m => new MesaDTO
        {
            IdMesa = m.IdMesa,
            NumeroMesa = m.NumeroMesa,
            DescripcionMesa = m.DescripcionMesa,
            IdSalon = m.IdSalon,
            NombreSalon = m.NombreSalon,
            CantidadPersonas = m.CantidadPersonas,
            IdEstado = m.IdEstado,
            NombreEstado = "Libre",
            Posicion = m.Posicion,
            Forma = m.Forma
        }).ToList();
    }

    public async Task<List<MesaDTO>> GetMesasOcupadas(int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔴 Obteniendo mesas ocupadas");

        var mesas = await _mesasDAL.GetOcupadas(idEmpresa, idSucursal);

        return mesas.Select(m => new MesaDTO
        {
            IdMesa = m.IdMesa,
            NumeroMesa = m.NumeroMesa,
            DescripcionMesa = m.DescripcionMesa,
            IdSalon = m.IdSalon,
            NombreSalon = m.NombreSalon,
            CantidadPersonas = m.CantidadPersonas,
            IdEstado = m.IdEstado,
            NombreEstado = m.NombreEstado,
            IdComanda = m.IdComanda,
            IdUsuario = m.IdUsuario,
            NombreUsuario = m.NombreUsuario,
            FechaApertura = m.FechaApertura,
            ImporteTotal = m.ImporteTotal,
            Posicion = m.Posicion,
            Forma = m.Forma
        }).ToList();
    }

    public async Task<List<MesaDTO>> GetMesasEsperaFacturacion(int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🟡 Obteniendo mesas en espera de facturación");

        var mesas = await _mesasDAL.GetEsperaFacturacion(idEmpresa, idSucursal);

        return mesas.Select(m => new MesaDTO
        {
            IdMesa = m.IdMesa,
            NumeroMesa = m.NumeroMesa,
            DescripcionMesa = m.DescripcionMesa,
            IdSalon = m.IdSalon,
            NombreSalon = m.NombreSalon,
            CantidadPersonas = m.CantidadPersonas,
            IdEstado = m.IdEstado,
            NombreEstado = m.NombreEstado,
            IdComanda = m.IdComanda,
            IdVenta = m.IdVenta,
            IdUsuario = m.IdUsuario,
            NombreUsuario = m.NombreUsuario,
            FechaApertura = m.FechaApertura,
            ImporteTotal = m.ImporteTotal,
            Posicion = m.Posicion,
            Forma = m.Forma
        }).ToList();
    }

    public async Task<MesaDTO?> GetMesaById(int idMesa, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔍 Obteniendo mesa {IdMesa}", idMesa);

        var mesa = await _mesasDAL.GetByPk(idMesa, idEmpresa, idSucursal);
        
        if (mesa == null)
            return null;

        return new MesaDTO
        {
            IdMesa = mesa.IdMesa,
            NumeroMesa = mesa.NumeroMesa,
            DescripcionMesa = mesa.DescripcionMesa,
            IdSalon = mesa.IdSalon,
            NombreSalon = mesa.NombreSalon,
            CantidadPersonas = mesa.CantidadPersonas,
            IdEstado = mesa.IdEstado,
            NombreEstado = mesa.NombreEstado,
            IdComanda = mesa.IdComanda,
            IdUsuario = mesa.IdUsuario,
            NombreUsuario = mesa.NombreUsuario,
            FechaApertura = mesa.FechaApertura,
            ImporteTotal = mesa.ImporteTotal
        };
    }

    public async Task ActualizarEstado(int idMesa, int estado, int? idComanda, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔄 Actualizando estado de mesa {IdMesa} a {Estado}", idMesa, estado);

        await _mesasDAL.UpdateEstado(idMesa, estado, idComanda, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Estado actualizado exitosamente");
    }

    public async Task CambiarMesa(int idComanda, int idMesaLiberar, int idMesaOcupar, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔄 Cambio de mesa - Comanda: {IdComanda}, De: {IdMesaLiberar} a {IdMesaOcupar}",
            idComanda, idMesaLiberar, idMesaOcupar);

        await _mesasDAL.CambioMesa(idComanda, idMesaLiberar, idMesaOcupar, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Cambio de mesa completado exitosamente");
    }
}

public interface IProductosService
{
    Task<List<ProductoDTO>> GetProductosByEmpresa(int idEmpresa, int idSucursal);
}

public class ProductosService : IProductosService
{
    private readonly IProductosDAL _productosDAL;
    private readonly ILogger<ProductosService> _logger;

    public ProductosService(IProductosDAL productosDAL, ILogger<ProductosService> logger)
    {
        _productosDAL = productosDAL;
        _logger = logger;
    }

    public async Task<List<ProductoDTO>> GetProductosByEmpresa(int idEmpresa, int idSucursal)
    {
        // MULTI-TENANT: Productos filtrados por empresa
        _logger.LogInformation("📦 Obteniendo productos para Empresa={IdEmpresa}", idEmpresa);

        var productos = await _productosDAL.GetByEmpresa(idEmpresa, idSucursal);

        return productos.Select(p => new ProductoDTO
        {
            IdProducto = p.IdProducto,
            Codigo = p.Codigo,
            Nombre = p.Nombre,
            Descripcion = p.Descripcion,
            IdCategoria = p.IdCategoria,
            NombreCategoria = p.NombreCategoria,
            Precio = p.Precio,
            ControlaStock = p.ControlaStock,
            Stock = p.Stock,
            Activo = p.Activo
        }).ToList();
    }
}
