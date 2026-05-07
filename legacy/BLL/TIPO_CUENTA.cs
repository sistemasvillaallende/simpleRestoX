using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
  public class TIPO_CUENTA
  {
    public static List<DAL.TIPO_CUENTA> read()
    {
      try
      {
        return DAL.TIPO_CUENTA.read();

      }
      catch (Exception ex)
      {

        throw ex;
      }
    }
  }
}
