using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MESAS_CAJERO
    {
        public static List<DAL.MESAS_CAJERO> read(int idSalon, int id_empresa, int id_sucursal)
        {
            try
            {
                //return DAL.MESAS_CAJERO.read(idSalon, id_empresa, id_sucursal);
                return DAL.MESAS_CAJERO.read(idSalon);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
