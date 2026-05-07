using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TAGS_X_COMANDA
    {
        public static List<DAL.TAGS_X_COMANDA> read(int idDetalleComanda, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.TAGS_X_COMANDA.read(idDetalleComanda, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(int idDetalleComanda, int id_empresa, int id_sucursal)
        {
            try
            {
                DAL.TAGS_X_COMANDA.delete(idDetalleComanda, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
