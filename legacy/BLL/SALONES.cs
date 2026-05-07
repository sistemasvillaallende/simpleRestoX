using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL
{
    public class SALONES
    {
        public static List<DAL.SALONES> read(int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.SALONES.read(id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DAL.SALONES getByPk(int pk, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.SALONES.getByPk(pk, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static int insert(string nombre, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.SALONES.insert(nombre, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void update(DAL.SALONES obj)
        {
            try
            {
                DAL.SALONES.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void delete(int id, int id_empresa, int id_sucursal)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    DAL.MESAS.deleteAll(id, id_empresa, id_sucursal);
                    DAL.SALONES.delete(id, id_empresa, id_sucursal);
                    scope.Complete();
                }
                DAL.SALONES.delete(id, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
