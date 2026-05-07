using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Informes
    {

        public static string Movimientos(string fecha_desde, string fecha_hasta, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.Movimientos(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeVentas(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentas(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeVentasCamarero(DateTime fecha_desde, DateTime fecha_hasta, int id_camarero, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasCamarero(fecha_desde, fecha_hasta, id_camarero, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeVentasTurno(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTurno(fecha_desde, fecha_hasta, id_tipo_ticket, id_turno, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeVentasTurnoCamarero(DateTime fecha_desde, DateTime fecha_hasta, int id_turno, int id_camarero, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTurnoCamarero(fecha_desde, fecha_hasta, id_turno, id_camarero, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeProducto(DateTime fecha_desde, DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeProducto(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeCategoriaYProducto(DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto, int id_producto, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeCategoriaYProducto(fecha_desde, fecha_hasta, id_cate_producto, id_producto, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeCamarero(DateTime fecha_desde, DateTime fecha_hasta, int id_camarero, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeCamarero(fecha_desde, fecha_hasta, id_camarero, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeCategoria(DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeCategoria(fecha_desde, fecha_hasta, id_cate_producto, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static List<Entity.InformeProducto> InformeCategoriaYProductoExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto, int id_producto, 
            int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeCategoriaYProductoExcel(fecha_desde, fecha_hasta, id_cate_producto, id_producto, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static List<Entity.InformeProducto> InformeProductoExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeProductoExcel(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static List<Entity.InformeVenta> InformeVentasTurnoExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_producto, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTurnoExcel(fecha_desde, fecha_hasta, id_tipo_ticket, id_producto, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static List<Entity.InformeVenta> InformeVentasTiposTicketExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTiposTicketExcel(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        //
        public static string InformeVentas_reducido(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentas_reducido(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeVentasCamarero_reducido(DateTime fecha_desde, DateTime fecha_hasta, int id_camarero, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasCamarero_reducido(fecha_desde, fecha_hasta, id_camarero,  id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                                throw ex;
            }
        }
        public static string InformeVentasTurno_reducido(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTurno_reducido(fecha_desde, fecha_hasta, id_tipo_ticket, id_turno, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static string InformeVentasTurnoCamarero_reducido(DateTime fecha_desde, DateTime fecha_hasta, int id_turno, int id_camarero, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTurnoCamarero_reducido(fecha_desde, fecha_hasta, id_turno, id_camarero, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        //
        public static List<Entity.InformeVenta> InformeVentasTurnoExcel_reducido(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_producto,
            int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTurnoExcel_reducido(fecha_desde, fecha_hasta, id_tipo_ticket, id_producto, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static List<Entity.InformeVenta> InformeVentasTiposTicketExcel_reducido(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.InformeVentasTiposTicketExcel_reducido(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //*******************VENTAS Resumen********************************************************//
        public static List<Entity.Producto> GetProductosMasVendidos(DateTime fecha_desde, DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.Informes.GetProductosMasVendidos(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
