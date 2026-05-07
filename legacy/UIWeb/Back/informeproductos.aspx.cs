using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;

namespace UIWeb.Back
{
    public partial class informeproductos : System.Web.UI.Page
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
            lblFecha.Text = DateTime.Now.ToString("mm/dd/yyyy HH:mm:ss");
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
            ddCategoria.SelectedIndex = -1;
            lblCantReg.Text = "0";
            lblTotal.Text = " 0";
            txtFecha_desde_h.Focus();
        }

        protected void CargarCombos()
        {
            //ddTurno.DataTextField = "descripcion";
            //ddTurno.DataValueField = "id_turno";
            //ddTurno.DataSource = BLL.PLANILLA_CAJA.ListTurnos(0);
            //ddTurno.DataBind();
            //
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);

            ddCategoria.DataTextField = "descripcion";
            ddCategoria.DataValueField = "id_cate_producto";
            ddCategoria.DataSource = BLL.CATEGORIA_PRODUCTOS.read(id_empresa, id_sucursal);                
            ddCategoria.DataBind();
            //
            ddCamarero.DataTextField = "USUARIO";
            ddCamarero.DataValueField = "ID";
            ddCamarero.DataSource = BLL.USUARIOS.read(id_empresa, id_sucursal);            
            ddCamarero.DataBind();

        }
        protected void ddCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(ddCategoria.SelectedValue);
            //if (id > 0)
            //{
            ddProducto.Items.Clear();
            ddProducto.DataTextField = "nombre";
            ddProducto.DataValueField = "id";
            ListItem item = new ListItem();
            item.Text = "Seleccionar Producto/Articulo";
            item.Value = "0";
            ddProducto.Items.Add(item);
            ddProducto.DataSource = BLL.PRODUCTOS.getByCate(id);
            ddProducto.DataBind();
            //}
            //else
            //{

            //}
        }
        //
        protected void cmdConsulta_Click(object sender, EventArgs e)
        {
            //int id_turno = 0;
            int id_camarero = 0;
            int id_cate_producto = 0;
            int id_producto = 0;
            string switch_on = "0";
            DateTime fecha_desde, fecha_hasta;
            //id_turno = Convert.ToInt32(ddTurno.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddTurno.SelectedValue);
            id_camarero = (Convert.ToInt32(ddCamarero.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddCamarero.SelectedValue));
            id_cate_producto = (Convert.ToInt32(ddCategoria.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddCategoria.SelectedValue));
            id_producto = (Convert.ToInt32(ddProducto.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddProducto.SelectedValue));
            fecha_desde = Convert.ToDateTime(txtFecha_desde_h.Text);
            fecha_hasta = Convert.ToDateTime(txtFecha_hasta_h.Text);
            hFecha_desde.Value = Convert.ToString(fecha_desde);
            hFecha_hasta.Value = Convert.ToString(fecha_hasta);
            decimal totalmasvendido = 0;
            int id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
            int id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
            try
            {
                if (id_cate_producto > 0)
                    switch_on = "1";
                if (id_camarero > 0)
                    switch_on = "2";
                //if (id_producto > 0)
                //    switch_on = "3";
                if (id_cate_producto > 0 && id_producto > 0)
                    switch_on = "3";
                switch (switch_on)
                {
                    case "1":
                        InformeCategoria(fecha_desde, fecha_hasta, id_cate_producto, id_empresa, id_sucursal);
                        break;
                    case "2":
                        InformeCamarero(fecha_desde, fecha_hasta, id_camarero, id_empresa, id_sucursal);
                        break;
                    case "3":
                        InformeCategoriaYProducto(fecha_desde, fecha_hasta, id_cate_producto, id_producto, id_empresa, id_sucursal);
                        break;
                    default:
                        InformeProducto(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
                        break;
                }
                //
                List<Entity.Producto> lst = DAL.Informes.GetProductosMasVendidos(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
                totalmasvendido = lst.Sum(s => s.total);
                gvResumeProducto.DataSource = lst;
                gvResumeProducto.DataBind();
                if (lst.Count > 0)
                {
                    gvResumeProducto.UseAccessibleHeader = true;
                    gvResumeProducto.HeaderRow.TableSection = TableRowSection.TableHeader;
                    lblTotalMasVendido.Text = string.Format("Total $ {0:N}", totalmasvendido);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void InformeProducto(DateTime fecha_desde, DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            try
            {
                Entity.Resultado resultado = new Entity.Resultado();
                XmlTextReader reader;
                Double total = 0;
                Double cantidad = 0;
                StringReader xmlData = new StringReader(BLL.Informes.InformeProducto(fecha_desde, fecha_hasta, id_empresa, id_sucursal));
                reader = new XmlTextReader(xmlData);
                XPathDocument xpathDoc = new XPathDocument(reader);
                string xslPath = Server.MapPath("/xsl/") + "XSLInformeProductos.xsl";
                Xml1.XPathNavigator = xpathDoc.CreateNavigator();
                Xml1.TransformSource = xslPath;
                XPathNavigator nav = xpathDoc.CreateNavigator();
                total = (double)nav.Evaluate("sum(/Productos/Producto/total)");
                cantidad = nav.Select("/Productos/Producto").Count;
                lblCantReg.Text = cantidad.ToString();
                //string.Format("{0:c}"
                lblTotal.Text = string.Format("$ {0:N}", total);
                lblTituloInforme.Text = "VENTAS PRODUCTOS, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
            }
            catch (Exception e)
            {
                throw new ApplicationException("InformeProducto", e);
            }
        }
        private void InformeCategoriaYProducto(DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto, int id_producto, int id_empresa, int id_sucursal)
        {
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeCategoriaYProducto(fecha_desde, fecha_hasta, id_cate_producto, id_producto, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeProductos.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Productos/Producto/total)");
            cantidad = nav.Select("/Productos/Producto").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "VENTAS PRODUCTOS, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }
        private void InformeCamarero(DateTime fecha_desde, DateTime fecha_hasta, int id_camarero, int id_empresa, int id_sucursal)
        {
            Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeCamarero(fecha_desde, fecha_hasta, id_camarero, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeProductos.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Productos/Producto/total)");
            cantidad = nav.Select("/Productos/Producto").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "VENTAS PRODUCTOS x CAMARERO, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }
        private void InformeCategoria(DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto, int id_empresa, int id_sucursal)
        {
            //Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            Double total = 0;
            Double cantidad = 0;
            StringReader xmlData = new StringReader(BLL.Informes.InformeCategoria(fecha_desde, fecha_hasta, id_cate_producto, id_empresa, id_sucursal));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeProductos.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total = (double)nav.Evaluate("sum(/Productos/Producto/total)");
            cantidad = nav.Select("/Productos/Producto").Count;
            lblCantReg.Text = cantidad.ToString();
            //string.Format("{0:c}"
            lblTotal.Text = string.Format("$ {0:N}", total);
            lblTituloInforme.Text = "VENTAS PRODUCTOS x CATEGORIA, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }
        protected void cmdExportar_Click(object sender, EventArgs e)
        {
            //int id_turno = 0;
            int id_camarero = 0;
            int id_cate_producto = 0;
            int id_producto = 0;
            string switch_on = "0";
            DateTime fecha_desde, fecha_hasta;
            //id_turno = Convert.ToInt32(ddTurno.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddTurno.SelectedValue);
            id_camarero = (Convert.ToInt32(ddCamarero.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddCamarero.SelectedValue));
            id_cate_producto = (Convert.ToInt32(ddCategoria.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddCategoria.SelectedValue));
            id_producto = (Convert.ToInt32(ddProducto.SelectedValue) == 0 ? 0 : Convert.ToInt32(ddProducto.SelectedValue));

            fecha_desde = Convert.ToDateTime(txtFecha_desde_h.Text);
            fecha_hasta = Convert.ToDateTime(txtFecha_hasta_h.Text);

            int id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
            int id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
            try
            {
                //if (id_cate_producto > 0)
                //    switch_on = "1";
                //if (id_camarero > 0)
                //    switch_on = "2";
                if (id_cate_producto > 0 && id_producto > 0)
                    switch_on = "3";
                switch (switch_on)
                {
                    case "3":
                        InformeCategoriaYProductoExcel(fecha_desde, fecha_hasta, id_cate_producto, id_producto, id_empresa, id_sucursal);
                        break;
                    default:
                        InformeProductoExcel(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
                        break;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void InformeCategoriaYProductoExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_cate_producto, int id_producto, int id_empresa, int id_sucursal)
        {
            GridView dbGrid = new GridView();
            try
            {
                dbGrid.DataSource = BLL.Informes.InformeCategoriaYProductoExcel(fecha_desde, fecha_hasta, id_cate_producto, id_producto, id_empresa, id_sucursal);
                dbGrid.DataBind();
                DescargarDocumentoExcel("InformeCategoriaYProductoExcel.xls", dbGrid);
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
        private void InformeProductoExcel(DateTime fecha_desde, DateTime fecha_hasta, int id_empresa, int id_sucursal)
        {
            GridView dbGrid = new GridView();
            DataSet dsExcel = new DataSet();
            try
            {
                dbGrid.DataSource = BLL.Informes.InformeProductoExcel(fecha_desde, fecha_hasta, id_empresa, id_sucursal);
                dbGrid.DataBind();
                DescargarDocumentoExcel("InformeProducto.xls", dbGrid);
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
        protected void cmdSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");


        }

        [WebMethod]
        public static List<object> GetChartDataProductoMasVendidos(string fdesde, string fhasta, int id_empresa, int id_sucursal)
        {

            if (string.IsNullOrEmpty(fdesde))
            {
                fdesde = DateTime.Now.ToString();
                fhasta = DateTime.Now.ToString();
            }
            List<Entity.Producto> lst = BLL.Informes.GetProductosMasVendidos(Convert.ToDateTime(fdesde), Convert.ToDateTime(fhasta), id_empresa, id_sucursal);
            List<object> chartData = new List<object>();
            decimal total = lst.Sum(d => d.total);
            int i = 0;
            foreach (var item in lst)
            {
                i++;
                chartData.Add(new object[] { item.producto, item.cantidad });
                if (i == 10)
                    break;
            }

            return chartData;
        }

    }
}
