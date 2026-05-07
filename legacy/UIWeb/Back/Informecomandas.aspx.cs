
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using UIWeb.FE;

namespace UIWeb.Back
{
    public partial class Informecomandas : System.Web.UI.Page
    {


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["UserSimpleResto"]["usuario"].ToString() == null)
                Response.Redirect("../index.aspx");
            if ((Request.Cookies["UserSimpleResto"]["id_caja"] == null) || (Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_caja"]) == 0))
                Response.Redirect("../index.aspx");
            try
            {
                if (!IsPostBack)
                {
                    clean();
                    if (Request.QueryString["opcion"] != null)
                    {
                        string fecha_desde = Request.QueryString["fecha_desde"];
                        string fecha_hasta = Request.QueryString["fecha_hasta"];
                        string opcion = Request.QueryString["opcion"];
                        string id_planilla = Request.QueryString["id_planilla"];
                        fillGrilla(Convert.ToDateTime(fecha_desde),
                            Convert.ToDateTime(fecha_hasta), opcion, id_planilla);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            lblFecha.Text = DateTime.Now.ToString();
            lblUsuario.Text = Request.Cookies["UserSimpleResto"]["usuario"].ToString();
        }
        private void fillGrilla(DateTime fecha_desde, DateTime fecha_hasta, 
            string opcion, string id_planilla)
        {
            //DateTime fecha_desde, fecha_hasta;
            //fecha_desde = DateTime.Today;
            //fecha_hasta = DateTime.Today;
            txtFecha_desde_h.Text = string.Format("{0:dd/MM/yyyy HH:mm:ss}", fecha_desde);
            txtFecha_hasta_h.Text = string.Format("{0:dd/MM/yyyy HH:mm:ss}", fecha_hasta);
            try
            {
                Informe_comandas(fecha_desde, fecha_hasta, opcion, id_planilla);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void clean()
        {
            int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
            txtFecha_desde_h.Text = string.Empty;
            txtFecha_hasta_h.Text = DateTime.Now.ToString();
            lblCantReg.Text = "0";
            lblTotal.Text = " 0";
            lblTituloInforme.Text = "INFORME COMANDAS";
            txtFecha_desde_h.Focus();
        }

        protected void cmdConsulta_Click(object sender, EventArgs e)
        {
            DateTime fecha_desde, fecha_hasta;
            fecha_desde = Convert.ToDateTime(txtFecha_desde_h.Text);
            fecha_hasta = Convert.ToDateTime(txtFecha_hasta_h.Text);
            try
            {
                Informe_comandasXmlDateTime(fecha_desde, fecha_hasta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void Informe_comandas(DateTime fecha_desde, 
            DateTime fecha_hasta, string opcion, string id_planilla)
        {
            Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            StringReader xmlData;
            decimal total = 0;
            double total1 = 0;
            decimal cantidad, cantidad1 = 0;
            if (opcion == "0")
                xmlData = new StringReader(BLL.COMANDA.InformeComandasXml(fecha_desde, 
                    fecha_hasta, out resultado,
                    int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"])));
            else
                xmlData = new StringReader(BLL.COMANDA.InformeComandasXmlByIdPlanilla(
                    id_planilla, out resultado,
                    int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"])));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeComandas.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total1 = (double)nav.Evaluate("sum(descendant::Comanda/importe_total)");
            cantidad1 = nav.Select("/Comandas/Comanda").Count;
            cantidad = resultado.cantidad;
            total = resultado.importe;
            lblCantReg.Text = string.Format("{0:N}", cantidad);
            lblTotal.Text = string.Format("$ {0:N}", total);
            //lblCantReg.Text = string.Format("{0} {1}", cantidad, cantidad1);
            //lblTotal.Text = string.Format("{0}, {1}", total, total1);
            lblTituloInforme.Text = "INFORME COMANDAS, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
        }

        private void Informe_comandasXmlDateTime(DateTime fecha_desde, DateTime fecha_hasta)
        {
            Entity.Resultado resultado = new Entity.Resultado();
            XmlTextReader reader;
            StringReader xmlData;
            decimal total = 0;
            double total1 = 0;
            decimal cantidad, cantidad1 = 0;
            xmlData = new StringReader(BLL.COMANDA.InformeComandasXmlDateTime(fecha_desde, 
                fecha_hasta, out resultado,
                int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"])));
            reader = new XmlTextReader(xmlData);
            XPathDocument xpathDoc = new XPathDocument(reader);
            string xslPath = Server.MapPath("/xsl/") + "XSLInformeComandas.xsl";
            Xml1.XPathNavigator = xpathDoc.CreateNavigator();
            Xml1.TransformSource = xslPath;
            XPathNavigator nav = xpathDoc.CreateNavigator();
            total1 = (double)nav.Evaluate("sum(descendant::Comanda/importe_total)");
            cantidad1 = nav.Select("/Comandas/Comanda").Count;
            cantidad = resultado.cantidad;
            total = resultado.importe;
            lblCantReg.Text = string.Format("{0:N}", cantidad);
            lblTotal.Text = string.Format("$ {0:N}", total);
            //lblCantReg.Text = string.Format("{0} {1}", cantidad, cantidad1);
            //lblTotal.Text = string.Format("{0}, {1}", total, total1);
            lblTituloInforme.Text = "INFORME COMANDAS, Fechas " + txtFecha_desde_h.Text + " - " + txtFecha_hasta_h.Text;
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

        protected void btnAceptarND_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int tipoComp = 0;

                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.VENTAS fact = DAL.VENTAS.getByPk(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
                switch (fact.TIPO_COMPROBANTE)
                {
                    case 1:
                        tipoComp = 2;
                        break;
                    case 6:
                        tipoComp = 7;
                        break;
                    default:
                        break;
                }
                anulaAFIP(tipoComp, fact);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAceptarNC_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int tipoComp = 0;
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.VENTAS fact = DAL.VENTAS.getByPk(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
                switch (fact.TIPO_COMPROBANTE)
                {
                    case 1:
                        tipoComp = 3;
                        break;
                    case 6:
                        tipoComp = 8;
                        break;
                    default:
                        break;
                }
                anulaAFIP(tipoComp, fact);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAceptarAnularFactuera_ServerClick(object sender, EventArgs e)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            DAL.VENTAS fact = DAL.VENTAS.getByPk(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
            fe_a_b(6, int.Parse(hIdVenta.Value));
        }

        private void anulaAFIP(int tipoComp, DAL.VENTAS fact)
        {
            try
            {
                FE.CbteAsoc cbteAsoc = new FE.CbteAsoc();
                cbteAsoc.CbteFch = string.Format("{0}{1}{2}", fact.FECHA_VENTA.Year,
                    fact.FECHA_VENTA.Month.ToString().PadLeft(2, Convert.ToChar("0")),
                    fact.FECHA_VENTA.Day.ToString().PadLeft(2, Convert.ToChar("0")));
                cbteAsoc.Cuit = fact.CUIT_CLIENTE.ToString();
                cbteAsoc.Nro = fact.NRO_COMP;
                cbteAsoc.PtoVta = fact.PTO_VTA;
                cbteAsoc.Tipo = fact.TIPO_COMPROBANTE;

                int tipoDoc = 0;
                Int64 nroDoc = 0;
                switch (fact.TIPO_COMPROBANTE)
                {
                    case 1:
                        tipoDoc = 80;
                        nroDoc = fact.CUIT_CLIENTE;
                        break;
                    case 6:
                        tipoDoc = 99;
                        break;
                    default:
                        break;
                }

                AlicIva[] iva = new AlicIva[1];

                AlicIva alicuota = new AlicIva();
                alicuota.Id = 5;
                alicuota.BaseImp = Math.Round(Convert.ToDouble(fact.IMPORTE_TOTAL) / 1.21, 2);
                alicuota.Importe = Math.Round(Convert.ToDouble(fact.IMPORTE_TOTAL) - alicuota.BaseImp, 2);
                iva[0] = alicuota;

                FECAEResponse cae = FE_AFIP.NotaCredito_A_B(fact.PTO_VTA, 1, tipoDoc, nroDoc,
                    Convert.ToDouble(fact.IMPORTE_TOTAL),
                    iva, alicuota.BaseImp, tipoComp, cbteAsoc,
                    Server.MapPath("simplesoft.pfx"));


                if (cae != null)
                {
                    if (cae.FeDetResp[0].Resultado == "A")
                    {
                        DAL.VENTAS.setAnulaAfip(int.Parse(hIdVenta.Value), tipoComp, Int64.Parse(cae.FeDetResp[0].CAE),
                            cae.FeCabResp.PtoVta, cae.FeDetResp[0].CbteDesde, DateTime.Now,
                            Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));
                        //fillGrilla();
                    }
                    else
                    {
                        HtmlGenericControl ul = new HtmlGenericControl();
                        ul.TagName = "ul";
                        foreach (var item in cae.FeDetResp[0].Observaciones)
                        {
                            HtmlGenericControl li = new HtmlGenericControl();
                            li.TagName = "li";
                            li.InnerHtml = item.Msg;
                            ul.Controls.Add(li);
                        }
                        txtError.Controls.Add(ul);
                        divError.Visible = true;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void fe_a_b(int tipoComp, int idVta)
        {

            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            List<DAL.DETALLE_VTAS> lst = BLL.DETALLE_VTAS.getByVta(idVta, id_empresa, id_sucursal);
            int PtoVta = int.Parse(System.Configuration.ConfigurationManager.AppSettings["PtoVta"].ToString());
            double tot = Convert.ToDouble(lst.Sum(det => det.IMPORTE * det.CANTIDAD));

            AlicIva[] iva = new AlicIva[1];

            AlicIva alicuota = new AlicIva();
            alicuota.Id = 5;
            alicuota.BaseImp = Math.Round(tot / 1.21, 2);
            alicuota.Importe = Math.Round(tot - alicuota.BaseImp, 2);
            iva[0] = alicuota;
            FECAEResponse cae = null;
            switch (tipoComp)
            {
                //case 1:
                //  cae = FE_AFIP.AutorizaCAE_A_B(PtoVta, 1, 80, Int64.Parse(txtCuitCliente.Text), Math.Round(tot, 2), iva,
                //alicuota.BaseImp, tipoComp, Server.MapPath("certificado.pfx"));
                //break;
                case 6:
                    cae = FE_AFIP.AutorizaCAE_A_B(PtoVta, 1, 99, 0, Math.Round(tot, 2), iva, alicuota.BaseImp, tipoComp, Server.MapPath("certificado.pfx"));
                    break;
                default:
                    break;
            }
            if (cae != null)
            {
                if (cae.FeDetResp[0].Resultado == "A")
                {
                    int idFactura = Convert.ToInt32(int.Parse(hIdVenta.Value));
                    DAL.VENTAS.setAfip(idFactura, tipoComp, Int64.Parse(cae.FeDetResp[0].CAE), PtoVta, cae.FeDetResp[0].CbteDesde,
                        DateTime.Now, cae.FeCabResp.Cuit, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));
                    DAL.LOTE_FACTURA objLote = new DAL.LOTE_FACTURA();
                    objLote.ESTADO = 0;
                    objLote.FECHA_ENVIA = DateTime.Now;
                    objLote.ID_FACTURA = idVta;
                    objLote.USUARIO_ENVIA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                    objLote.PAGO = true;
                    int lote = BLL.LOTE_FACTURA.insert(objLote);
                    framePrint.Src = string.Format("http://simple1.ddns.net:8080/testPrint.aspx?op=factura&idLote={0}", lote);
                    Response.Redirect("MisFacturas.aspx");
                }
                else
                {
                    HtmlGenericControl ul = new HtmlGenericControl();
                    ul.TagName = "ul";
                    foreach (var item in cae.FeDetResp[0].Observaciones)
                    {
                        HtmlGenericControl li = new HtmlGenericControl();
                        li.TagName = "li";
                        li.InnerHtml = item.Msg;
                        ul.Controls.Add(li);
                    }
                    txtError.Controls.Add(ul);
                    divError.Visible = true;
                }
            }
        }

        protected void cmdSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }
    }
}