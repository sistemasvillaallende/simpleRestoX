using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace UIWeb.Back
{
    public partial class ventas : System.Web.UI.Page
    {
        #region Declaracion de Variables y Objetos
        Entity.Resultado eResultado = new Entity.Resultado();
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                clean();
                CargarCombos();
            }
            lblFecha.Text = DateTime.Now.ToString();
            lblUsuario.Text = Request.Cookies["UserSimpleResto"]["usuario"].ToString();
        }

        private void clean()
        {
            txtFecha_desde_h.Text = string.Empty;
            txtFecha_hasta_h.Text = DateTime.Now.ToString();
            TimeSpan hora;
            DateTime h;
            h = DateTime.Now;
            hora = new TimeSpan(0, 0, 0);
            //txtHora_desde.Text = hora.ToString();
            hora = new TimeSpan(h.Hour, h.Minute, 0);
            //txtHora_hasta.Text = hora.ToString();
            ddCamarero.SelectedIndex = -1;
            ddTurno.SelectedIndex = -1;
            ddTiposTicket.SelectedIndex = -1;
            lblCantReg.Text = "0";
            lblTotal.Text = " 0";
            txtFecha_desde_h.Focus();
        }

        protected void CargarCombos()
        {
            ddTurno.DataTextField = "descripcion";
            ddTurno.DataValueField = "id_turno";
            ddTurno.DataSource = BLL.PLANILLA_CAJA.ListTurnos(0);
            ddTurno.DataBind();
            //
            ddCamarero.DataTextField = "USUARIO";
            ddCamarero.DataValueField = "ID";
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            ddCamarero.DataSource = BLL.USUARIOS.read(id_empresa, id_sucursal);
            ddCamarero.DataBind();

            ListItem item = new ListItem();
            item.Text = "Ticket Electronico";
            item.Value = "1";
            ddTiposTicket.Items.Add(item);
            item = new ListItem();
            item.Text = "Ticket Manual";
            item.Value = "2";
            ddTiposTicket.Items.Add(item);
        }

        protected void cmdConsulta_Click(object sender, EventArgs e)
        {
            int id_turno = 0;
            int id_camarero = 0;
            int id_tipo_ticket = 0;
            string switch_on = "0";
            DateTime fecha_desde, fecha_hasta;
            id_turno = Convert.ToInt32(ddTurno.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddTurno.SelectedValue);
            id_camarero = (Convert.ToInt32(ddCamarero.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddCamarero.SelectedValue));
            id_tipo_ticket = (Convert.ToInt32(ddTiposTicket.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddTiposTicket.SelectedValue));
            fecha_desde = Convert.ToDateTime(txtFecha_desde_h.Text);
            fecha_hasta = Convert.ToDateTime(txtFecha_hasta_h.Text);
            int id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
            int id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);

            try
            {
                if (id_turno > 0 && id_camarero > 0)
                    switch_on = "1";
                if (id_turno > 0)
                    switch_on = "2";
                if (id_camarero > 0)
                    switch_on = "3";
                switch (switch_on)
                {
                    case "1":
                        InformeTurnoCamarero(fecha_desde, fecha_hasta, id_turno, id_camarero, id_empresa, id_sucursal);
                        break;
                    case "2":
                        InformeTurno(fecha_desde, fecha_hasta, id_tipo_ticket, id_turno, id_empresa, id_sucursal);
                        break;
                    case "3":
                        InformeCamarero(fecha_desde, fecha_hasta, id_camarero, id_empresa, id_sucursal);
                        break;
                    default:
                        InformeVentas(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
                        break;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void InformeVentas(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeVentas(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            DataSet ds = new DataSet("miDataSet");
            ds.ReadXml(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeVentas.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Ventas/Venta/importe_total)");
            cantidad = nav.Select("/Ventas/Venta").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "INFORME, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
            //double total = myList.Sum(item => item.Amount);
        }
        private void InformeTurno(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_turno,
            int id_empresa, int id_sucursal)
        {
            //Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeVentasTurno(fecha_desde, fecha_hasta, id_tipo_ticket, id_turno, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeVentas.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Ventas/Venta/importe_total)");
            cantidad = nav.Select("/Ventas/Venta").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "Por Turno, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }
        private void InformeCamarero(DateTime fecha_desde, DateTime fecha_hasta, int id_camarero, int id_empresa, int id_sucursal)
        {
            Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeVentasCamarero(fecha_desde, fecha_hasta, id_camarero, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeVentas.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Ventas/Venta/importe_total)");
            cantidad = nav.Select("/Ventas/Venta").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "Por Camarero, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }
        private void InformeTurnoCamarero(DateTime fecha_desde, DateTime fecha_hasta, int id_turno, int id_camarero, int id_empresa, int id_sucursal)
        {
            //Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeVentasTurnoCamarero(fecha_desde, fecha_hasta, id_turno, id_camarero, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeVentas.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Ventas/Venta/importe_total)");
            cantidad = nav.Select("/Ventas/Venta").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "Por Turno y Camarero, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }
        protected void cmdExportar_Click(object sender, EventArgs e)
        {
            int id_turno = 0;
            int id_camarero = 0;
            int id_tipo_ticket = 0;
            
            string switch_on = "0";
            DateTime fecha_desde, fecha_hasta;
            id_turno = Convert.ToInt32(ddTurno.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddTurno.SelectedValue);
            id_camarero = (Convert.ToInt32(ddCamarero.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddCamarero.SelectedValue));
            id_tipo_ticket = (Convert.ToInt32(ddTiposTicket.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddTiposTicket.SelectedValue));
            int id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
            int id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
            fecha_desde = Convert.ToDateTime(txtFecha_desde_h.Text);
            fecha_hasta = Convert.ToDateTime(txtFecha_hasta_h.Text);
            try
            {
                if (id_turno > 0 && id_camarero > 0)
                    switch_on = "1";
                if (id_turno > 0)
                    switch_on = "2";
                if (id_camarero > 0)
                    switch_on = "3";
                switch (switch_on)
                {
                    case "2":
                        InformeVentasTurnoExcel(fecha_desde, fecha_hasta, id_tipo_ticket, id_turno, id_empresa, id_sucursal);
                        break;
                    default:
                        InformeVentasTiposTicketExcel(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
                        break;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void InformeVentasTiposTicketExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_empresa, int id_sucursal)
        {
            GridView dbGrid = new GridView();
            try
            {
                dbGrid.DataSource = BLL.Informes.InformeVentasTiposTicketExcel(fecha_desde, fecha_hasta, id_tipo_ticket, id_empresa, id_sucursal);
                dbGrid.DataBind();
                DescargarDocumentoExcel("InformeVentas_x_TiposTicket.xls", dbGrid);
            }

            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                dbGrid = null;
            }
        }
        protected DataTable GetXMLData(XmlDocument xmldoc)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("fecha", typeof(string));
            dt.Columns.Add("turno", typeof(string));
            dt.Columns.Add("cajero", typeof(string));
            dt.Columns.Add("numero_mesa", typeof(string));
            dt.Columns.Add("id_venta", typeof(string));
            dt.Columns.Add("nro_factura", typeof(string));
            dt.Columns.Add("numero_mesa", typeof(string));
            dt.Columns.Add("importe_total", typeof(string));
            //XmlDocument xmldoc = new XmlDocument();
            //xmldoc.Load(Server.MapPath("SampleXML.xml"));
            XmlNodeList nodeList = xmldoc.SelectNodes("/Ventas/Venta");
            foreach (XmlNode node in nodeList)
            {
                DataRow dtrow = dt.NewRow();
                dtrow["fecha"] = node["fecha"].InnerText;
                dtrow["turno"] = node["turno"].InnerText;
                dtrow["cajero"] = node["cajero"].InnerText;
                dtrow["numero_mesa"] = node["numero_mesa"].InnerText;
                dt.Rows.Add(dtrow);
            }
            return dt;
        }
        private void InformeVentasTurnoExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_tipo_ticket, int id_turno, int id_empresa, int id_sucursal)
        {
            GridView dbGrid = new GridView();
            try
            {
                dbGrid.DataSource = BLL.Informes.InformeVentasTurnoExcel(fecha_desde, fecha_hasta, id_tipo_ticket, id_turno, id_empresa, id_sucursal);
                dbGrid.DataBind();
                DescargarDocumentoExcel("InformeVentas_x_turno.xls", dbGrid);
            }

            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                dbGrid = null;
            }
        }
        private void DescargarDocumentoExcel(string nameReport, GridView wControl)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            System.IO.StringWriter sw = new System.IO.StringWriter(sb);
            System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

            Page page = new Page();
            HtmlForm form = new HtmlForm();

            wControl.EnableViewState = false;

            // Deshabilitar la validación de eventos, sólo asp.net 2
            page.EnableEventValidation = false;

            // Realiza las inicializaciones de la instancia de la clase Page que requieran los diseñadores RAD.
            page.DesignerInitialize();

            page.Controls.Add(form);
            form.Controls.Add(wControl);

            page.RenderControl(htw);

            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + nameReport);

            Response.ContentEncoding = System.Text.Encoding.Default;
            Response.Charset = "UTF-8";

            Response.Write(sb.ToString());
            Response.End();

        }
        //
        protected void lbtnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }

        protected void cmdSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }
        //
    }
}

