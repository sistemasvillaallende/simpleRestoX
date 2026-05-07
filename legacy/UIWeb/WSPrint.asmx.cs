using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace UIWeb
{
    /// <summary>
    /// Descripción breve de WSPrint
    /// </summary>
    [WebService(Namespace = "https://bodegonmendoza.com.ar/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class WSPrint : System.Web.Services.WebService
    {

        [WebMethod]
        public List<DAL.WSPrint.COCINAS> cocinasRead()
        {
            try
            {
                return DAL.WSPrint.COCINAS.read();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public DAL.WSPrint.COMANDA comandagetByPk(int id)
        {
            try
            {
                return DAL.WSPrint.COMANDA.getByPk(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public List<DAL.WSPrint.DETALLE_COMANDA> detalleComandagetByLote(int idLote)
        {
            try
            {
                return DAL.WSPrint.DETALLE_COMANDA.getByLote(idLote);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public void detalleComandaUpdateEstado(int id, int estado)
        {
            try
            {
                DAL.WSPrint.DETALLE_COMANDA.updateEstado(id, estado);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public List<DAL.WSPrint.DETALLE_VTAS> detalleVtasGetByVta(int idVenta)
        {
            try
            {
                return DAL.WSPrint.DETALLE_VTAS.getByVta(idVenta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public DAL.WSPrint.EMPRESA empresaGetByPk(int ID)
        {
            try
            {
                return DAL.WSPrint.EMPRESA.getByPk(ID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public DAL.WSPrint.LOTE loteGetByPk(int ID)
        {
            try
            {
                return DAL.WSPrint.LOTE.getByPk(ID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public void loteUpdateEstado(DAL.WSPrint.LOTE obj)
        {
            try
            {
                DAL.WSPrint.LOTE.updateEstado(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public DAL.WSPrint.LOTE_FACTURA loteFacturaGetByPk(int ID)
        {
            try
            {
                return DAL.WSPrint.LOTE_FACTURA.getByPk(ID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public void loteFacturaUpdate(DAL.WSPrint.LOTE_FACTURA obj)
        {
            try
            {
                DAL.WSPrint.LOTE_FACTURA.update(obj);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public List<DAL.WSPrint.PAGOS_X_FACTURA> pagosFacturasRead(int idFactura)
        {
            try
            {
                return DAL.WSPrint.PAGOS_X_FACTURA.read(idFactura);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public List<DAL.WSPrint.TAGS_X_COMANDA> tagsComandaRead(int idFactura)
        {
            try
            {
                return DAL.WSPrint.TAGS_X_COMANDA.read(idFactura);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public DAL.WSPrint.VENTAS ventasGetByPk(int ID)
        {
            try
            {
                return DAL.WSPrint.VENTAS.getByPk(ID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public List<DAL.WSPrint.DESCUENTOS> readDescuento(int id_comanda)
        {
            try
            {
                return DAL.WSPrint.DESCUENTOS.readDescuento(id_comanda);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
