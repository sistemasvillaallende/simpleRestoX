using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PROVINCIAS
    {
        public static List<DAL.PROVINCIAS> read(int idPais)
        {
            try
            {
                return DAL.PROVINCIAS.read(idPais);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
