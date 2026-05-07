using BarControls;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Factura : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    //printFactura(int.Parse(Request.QueryString["id"].ToString()));
                    drawFactura(int.Parse(Request.QueryString["id"].ToString()));
                }
            }
        }
        private void drawFactura(int id)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                VENTAS objFactura = VENTAS.getByPk(id, id_empresa, id_sucursal);
                List<DETALLE_VTAS> lstDetalle = DETALLE_VTAS.getByVta(objFactura.ID_VENTA, id_empresa, id_sucursal);
                List<PAGOS_X_FACTURA> lstPagos = PAGOS_X_FACTURA.read(id, id_empresa, id_sucursal);

                DAL.TIPOS_COMPROBANTES tipo = null;
                if (objFactura.TIPO_COMPROBANTE != 0)
                    tipo = DAL.TIPOS_COMPROBANTES.getByPk(objFactura.TIPO_COMPROBANTE);
                else
                    tipo = DAL.TIPOS_COMPROBANTES.getByPk(5000);
                EMPRESA objEmpresa = EMPRESA.getByPk(1, id_empresa, id_sucursal);

                if (tipo.COD != 5000)
                {
                    lblTipoComp.InnerHtml = tipo.DESCRIPCION.Substring(tipo.DESCRIPCION.Length - 1);
                    lblCodTipoComp.InnerHtml = string.Format("Cod.: {0}",
                        tipo.COD.ToString().PadLeft(3, Convert.ToChar("0")));
                    lblFact.InnerHtml = "ORGINAL";
                    string strCadena = Utils.Utils.ArmoCBarra(objEmpresa.CUIT, objFactura.TIPO_COMPROBANTE, objFactura.PTO_VTA, objFactura.CAE, objFactura.FECHA_FACTURA_AFIP);
                    lblCodBarra.InnerHtml = strCadena;
                    lblDescCodBarra.InnerHtml = strCadena;
                }
                else
                {
                    lblTipoComp.InnerHtml = tipo.DESCRIPCION.Substring(tipo.DESCRIPCION.Length - 1);
                    lblCodTipoComp.InnerHtml = "-";
                    lblFact.InnerHtml = tipo.DESCRIPCION;
                }

                lblEmpresa.InnerHtml = objEmpresa.NOMBRE_FANTASIA;
                lblRazonSocial.InnerHtml = string.Format("Razon Social: {0}", objEmpresa.RAZON_SOCIAL);
                lblFechaComp.InnerHtml = string.Format("Fecha: {0}",
                    objFactura.FECHA_FACTURA_AFIP.ToShortDateString());
                lblNroComp.InnerHtml = string.Format("Nro.: {0}-{1}",
                    objFactura.PTO_VTA.ToString().PadLeft(4, Convert.ToChar("0")),
                    objFactura.NRO_COMP.ToString().PadLeft(8, Convert.ToChar("0")));

                lblCuitEmpresa.InnerHtml = string.Format("C.U.I:T.: {0}", objEmpresa.CUIT);
                lblDirEmpresa.InnerHtml = string.Format("Domicilio Comercial: {0}", objEmpresa.DIRECCION);
                lblIngBrutosEmpresa.InnerHtml = string.Format("Ing. Brutos: {0}", objEmpresa.ING_BRUTOS);
                lblLocalidadEmpresa.InnerHtml = string.Format("{0} - {1}", objEmpresa.LOCALIDAD,
                    objEmpresa.PROVINCIA);
                lblInicioAct.InnerHtml = string.Format("Inicio de Actividades: {0}",
                    objEmpresa.INICIO_ACTIVIDADES.ToShortDateString());
                if (objFactura.TIPO_COMPROBANTE != 1)
                {
                    lblCondIvaCliente.InnerHtml = "Condicion IVA: Consumidor Final";
                    lblCuitCliente.InnerHtml = string.Format("C.U.I.T.: {0}", "-");
                    lblDireccionCliente.InnerHtml = "Domicilio: -";
                    lblNombreCliente.InnerHtml = "Apellido y Nombre / Razon Social: Consumidor Final";
                }

                gvDetalle.DataSource = lstDetalle;
                gvDetalle.DataBind();

                decimal total = lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD); 
                decimal iva = total * 21 / 100;
                decimal subTotal = total - iva;
                lblSubtotal.InnerHtml = subTotal.ToString();
                lblIVA.InnerHtml = iva.ToString();
                lblTotal.InnerHtml = total.ToString();

                if (objFactura.CAE != 0)
                {
                    divAfip.Visible = true;
                    lblCAE.InnerHtml = string.Format("CAE Nro.: {0}", objFactura.CAE.ToString());
                    lblVencCAE.InnerHtml = string.Format("Fecha Venc. CAE: {0}",
                        objFactura.FECHA_FACTURA_AFIP.ToShortDateString());
                }
                else
                {
                    divAfip.Visible = false;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void printFactura(int id)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                VENTAS objFactura = VENTAS.getByPk(id, id_empresa, id_sucursal);
                List<DETALLE_VTAS> lstDetalle = DETALLE_VTAS.getByVta(objFactura.ID_VENTA, id_empresa, id_sucursal);
                List<PAGOS_X_FACTURA> lstPagos = PAGOS_X_FACTURA.read(id, id_empresa, id_sucursal);

                Ticket ticket = new Ticket();
                EMPRESA objEmpresa = EMPRESA.getByPk(1, id_empresa, id_sucursal);
                DAL.TIPOS_COMPROBANTES tipo = DAL.TIPOS_COMPROBANTES.getByPk(objFactura.TIPO_COMPROBANTE);


                ticket.AddTipoCompLine(tipo.DESCRIPCION);
                ticket.AddCodTipoCompLine(string.Format("Cod.: {0}",
                    tipo.COD.ToString().PadLeft(3,Convert.ToChar("0"))));
                ticket.AddHeaderLine(objEmpresa.RAZON_SOCIAL);
                ticket.AddHeaderLine("");
                ticket.AddHeaderLine(string.Format("C.U.I.T. Nro.: {0}", objEmpresa.CUIT));
                ticket.AddHeaderLine(string.Format("Ing. Brutos: {0}", objEmpresa.ING_BRUTOS));
                ticket.AddHeaderLine(string.Format("Inicio de Actividades: {0}",
                    objEmpresa.INICIO_ACTIVIDADES.ToShortDateString()));
                ticket.AddHeaderLine(string.Format("IVA {0}", objEmpresa.CONDICION_IVA));
                ticket.AddSubHeaderLine("");
                ticket.AddSubHeaderLine(string.Format("Fecha: {0}", objFactura.FECHA_FACTURA_AFIP.ToShortDateString()));
                ticket.AddSubHeaderLine(string.Format("Hora: {0}", objFactura.FECHA_FACTURA_AFIP.ToShortTimeString()));
                ticket.AddSubHeaderLine(string.Format("Nro T:{0}-{1}",
                    objFactura.PTO_VTA.ToString().PadLeft(4, Convert.ToChar("0")),
                    objFactura.NRO_COMP.ToString().PadLeft(8, Convert.ToChar("0"))));
                ticket.AddSubHeaderLine("A CONSUMIDOR FINAL");

                ticket.AddItem("Cant.", "Item", "Importe");
                ticket.AddItem("", "", "");
                foreach (var item in lstDetalle)
                {
                    ticket.AddItem(item.CANTIDAD.ToString(), item.NOMBRE_PRODUCTO,
                        string.Format("{0:c}", item.IMPORTE));
                }
                ticket.AddTotal("TOTAL: ", string.Format("{0:c}",
                    lstDetalle.Sum(d => d.IMPORTE * d.CANTIDAD)));
                ticket.AddTotal("", "");
                ticket.AddTotal("CAE:", objFactura.CAE.ToString());
                ticket.AddTotal("VTO. CAE:", objFactura.FECHA_FACTURA_AFIP.ToShortDateString());
                //if (objFactura.TIPO_COMPROBANTE == 5000)
                //{
                //    foreach (var item in lstPagos)
                //    {
                //        ticket.AddTotal(item.NOMBRE, string.Format("{0:c}", item.MONTO));
                //    }
                //}
                ticket.PrintTicket("Microsoft Print to PDF");

            }
            catch (Exception ex)
            {

            }
        }

        protected void gvDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DAL.DETALLE_VTAS obj = (DAL.DETALLE_VTAS)e.Row.DataItem;
                    HtmlGenericControl lblSubTotal = (HtmlGenericControl)e.Row.FindControl("lblSubTotal");
                    lblSubTotal.InnerHtml = (obj.CANTIDAD * obj.IMPORTE).ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}