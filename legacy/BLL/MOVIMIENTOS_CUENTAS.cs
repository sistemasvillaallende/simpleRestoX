
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class MOVIMIENTOS_CUENTAS
    {
        public static List<DAL.MOVIMIENTOS_CUENTAS> read(int idSucursal)
        {
            return DAL.MOVIMIENTOS_CUENTAS.read(idSucursal);
        }

        public static void Insert(DAL.MOVIMIENTOS_CUENTAS obj, int usuario)
        {
            SqlConnection cn;
            cn = DAL.DALBase.GetConnection();
            SqlTransaction trx = null;
            try
            {
                cn.Open();
                trx = cn.BeginTransaction();
                DAL.MOVIMIENTOS_CUENTAS.Insert(obj, cn, trx, usuario);
                trx.Commit();
            }
            catch (Exception ex)
            {
                trx.Rollback();
                throw ex;
            }
            finally
            {
                trx = null;
            }
        }

        public static DAL.MOVIMIENTOS_CUENTAS getByPk(int id_tipo_cuenta, 
            int id_grupo_cuenta, int id_cuenta, int id_tipo_movimiento, 
            int nro_comprobante, int idSucursal)
        {
            try
            {
                return DAL.MOVIMIENTOS_CUENTAS.getByPk(id_tipo_cuenta, id_grupo_cuenta, 
                    id_cuenta, id_tipo_movimiento, nro_comprobante, idSucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static void Delete_Movimiento(DAL.MOVIMIENTOS_CUENTAS oMC)
        {
            //try
            //{
            //    DAL.MOVIMIENTOS_CUENTAS.Delete_Movimiento(oMC, cn, trx);
            //}
            //catch (Exception ex)
            //{

            //    throw ex;
            //}


            SqlConnection cn;
            cn = DAL.DALBase.GetConnection();
            SqlTransaction trx = null;
            try
            {
                cn.Open();
                trx = cn.BeginTransaction();
                DAL.MOVIMIENTOS_CUENTAS.Delete_Movimiento(oMC, cn, trx);
                trx.Commit();
            }
            catch (Exception ex)
            {
                trx.Rollback();
                throw ex;
            }
            finally
            { cn.Close(); }
        }


    }
}
