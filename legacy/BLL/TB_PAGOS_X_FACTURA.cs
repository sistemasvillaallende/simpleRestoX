using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL
{
    public class TB_PAGOS_X_FACTURA
    {
        public static List<DAL.TB_PAGOS_X_FACTURA> read()
        {
            try
            {
                return DAL.TB_PAGOS_X_FACTURA.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void insert(List<DAL.PAGOS_X_FACTURA> lst, int idMesa, int idComanda, int usuario, int idFactura,
            int id_empresa, int id_sucursal)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    foreach (var item in lst)
                    {
                        DAL.PAGOS_X_FACTURA.insert(item);
                    }
                    DAL.COMANDA.updateEstado(idComanda, usuario, 3, id_empresa, id_sucursal);
                    DAL.MESAS.updateEstado(idMesa, 0, 0, id_empresa, id_sucursal);
                    DAL.VENTAS.update(idFactura, usuario, id_empresa, id_sucursal);

                    scope.Complete();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static void insert_con_descuento(List<DAL.PAGOS_X_FACTURA> lst, int idMesa, int idComanda,
            int usuario, int idFactura, decimal monto_descuento, int id_empresa, int id_sucursal)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    foreach (var item in lst)
                    {
                        DAL.PAGOS_X_FACTURA.insert(item);
                    }
                    DAL.COMANDA.updateEstado(idComanda, 3);
                    DAL.MESAS.updateEstado(idMesa, 3, 0, id_empresa, id_sucursal);
                    DAL.VENTAS.update_con_descuento(idFactura, usuario, monto_descuento);

                    scope.Complete();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



    }
}
