using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TB_PLANES_PAGO
    {
        public static List<DAL.TB_PLANES_PAGO> read(int idTarjeta)
        {
            try
            {
                return DAL.TB_PLANES_PAGO.read(idTarjeta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DAL.TB_PLANES_PAGO getByPk(int id)
        {
            try
            {
                return DAL.TB_PLANES_PAGO.getByPk(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
