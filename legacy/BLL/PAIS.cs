using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PAIS
    {
        public static List<DAL.PAIS> read()
        {
            try
            {
                return DAL.PAIS.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
