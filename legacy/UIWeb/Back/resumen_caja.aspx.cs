using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;

namespace UIWeb.Back
{
    public partial class resumen_caja : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["idPlanilla"] == null)
                hidPlanilla.Value = "0";
            else
                hidPlanilla.Value = Request.QueryString["idPlanilla"].ToString();

            if (!Page.IsPostBack)
            {
                cleanPantalla();
                PresentarDatos(Convert.ToInt32(hidPlanilla.Value));
            }
        }
        private void cleanPantalla()
        {
            TimeSpan hora;
            DateTime h;
            h = DateTime.Now;
            hora = new TimeSpan(0, 0, 0);
            //txtHora_desde.Text = hora.ToString();
            hora = new TimeSpan(h.Hour, h.Minute, 0);
            //txtHora_hasta.Text = hora.ToString();
        }
        private void PresentarDatos(int id_planilla)
        {
            //Presentar Datos
            decimal subtotal_1 = 0;
            decimal subtotal_2 = 0;
            decimal total = 0;
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            DAL.PLANILLA_CAJA oPC = BLL.PLANILLA_CAJA.getByPk(id_planilla, id_empresa, id_sucursal);//            
            lblNro_planilla.InnerHtml = string.Format("Planilla Nº : <strong> {0:00000} </strong>", oPC.ID_PLANILLA);
            lblFecha_impresion.InnerHtml = string.Format("Fecha Impresion : <strong> {0} </strong>", DateTime.Now.ToString());
            lblFecha_apertura.InnerHtml = string.Format("Fecha Apertura: <strong>{0} {1} </strong>",
                oPC.FECHA_PLANILLA.ToShortDateString(), oPC.HORA_APERTURA);
            lblFecha_cierre.InnerHtml = string.Format("Fecha Cierre: <strong>{0} {1} </strong>",
                oPC.FECHA_CIERRE.ToShortDateString(), oPC.HORA_CIERRE);
            lblDesTurno.InnerHtml = string.Format("Turno : <strong> {0} </strong>", oPC.TURNO);
            lblOperador.InnerHtml = string.Format("Usuario : <strong> {0} </strong>",
                Request.Cookies["UserSimpleResto"]["usuario"].ToString());
            //
            LblMontoFijo.Text = oPC.MONTO_FIJO.ToString();
            LblEfectivo.Text = string.Format("$ {0:N}", oPC.EFECTIVO.ToString());
            LblTDebito.Text = string.Format("$ {0:N}", oPC.DEBITOS.ToString());
            LblTCredito.Text = string.Format("$ {0:N}", oPC.CREDITOS.ToString());
            subtotal_1 = oPC.MONTO_FIJO + oPC.EFECTIVO + oPC.DEBITOS + oPC.CREDITOS;
            LblSubTotal.Text = string.Format("$ {0:N}", subtotal_1);
            //Menos
            //Egresos
            lblEgresos.Text = string.Format("{0:N}", 0);
            //Extracciones que x ahora no este total lo usamos
            lblExtracciones.Text = string.Format("{0:N}", 0);
            subtotal_2 = oPC.EGRESOS;
            //2º SubTotal
            lblSubTotal1.Text = string.Format("$ {0:N}", subtotal_2);
            //Total
            total = subtotal_1 - subtotal_2;
            lblTotal.Text = string.Format("$ {0:N}", total);
            //
            MovimientosTarjetas(id_planilla);
        }
        private void MovimientosTarjetas(int id_planilla)
        {
            Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.PLANILLA_CAJA.MovimientosCaja(id_planilla));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLMovimientoCaja.xsl";
            XmlTiposdePagos.XPathNavigator = xpathDoc.CreateNavigator();
            XmlTiposdePagos.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(descendant::Movimiento/monto)");
            cantidad = (double)nav.Evaluate("sum(/Movimientos/Movimiento/cantidad)");
            H1Cantidad.InnerHtml = string.Format("Cantidad Mov. : <strong> {0:N} </strong>", cantidad);
            H2Total.InnerHtml = string.Format("Total : <strong> $ {0:N} </strong> ", total);
        }

        protected void lnkVolver_Click(object sender, EventArgs e)
        {

        }
    }
}