//private void Movimientos(string fecha_desde, string fecha_hasta)
//{
//    XmlTextReader reader;
//    StringReader xmlData = new StringReader(BLL.VENTAS.Movimientos(fecha_desde, fecha_hasta));
//    reader = new XmlTextReader(xmlData);
//    XPathDocument xpathDoc = new XPathDocument(reader);
//    string xslPath = Server.MapPath("/xsl/") + "XSLVentas.xsl";
//    Xml1.XPathNavigator = xpathDoc.CreateNavigator();
//    Xml1.TransformSource = xslPath;
//    eResultado = BLL.VENTAS.MontosCalculados(fecha_desde, fecha_hasta);
//    lblCantReg.Text = eResultado.resultado_1.ToString();
//    lblTotal.Text = eResultado.resultado_2.ToString();
//}


//XmlNamespaceManager manager = new XmlNamespaceManager(nav.NameTable);
//XPathNodeIterator nodes = nav.Select("/Ventas/Venta/importe_total", manager);
//            // Move to the first node bk:price node
//            if (nodes.MoveNext())
//            {
//                //now nodes.Current points to the first selected node
//                XPathNavigator nodesNavigator = nodes.Current;
////select all the descendants of the current price node
//XPathNodeIterator nodesText = nodesNavigator.SelectDescendants(XPathNodeType.Text, false);
//                while (nodesText.MoveNext())
//                {
//                    Console.WriteLine(nodesText.Current.Value);
//                    //total = total + Convert.ToDecimal(nodesText.Current.Value);
//                    //cantidad = cantidad + 1;
//                }
//            }
//            foreach (DataTable tabla in ds.Tables)
//            {
//                Console.WriteLine("La tabla " + tabla.TableName + " Tiene los siguientes campos");
//                foreach (DataRow row in tabla.Rows)
//                {
//                    Console.Write("nombre: " + row["importe_total"].ToString());
//                    Console.Write("email: " + row["turno"].ToString());
//                }
//            }
