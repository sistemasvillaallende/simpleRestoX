using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class TB_MEDIOS_PAGO
    {
        public static List<DAL.TB_MEDIOS_PAGO> read()
        {
            try
            {
                return DAL.TB_MEDIOS_PAGO.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DAL.TB_MEDIOS_PAGO getByPk(int pk)
        {
            try
            {
                return DAL.TB_MEDIOS_PAGO.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
