using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class LOTE_FACTURA
    {
        public static int insert(DAL.LOTE_FACTURA obj)
        {
            try
            {
                return DAL.LOTE_FACTURA.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
