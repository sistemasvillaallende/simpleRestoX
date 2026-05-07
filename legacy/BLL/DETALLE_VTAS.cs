using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DETALLE_VTAS
    {
        public void insertDetalle_vtas(List<DAL.DETALLE_VTAS> lstDetalle_vta, SqlConnection cn, SqlTransaction trx, int idVta)
        {
            DAL.DETALLE_VTAS.insertDetalle_vtas(lstDetalle_vta, cn, trx, idVta);

        }
        public void insertDetalle_vtas(DAL.DETALLE_VTAS obj)
        {
            DAL.DETALLE_VTAS.insertDetalle_vtas(obj);

        }

        public static List<DAL.DETALLE_VTAS> getByVta(int idVenta, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.DETALLE_VTAS.getByVta(idVenta, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
