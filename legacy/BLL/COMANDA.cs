using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL
{
    public class COMANDA
    {
        public static int insert(DAL.COMANDA obj)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    int idComanda = DAL.COMANDA.insert(obj);
                    BLL.MESAS.updateEstado(obj.ID_MESA, 1, idComanda, obj.ID_EMPRESA, obj.ID_SUCURSAL);
                    scope.Complete();
                    return idComanda;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //public static void delete(int id, int idMesa)
        //{
        //    try
        //    {
        //        using (TransactionScope scope = new TransactionScope())
        //        {
        //            List<DAL.DETALLE_COMANDA> lst = DAL.DETALLE_COMANDA.getByVtaAll(id);
        //            foreach (var item in lst)
        //            {
        //                BLL.DETALLE_COMANDA.delete(item.ID);
        //            }
        //            DAL.COMANDA.delete(id);
        //            BLL.MESAS.updateEstado(idMesa, 0, 0);
        //            scope.Complete();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        public static DAL.COMANDA getByPk(int id, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.COMANDA.getByPk(id, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string InformeComandasXml(DateTime fecha_desde, DateTime fecha_hasta,
            out Entity.Resultado oResultado, int idSucursal)
        {
            try
            {
                return DAL.COMANDA.InformeComandasXml(fecha_desde, fecha_hasta,
                    out oResultado, idSucursal);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string InformeComandasXmlDateTime(DateTime fecha_desde,
            DateTime fecha_hasta, out Entity.Resultado oResultado, int idSucursal)
        {
            try
            {
                return DAL.COMANDA.InformeComandasXmlDateTime(fecha_desde, fecha_hasta,
                    out oResultado, idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string InformeComandasXmlByIdPlanilla(string id_planilla,
            out Entity.Resultado oResultado, int idSucursal)
        {
            try
            {
                return DAL.COMANDA.InformeComandasXmlByIdPlanilla(id_planilla,
                    out oResultado, idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}
