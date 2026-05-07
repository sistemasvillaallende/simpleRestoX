using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class DESCUENTOS
    {
        public static List<DAL.DESCUENTOS> read(int idSucursal)
        {
            try
            {
                return DAL.DESCUENTOS.read(idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.DESCUENTOS getByPk(int pk)
        {
            try
            {
                return DAL.DESCUENTOS.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(DAL.DESCUENTOS obj)
        {
            try
            {
                DAL.DESCUENTOS.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.DESCUENTOS obj)
        {
            try
            {
                DAL.DESCUENTOS.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(DAL.DESCUENTOS obj)
        {
            try
            {
                DAL.DESCUENTOS.delete(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
