using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;

namespace SimpleResto.API.Services;

/// <summary>
/// Servicio para configuración y gestión de mesas en plano
/// </summary>
public interface IMesasConfigService
{
    Task<List<MesaConfigDTO>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal);
    Task<MesaConfigDTO?> GetMesaById(int idMesa, int idEmpresa, int idSucursal);
    Task<bool> ValidarDisponibilidad(int numeroMesa, int idSalon, int idEmpresa, int idSucursal);
    Task<int> CrearMesa(MesaCreateRequest request, int idEmpresa, int idSucursal);
    Task ActualizarMesa(int idMesa, MesaUpdateRequest request, int idEmpresa, int idSucursal);
    Task ActualizarPosicion(int idMesa, int nuevaPosicion, int idEmpresa, int idSucursal);
    Task EliminarMesa(int idMesa, int idEmpresa, int idSucursal);
    Task DeshabilitarMesa(int idMesa, int idEmpresa, int idSucursal);
}

public class MesasConfigService : IMesasConfigService
{
    private readonly IMesasConfigDAL _mesasConfigDAL;
    private readonly ILogger<MesasConfigService> _logger;

    public MesasConfigService(
        IMesasConfigDAL mesasConfigDAL,
        ILogger<MesasConfigService> logger)
    {
        _mesasConfigDAL = mesasConfigDAL;
        _logger = logger;
    }

    public async Task<List<MesaConfigDTO>> GetMesasBySalon(int idSalon, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("📋 Obteniendo mesas de configuración - Salón: {IdSalon}, Empresa: {IdEmpresa}, Sucursal: {IdSucursal}",
            idSalon, idEmpresa, idSucursal);

        return await _mesasConfigDAL.GetBySalon(idSalon, idEmpresa, idSucursal);
    }

    public async Task<MesaConfigDTO?> GetMesaById(int idMesa, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔍 Obteniendo mesa {IdMesa}", idMesa);
        return await _mesasConfigDAL.GetById(idMesa, idEmpresa, idSucursal);
    }

    public async Task<bool> ValidarDisponibilidad(int numeroMesa, int idSalon, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("✅ Validando disponibilidad - Mesa: {NumeroMesa}, Salón: {IdSalon}",
            numeroMesa, idSalon);

        return await _mesasConfigDAL.ValidarDisponibilidad(numeroMesa, idSalon, idEmpresa, idSucursal);
    }

    public async Task<int> CrearMesa(MesaCreateRequest request, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("➕ Creando mesa - Número: {NumeroMesa}, Salón: {IdSalon}, Posición: {Posicion}",
            request.NumeroMesa, request.IdSalon, request.Posicion);

        // Validar disponibilidad del número de mesa
        var disponible = await _mesasConfigDAL.ValidarDisponibilidad(
            request.NumeroMesa,
            request.IdSalon,
            idEmpresa,
            idSucursal);

        if (!disponible)
        {
            _logger.LogWarning("⚠️ Mesa {NumeroMesa} ya existe en salón {IdSalon}",
                request.NumeroMesa, request.IdSalon);
            throw new InvalidOperationException($"El número de mesa {request.NumeroMesa} ya existe en este salón");
        }

        var idMesa = await _mesasConfigDAL.Insert(request, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Mesa creada exitosamente - ID: {IdMesa}", idMesa);
        return idMesa;
    }

    public async Task ActualizarMesa(int idMesa, MesaUpdateRequest request, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("✏️ Actualizando mesa {IdMesa}", idMesa);

        request.IdMesa = idMesa;
        await _mesasConfigDAL.Update(request, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Mesa {IdMesa} actualizada exitosamente", idMesa);
    }

    public async Task ActualizarPosicion(int idMesa, int nuevaPosicion, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔄 Moviendo mesa {IdMesa} a posición {NuevaPosicion}",
            idMesa, nuevaPosicion);

        await _mesasConfigDAL.UpdatePosicion(idMesa, nuevaPosicion, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Mesa {IdMesa} movida exitosamente", idMesa);
    }

    public async Task EliminarMesa(int idMesa, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🗑️ Eliminando mesa {IdMesa}", idMesa);

        await _mesasConfigDAL.Delete(idMesa, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Mesa {IdMesa} eliminada exitosamente", idMesa);
    }

    public async Task DeshabilitarMesa(int idMesa, int idEmpresa, int idSucursal)
    {
        _logger.LogInformation("🔒 Deshabilitando mesa {IdMesa}", idMesa);

        await _mesasConfigDAL.Ocultar(idMesa, idEmpresa, idSucursal);

        _logger.LogInformation("✅ Mesa {IdMesa} deshabilitada exitosamente", idMesa);
    }
}
