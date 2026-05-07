using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL
{
    public class DETALLE_COMANDA
    {
        public static int insert(DAL.DETALLE_COMANDA obj, List<DAL.TAGS_X_COMANDA> lst)
        {
            try
            {
                int id = 0;
                using (TransactionScope scope = new TransactionScope())
                {
                    id = DAL.DETALLE_COMANDA.insert(obj);
                    foreach (var item in lst)
                    {
                        item.ID_DETALLE_COMANDA = id;
                        DAL.TAGS_X_COMANDA.insert(item);

                    }
                    scope.Complete();
                }
                return id;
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
                    BLL.TAGS_X_COMANDA.delete(id, id_empresa, id_sucursal);
                    DAL.DETALLE_COMANDA.delete(id, id_empresa, id_sucursal);
                    scope.Complete();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<DAL.DETALLE_COMANDA> getByVta(int idComanda, int id_empresa, int id_sucursal)
        {
            try
            {
                return DAL.DETALLE_COMANDA.getByVta(idComanda, id_empresa, id_sucursal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void updateImpresion(int id, int usuario)
        {
            try
            {
                //DAL.DETALLE_COMANDA.updateImpresion(id, usuario);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
