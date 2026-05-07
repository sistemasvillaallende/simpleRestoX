using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;
using SimpleResto.API.Entities;
using System.Data.SqlClient;

namespace SimpleResto.API.Services;

public interface IComandasService
{
    Task<ComandaDTO> AbrirMesa(AbrirMesaRequest request, int idUsuario, int idEmpresa, int idSucursal);
    Task<ComandaDTO> GetComanda(int idComanda, int idEmpresa, int idSucursal);
    Task<ComandaDTO> AgregarItem(AgregarItemComandaRequest request, int idUsuario, int idEmpresa, int idSucursal);
    Task<ComandaDTO> AgregarItems(AgregarItemComandaRequest request, int idUsuario, int idEmpresa, int idSucursal);
    Task CancelarComanda(int idComanda, int idEmpresa, int idSucursal);
}

public class ComandasService : IComandasService
{
    private readonly IComandasDAL _comandasDAL;
    private readonly IDetalleComandasDAL _detalleComandasDAL;
    private readonly IMesasDAL _mesasDAL;
    private readonly IProductosDAL _productosDAL;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ComandasService> _logger;

    public ComandasService(
        IComandasDAL comandasDAL,
        IDetalleComandasDAL detalleComandasDAL,
        IMesasDAL mesasDAL,
        IProductosDAL productosDAL,
        IConfiguration configuration,
        ILogger<ComandasService> logger)
    {
        _comandasDAL = comandasDAL;
        _detalleComandasDAL = detalleComandasDAL;
        _mesasDAL = mesasDAL;
        _productosDAL = productosDAL;
        _configuration = configuration;
        _logger = logger;
    }

    private string GetConnectionString() =>
        _configuration.GetConnectionString("DefaultConnection")!;

