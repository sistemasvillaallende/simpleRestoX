using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class VENTAS
    {
        public static int nuevaVenta(DAL.VENTAS obj, List<DAL.DETALLE_VTAS> lst,
            int id_empresa, int id_sucursal)
        {
            SqlConnection cn = DAL.DALBase.GetConnection();
            SqlTransaction trx = null;
            try
            {
                cn.Open();
                trx = cn.BeginTransaction();
                int idVenta = DAL.VENTAS.nuevaVenta(obj, lst, cn, trx, id_empresa, id_sucursal);
                BLL.MESAS.updateEstado(obj.ID_MESA, 2, cn, trx, idVenta, id_empresa, id_sucursal);
                DAL.COMANDA.updateEstado(obj.ID_COMANDA, obj.ID_CAMARERO, 2, id_empresa, id_sucursal);
                trx.Commit();
                return idVenta;
            }
            catch (Exception ex)
            {
                trx.Rollback();
                throw ex;
            }
        }
        public static List<DAL.VENTAS> getLstMovimientos()
        {
            SqlConnection cn = DAL.DALBase.GetConnection();
            try
            {
                cn.Open();
                return DAL.VENTAS.getLstMovimientos(cn);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static List<DAL.VENTAS> read(int idSucursal)
        {
            try
            {
                return DAL.VENTAS.read(idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.VENTAS getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.VENTAS.getByPk(pk, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.VENTAS> MovimientosTurnosCamarero(string fecha_desde, string fecha_hasta, string turno, string camarero)
        {
            try
            {
                return DAL.VENTAS.MovimientosTurnosCamarero(fecha_desde, fecha_hasta, turno, camarero);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public static Entity.Resultado MontosCalculados(string fecha_desde, string fecha_hasta,
            int idSucursal)
        {
            try
            {
                return DAL.VENTAS.MontosCalculados(fecha_desde, fecha_hasta, idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //




        //public static List<Entity.InformeVenta> InformeVentas(DateTime fecha_desde, DateTime fecha_hasta)
        //{
        //    try
        //    {
        //        return DAL.VENTAS.InformeVentas(fecha_desde, fecha_hasta);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
    }
}
