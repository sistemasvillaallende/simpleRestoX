using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class PLAN_CUENTAS
    {
        //public static List<DAL.PLAN_CUENTAS> readGrupo_cuenta(int id)
        //{
        //  try
        //  {
        //    DAL.PLAN_CUENTAS.readGrupo_cuenta(id);
        //  }
        //  catch (Exception ex)
        //  {

        //    throw ex;
        //  }
        //}

        public static DataSet ListGrupo_cuenta(int id, int idSucursal)
        {
            return DAL.PLAN_CUENTAS.ListGrupo_cuenta(id, idSucursal);
        }

        public static DataSet ListPlan_cuenta(int id_tipo_cuenta, int id_grupo_cuenta,
            int idSucursal)
        {
            return DAL.PLAN_CUENTAS.ListPlan_cuenta(id_tipo_cuenta, id_grupo_cuenta,
                idSucursal);
        }

        public static DataSet ListTipos_mov_cta(int id)
        {
            return DAL.PLAN_CUENTAS.ListTipos_mov_cta(id);
        }

        public static DataSet ListTipos_cuenta(int id)
        {
            return DAL.PLAN_CUENTAS.ListTipos_cuenta(id);
        }

        public static void insertPlan_Cuentas(DAL.PLAN_CUENTAS obj, int idSucursal)
        {
            SqlConnection cn = DAL.DALBase.GetConnection();
            SqlTransaction trx = null;

            try
            {
                cn.Open();
                trx = cn.BeginTransaction();
                DAL.PLAN_CUENTAS.insertPlan_Cuentas(obj, cn, trx, idSucursal);
                trx.Commit();
            }
            catch (Exception ex)
            {
                trx.Rollback();
                throw ex;
            }
        }
        /// <summary>
        /// ////////////////////////////////////////////////////////////////////////
        /// </summary>
        /// <param name="obj"></param>
        //public static void insert(DAL.PLAN_CUENTAS obj)
        //{
        //  try
        //  {
        //    DAL.PLAN_CUENTAS.insert(obj);
        //  }
        //  catch (Exception ex)
        //  {
        //    throw ex;
        //  }
        //}


        public static List<DAL.PLAN_CUENTAS> read(int anio, int idSucursal)
        {
            try
            {
                return DAL.PLAN_CUENTAS.read(anio, idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static DAL.PLAN_CUENTAS getByPk(int id_tipo_cuenta, int id_grupo_cuenta, 
            int id_cuenta, int anio, int idSucursal)
        {
            try
            {
                return DAL.PLAN_CUENTAS.getByPk(id_tipo_cuenta, id_grupo_cuenta, 
                    id_cuenta, anio, idSucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static void updateDescripcion(DAL.PLAN_CUENTAS obj, int id_tipo_cuenta, 
            int id_grupo_cuenta, int id_cuenta, int anio, int idSucursal)
        {
            try
            {
                DAL.PLAN_CUENTAS.updateDescripcion(obj, id_tipo_cuenta, id_grupo_cuenta, 
                    id_cuenta, anio, idSucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public static void deletePlan(int id_tipo_cuenta, int id_grupo_cuenta, 
            int id_cuenta, int anio, int idSucursal)
        {
            try
            {
                DAL.PLAN_CUENTAS.deletePlan(id_tipo_cuenta, id_grupo_cuenta, 
                    id_cuenta, anio, idSucursal);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public static int ValidaDescripcion(DAL.PLAN_CUENTAS obj)
        {
            try
            {
                return DAL.PLAN_CUENTAS.ValidaDescripcion(obj);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public static void nuevoPlanCta(int anio_anterior, int anio, int idSucursal)
        {
            DAL.PLAN_CUENTAS.nuevoPlanCta(anio_anterior, anio, idSucursal);
        }

        public static void ActivarPlan(int anio, short activar, int idSucursal)
        {
            DAL.PLAN_CUENTAS.ActivarPlan(anio, activar, idSucursal);
        }
    }


}