    public async Task<ComandaDTO> AgregarItems(AgregarItemComandaRequest request, int idUsuario, int idEmpresa, int idSucursal)
    {
        // MULTI-TENANT: Validar comanda
        var comanda = await _comandasDAL.GetByPk(request.IdComanda, idEmpresa, idSucursal);
        if (comanda == null)
        {
            throw new InvalidOperationException("Comanda no encontrada");
        }

        if (comanda.IdEstado != 1) // 1 = Abierta
        {
            throw new InvalidOperationException("La comanda no está abierta");
        }

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            decimal totalAgregado = 0;
            // Solo insertar productos marcados como nuevos
            var itemsNuevos = request.Items.Where(i => i.EsNuevo).ToList();
            foreach (var item in itemsNuevos)
            {
                // Validar producto
                var producto = await _productosDAL.GetByPk(item.IdProducto, idEmpresa, idSucursal);
                if (producto == null || !producto.Activo)
                {
                    throw new InvalidOperationException($"Producto no encontrado o inactivo: {item.IdProducto}");
                }

                for (int i = 0; i < item.Cantidad; i++)
                {
                    var detalle = new DetalleComanda
                    {
                        IdComanda = request.IdComanda,
                        IdProducto = item.IdProducto,
                        Cantidad = 1, // LEGACY: Siempre 1, se repite el registro si se necesitan más
                        Precio = producto.Precio,
                        Importe = producto.Precio,
                        Observaciones = item.Observaciones,
                        FechaHora = DateTime.Now,
                        IdUsuario = idUsuario,
                        Impreso = false,
                        EsNuevo = item.EsNuevo
                    };

                    await _detalleComandasDAL.Insert(detalle, idEmpresa, idSucursal, connection, transaction);
                    totalAgregado += detalle.Importe;
                }
            }

            // 2. Actualizar total de la comanda (si corresponde)
            // var nuevoTotal = comanda.ImporteTotal + totalAgregado;
            // await _comandasDAL.UpdateImporteTotal(request.IdComanda, nuevoTotal, idEmpresa, idSucursal, connection, transaction);

            await transaction.CommitAsync();

            _logger.LogInformation("✅ Carrito procesado - Comanda: {IdComanda}, Items: {CantidadItems}",
                request.IdComanda, request.Items.Count);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "❌ Error al agregar items a comanda {IdComanda}", request.IdComanda);
            throw;
        }

        // Consultar la comanda actualizada fuera del using (transacción ya cerrada)
        return await GetComanda(request.IdComanda, idEmpresa, idSucursal);
    }

    /// <summary>
    /// Abre una mesa creando una comanda
    /// TRANSACCIÓN: INSERT COMANDA + UPDATE MESAS
    /// </summary>
    public async Task<ComandaDTO> AbrirMesa(AbrirMesaRequest request, int idUsuario, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔓 Intentando abrir mesa - IdMesa: {IdMesa}, Usuario: {IdUsuario}, Personas: {Personas}",
            request.IdMesa, idUsuario, request.CantidadPersonas);

        // MULTI-TENANT: Validar que la mesa pertenece a la empresa/sucursal
        var mesa = await _mesasDAL.GetByPk(request.IdMesa, idEmpresa, idSucursal);
        if (mesa == null)
        {
            _logger.LogWarning("❌ Mesa no encontrada - IdMesa: {IdMesa}, Empresa: {IdEmpresa}, Sucursal: {IdSucursal}",
                request.IdMesa, idEmpresa, idSucursal);
            throw new InvalidOperationException("Mesa no encontrada o no pertenece a esta empresa/sucursal");
        }

        _logger.LogDebug("📊 Estado actual de la mesa - IdEstado: {IdEstado}, IdComanda: {IdComanda}, Numero: {Numero}",
            mesa.IdEstado, mesa.IdComanda, mesa.NumeroMesa);

        if (mesa.IdEstado != 0) // 0 = Libre
        {
            var estadoNombre = mesa.IdEstado switch
            {
                1 => "Ocupada",
                2 => "Por Facturar",
                _ => $"Estado {mesa.IdEstado}"
            };
            _logger.LogWarning("❌ Mesa no disponible - Mesa: {Numero}, Estado: {Estado} ({IdEstado}), Comanda: {IdComanda}",
                mesa.NumeroMesa, estadoNombre, mesa.IdEstado, mesa.IdComanda);
            throw new InvalidOperationException($"La mesa no está libre (Estado: {estadoNombre})");
        }

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            // 1. Crear comanda
            var comanda = new Comanda
            {
                IdEmpresa = idEmpresa,
                IdSucursal = idSucursal,
                IdMesa = request.IdMesa,
                IdUsuarioApertura = idUsuario,
                FechaApertura = DateTime.Now,
                IdCliente = request.IdCliente,
                CantidadPersonas = request.CantidadPersonas,
                Observaciones = request.Observaciones,
                IdEstado = 1, // 1 = Abierta
                ImporteTotal = 0
            };

            var idComanda = await _comandasDAL.Insert(comanda, connection, transaction);
            comanda.IdComanda = idComanda;
            _logger.LogDebug("✓ Comanda insertada con ID: {IdComanda}", idComanda);

            // 2. Actualizar mesa (nota: el estado operacional está en COMANDA, no en MESAS)
            mesa.IdEstado = 1; // 1 = Ocupada
            mesa.IdComanda = idComanda;
            mesa.IdUsuario = idUsuario;
            mesa.FechaApertura = DateTime.Now;

            await _mesasDAL.Update(mesa, connection, transaction);
            _logger.LogDebug("✓ Relación mesa-comanda establecida");

            await transaction.CommitAsync();
            _logger.LogInformation("✅ Mesa abierta exitosamente - Mesa: {NumeroMesa} (ID:{IdMesa}), Comanda: {IdComanda}, Personas: {Personas}",
                mesa.NumeroMesa, mesa.IdMesa, idComanda, request.CantidadPersonas);

            // Retornar DTO
            return new ComandaDTO
            {
                IdComanda = idComanda,
                NumeroMesa = mesa.NumeroMesa,
                FechaApertura = comanda.FechaApertura,
                NombreUsuarioApertura = string.Empty, // Se puede cargar con otro query si es necesario
                NombreCliente = null,
                CantidadPersonas = comanda.CantidadPersonas,
                Observaciones = comanda.Observaciones,
                IdEstado = comanda.IdEstado,
                ImporteTotal = 0,
                Detalles = new List<DetalleComandaDTO>()
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "❌ Error al abrir mesa {IdMesa}", request.IdMesa);
            throw;
        }
    }

    /// <summary>
    /// Obtiene una comanda con sus detalles
    /// </summary>
    public async Task<ComandaDTO> GetComanda(int idComanda, int idEmpresa, int idSucursal)
    {
        // MULTI-TENANT: Validación
        var comanda = await _comandasDAL.GetByPk(idComanda, idEmpresa, idSucursal);
        if (comanda == null)
        {
            throw new InvalidOperationException("Comanda no encontrada");
        }

        var detalles = await _detalleComandasDAL.GetByIdComanda(idComanda, idEmpresa, idSucursal);

        return new ComandaDTO
        {
            IdComanda = comanda.IdComanda,
            NumeroMesa = comanda.NumeroMesa,
            FechaApertura = comanda.FechaApertura,
            NombreUsuarioApertura = comanda.NombreUsuarioApertura ?? string.Empty,
            NombreCliente = comanda.NombreCliente,
            CantidadPersonas = comanda.CantidadPersonas,
            Observaciones = comanda.Observaciones,
            IdEstado = comanda.IdEstado,
            ImporteTotal = comanda.ImporteTotal,
            Detalles = detalles.Select(d => new DetalleComandaDTO
            {
                IdDetalleComanda = d.IdDetalleComanda,
                IdProducto = d.IdProducto,
                NombreProducto = d.NombreProducto ?? string.Empty,
                Cantidad = d.Cantidad,
                Precio = d.Precio,
                Importe = d.Importe,
                Observaciones = d.Observaciones,
                FechaHora = d.FechaHora,
                EsNuevo = false // Siempre false al cargar desde la base
            }).ToList()
        };
    }

    /// <summary>
    /// Agrega un item a la comanda
    /// TRANSACCIÓN: INSERT DETALLE_COMANDA + UPDATE COMANDA (ImporteTotal)
    /// </summary>
    public async Task<ComandaDTO> AgregarItem(AgregarItemComandaRequest request, int idUsuario, int idEmpresa, int idSucursal)
    {
        // MULTI-TENANT: Validar comanda
        var comanda = await _comandasDAL.GetByPk(request.IdComanda, idEmpresa, idSucursal);
        if (comanda == null)
        {
            throw new InvalidOperationException("Comanda no encontrada");
        }

        if (comanda.IdEstado != 1) // 1 = Abierta
        {
            throw new InvalidOperationException("La comanda no está abierta");
        }

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            decimal totalAgregado = 0;
            foreach (var item in request.Items)
            {
                // Validar producto
                var producto = await _productosDAL.GetByPk(item.IdProducto, idEmpresa, idSucursal);
                if (producto == null || !producto.Activo)
                {
                    throw new InvalidOperationException($"Producto no encontrado o inactivo: {item.IdProducto}");
                }

                for (int i = 0; i < item.Cantidad; i++)
                {
                    var detalle = new DetalleComanda
                    {
                        IdComanda = request.IdComanda,
                        IdProducto = item.IdProducto,
                        Cantidad = 1, // LEGACY: Siempre 1, se repite el registro si se necesitan más
                        Precio = producto.Precio,
                        Importe = producto.Precio,
                        Observaciones = item.Observaciones,
                        FechaHora = DateTime.Now,
                        IdUsuario = idUsuario,
                        Impreso = true
                    };

                    await _detalleComandasDAL.Insert(detalle, idEmpresa, idSucursal, connection, transaction);
                    totalAgregado += detalle.Importe;
                }
            }

            await transaction.CommitAsync();

            _logger.LogInformation("✅ Item(s) agregado(s) - Comanda: {IdComanda}, Items: {CantidadItems}",
                request.IdComanda, request.Items.Count);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "❌ Error al agregar item(s) a comanda {IdComanda}", request.IdComanda);
            throw;
        }

        // Consultar la comanda actualizada fuera del using (transacción ya cerrada)
        return await GetComanda(request.IdComanda, idEmpresa, idSucursal);
    }

    /// <summary>
    /// Cancela una comanda vacía (sin items) y libera la mesa
    /// TRANSACCIÓN: DELETE COMANDA + UPDATE MESAS
    /// </summary>
    public async Task CancelarComanda(int idComanda, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🗑️ Intentando cancelar comanda - IdComanda: {IdComanda}", idComanda);

        using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            // 1. Validar que la comanda existe y pertenece a la empresa/sucursal
            var comanda = await _comandasDAL.GetByPk(idComanda, idEmpresa, idSucursal, connection, transaction);
            if (comanda == null)
            {
                _logger.LogWarning("❌ Comanda no encontrada - IdComanda: {IdComanda}, Empresa: {IdEmpresa}, Sucursal: {IdSucursal}",
                    idComanda, idEmpresa, idSucursal);
                throw new InvalidOperationException("Comanda no encontrada o no pertenece a esta empresa/sucursal");
            }

            // 2. Verificar que no tiene items
            var detalles = await _detalleComandasDAL.GetByComanda(idComanda, connection, transaction);
            if (detalles.Any())
            {
                _logger.LogWarning("❌ No se puede cancelar comanda con items - IdComanda: {IdComanda}, Cantidad Items: {CantidadItems}",
                    idComanda, detalles.Count);
                throw new InvalidOperationException("No se puede cancelar una comanda que ya tiene items");
            }

            // 3. Obtener la mesa asociada
            var mesa = await _mesasDAL.GetByPk(comanda.IdMesa, idEmpresa, idSucursal, connection, transaction);
            if (mesa == null)
            {
                _logger.LogWarning("❌ Mesa no encontrada - IdMesa: {IdMesa}", comanda.IdMesa);
                throw new InvalidOperationException("Mesa asociada no encontrada");
            }

            // 4. Eliminar la comanda
            await _comandasDAL.Delete(idComanda, idEmpresa, idSucursal, connection, transaction);
            _logger.LogDebug("✓ Comanda eliminada - ID: {IdComanda}", idComanda);

            // 5. Liberar la mesa
            mesa.IdEstado = 0; // 0 = Libre
            mesa.IdComanda = null;
            mesa.IdUsuario = null;
            mesa.FechaApertura = null;

            await _mesasDAL.Update(mesa, connection, transaction);
            _logger.LogDebug("✓ Mesa liberada - Numero: {NumeroMesa} (ID:{IdMesa})", mesa.NumeroMesa, mesa.IdMesa);

            await transaction.CommitAsync();
            _logger.LogInformation("✅ Comanda cancelada exitosamente - IdComanda: {IdComanda}, Mesa: {NumeroMesa}",
                idComanda, mesa.NumeroMesa);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "❌ Error al cancelar comanda {IdComanda}", idComanda);
            throw;
        }
    }
}
