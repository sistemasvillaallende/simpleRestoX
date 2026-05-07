using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CAMAREROS
    {

        public static List<DAL.CAMAREROS> read()
        {
            try
            {
                return DAL.CAMAREROS.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static DAL.CAMAREROS getByPk(int pk)
        {
            try
            {
                return DAL.CAMAREROS.getByPk(pk);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void insert(DAL.CAMAREROS obj)
        {
            SqlConnection cn = DAL.DALBase.GetConnection();
            SqlTransaction trx = null;
            try
            {
                trx = cn.BeginTransaction();
                DAL.CAMAREROS.insert(obj, cn, trx);
                trx.Commit();
            }
            catch (Exception ex)
            {
                trx.Rollback();
                throw ex;
            }
        }

        public static void update(DAL.CAMAREROS obj)
        {

            try
            {
                DAL.CAMAREROS.update(obj);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static void bajaCamarero(DAL.CAMAREROS obj)
        {
            try
            {
                DAL.CAMAREROS.bajaCamarero(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void activarCamarero(DAL.CAMAREROS obj)
        {
            try
            {
                DAL.CAMAREROS.bajaCamarero(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void deleteCamarero(int id)
        {
            try
            {
                DAL.CAMAREROS.deleteCamarero(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        
    }
}
