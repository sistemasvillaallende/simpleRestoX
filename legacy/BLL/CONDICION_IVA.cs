using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CONDICION_IVA
    {
        public static List<DAL.CONDICION_IVA> read()
        {
            try
            {
                return DAL.CONDICION_IVA.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.CONDICION_IVA getByPk(int pk)
        {
            try
            {
                return DAL.CONDICION_IVA.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(DAL.CONDICION_IVA obj)
        {
            try
            {
                DAL.CONDICION_IVA.insert(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.CONDICION_IVA obj)
        {
            try
            {
                DAL.CONDICION_IVA.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(int id)
        {
            try
            {
                DAL.CONDICION_IVA.delete(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
