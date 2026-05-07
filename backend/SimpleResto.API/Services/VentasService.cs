using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using SimpleResto.API.DAL;
using SimpleResto.API.DTOs;

namespace SimpleResto.API.Services
{
    public interface IVentasService
    {
        Task<int> CerrarMesa(int idMesa, int idComanda, VentaDTO venta, List<DetalleVentaDTO> detalles, int idUsuario, int idEmpresa, int idSucursal);
        Task CobrarVenta(int idVenta, int idComanda, CobrarVentaRequest request, int idUsuario, int idEmpresa, int idSucursal);
    }

    public class VentasService : IVentasService
    {
        private readonly IVentasDAL _ventasDAL;
        private readonly IMesasDAL _mesasDAL;
        private readonly IComandasDAL _comandasDAL;
        private readonly DALBase _dal;

        public VentasService(IVentasDAL ventasDAL, IMesasDAL mesasDAL, IComandasDAL comandasDAL, DALBase dal)
        {
            _ventasDAL = ventasDAL;
            _mesasDAL = mesasDAL;
            _comandasDAL = comandasDAL;
            _dal = dal;
        }

        public async Task<int> CerrarMesa(int idMesa, int idComanda, VentaDTO venta, List<DetalleVentaDTO> detalles, int idUsuario, int idEmpresa, int idSucursal)
        {
            using var connection = _dal.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                int idVenta = await _ventasDAL.InsertarVenta(venta, detalles, connection, transaction, idEmpresa, idSucursal);
                await _mesasDAL.UpdateEstado(idMesa, 2, connection, transaction, idVenta, idEmpresa, idSucursal);
                await _comandasDAL.UpdateEstado(idComanda, idUsuario, 2, idEmpresa, idSucursal, connection, transaction);
                await transaction.CommitAsync();
                return idVenta;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task CobrarVenta(int idVenta, int idComanda, CobrarVentaRequest request, int idUsuario, int idEmpresa, int idSucursal)
        {
            using var connection = _dal.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Si hay descuento, calcular el monto real del descuento y guardar
                if (request.Descuento != null)
                {
                    var venta = await _ventasDAL.GetByPk(idVenta, idEmpresa, idSucursal)
                        ?? throw new InvalidOperationException("Venta no encontrada");

                    decimal montoDescuento;
                    if (request.Descuento.Opcion == 1)
                        montoDescuento = request.Descuento.Valor;
                    else
                        montoDescuento = Math.Round(venta.ImporteTotal * request.Descuento.Valor / 100, 2);

                    decimal montoFinal = venta.ImporteTotal - montoDescuento;

                    await _ventasDAL.InsertarDescuento(idVenta, idComanda, request.Descuento, montoDescuento, montoFinal, idEmpresa, idSucursal, idUsuario, connection, transaction);
                }

                await _ventasDAL.InsertarPagos(idVenta, request.Pagos, idEmpresa, idSucursal, idUsuario, connection, transaction);
                await _ventasDAL.MarcarPagada(idVenta, idEmpresa, idSucursal, connection, transaction);

                // Liberar la mesa: estado 1 = libre
                var ventaParaMesa = await _ventasDAL.GetByPk(idVenta, idEmpresa, idSucursal)
                    ?? throw new InvalidOperationException("Venta no encontrada al liberar mesa");
                await _mesasDAL.UpdateEstado(ventaParaMesa.IdMesa, 1, connection, transaction, 0, idEmpresa, idSucursal);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
