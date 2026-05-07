
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using UIWeb.FE;

namespace UIWeb.Back
{
    public partial class MisFacturas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["idPlanilla"] == null)
                    {
                        //fillGrilla();
                        divConsulta.Visible = true;
                        txtFecha_desde_h.Focus();
                    }
                    else
                        fillGrilla(Convert.ToInt32(Request.QueryString["idPlanilla"]));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void cmdConsulta_Click(object sender, EventArgs e)
        {
            DateTime fecha_desde, fecha_hasta;
            fecha_desde = Convert.ToDateTime(txtFecha_desde_h.Text);
            fecha_hasta = Convert.ToDateTime(txtFecha_hasta_h.Text);
            try
            {
                fillGrilla(fecha_desde, fecha_hasta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void fillGrilla(DateTime fecha_desde, DateTime fecha_hasta)
        {
            gvFacturas.DataSource = DAL.Facturas_venta_grilla.read(fecha_desde, fecha_hasta);
            gvFacturas.DataBind();
            if (gvFacturas.Rows.Count > 0)
            {
                gvFacturas.UseAccessibleHeader = true;
                gvFacturas.HeaderRow.TableSection = TableRowSection.TableHeader;
            }

            int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            DAL.USUARIOS objUsu = BLL.USUARIOS.getByPk(id, id_empresa, id_sucursal);
            if (objUsu != null)
            {
                txtUsuarioAnula.Text = objUsu.USUARIO;
                txtUsuarioND.Text = objUsu.USUARIO;
                txtUsuNC.Text = objUsu.USUARIO;
            }
        }
        private void fillGrilla(int idPlanilla)
        {
            gvFacturas.DataSource = DAL.Facturas_venta_grilla.read(idPlanilla);
            gvFacturas.DataBind();

            int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            DAL.USUARIOS objUsu = BLL.USUARIOS.getByPk(id, id_empresa, id_sucursal);
            if (objUsu != null)
            {
                txtUsuarioAnula.Text = objUsu.USUARIO;
                txtUsuarioND.Text = objUsu.USUARIO;
                txtUsuNC.Text = objUsu.USUARIO;
            }
        }
        protected void gvFacturas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DAL.Facturas_venta_grilla obj = (DAL.Facturas_venta_grilla)e.Row.DataItem;
                    HtmlGenericControl mnuGrilla = (HtmlGenericControl)e.Row.FindControl("mnuGrilla");
                    if (obj.CAE > 0)
                    {
                        Image imgAfip = (Image)e.Row.FindControl("imgAfip");
                        imgAfip.ImageUrl = "../App_Themes/IMG/afip_logo.png";

                        HtmlGenericControl liVer = new HtmlGenericControl();
                        liVer.TagName = "li";
                        HtmlAnchor btnVer = new HtmlAnchor();
                        btnVer.HRef = string.Format("Factura.aspx?id={0}", obj.ID_VENTA);
                        btnVer.InnerHtml = "<span class=\"fa fa-search\"> Ver</span>";
                        liVer.Controls.Add(btnVer);

                        mnuGrilla.Controls.Add(liVer);
                        if (obj.CAE_ANULA == 0)
                        {
                            HtmlGenericControl liNC = new HtmlGenericControl();
                            liNC.TagName = "li";
                            HtmlAnchor btnNC = new HtmlAnchor();
                            btnNC.Attributes.Add("data-toggle", "modal");
                            btnNC.Attributes.Add("data-target", "#modalNC");
                            btnNC.Attributes.Add("data-id", obj.ID_VENTA.ToString());
                            btnNC.Attributes.Add("data-ptovta", obj.PTO_VTA.ToString());
                            btnNC.Attributes.Add("data-nrocbt", obj.NRO_COMP.ToString());
                            btnNC.HRef = "#";
                            btnNC.InnerHtml = "<span class=\"fa fa-remove\"> Nota de Credito</span>";
                            liNC.Controls.Add(btnNC);

                            HtmlGenericControl liND = new HtmlGenericControl();
                            liND.TagName = "li";
                            HtmlAnchor btnND = new HtmlAnchor();
                            btnND.Attributes.Add("data-toggle", "modal");
                            btnND.Attributes.Add("data-target", "#modalND");
                            btnND.Attributes.Add("data-id", obj.ID_VENTA.ToString());
                            btnND.Attributes.Add("data-ptovta", obj.PTO_VTA.ToString());
                            btnND.Attributes.Add("data-nrocbt", obj.NRO_COMP.ToString());
                            btnND.HRef = "#";
                            btnND.InnerHtml = "<span class=\"fa fa-remove\"> Nota de Debito</span>";
                            liND.Controls.Add(btnND);

                            mnuGrilla.Controls.Add(liNC);
                            mnuGrilla.Controls.Add(liND);
                        }
                        else
                        {
                            e.Row.BackColor = System.Drawing.Color.FromName("#f5c6cb");
                            e.Row.ForeColor = System.Drawing.Color.FromName("#721c24");
                        }
                    }
                    else
                    {
                        HtmlGenericControl liVer = new HtmlGenericControl();
                        liVer.TagName = "li";
                        HtmlAnchor btnVer = new HtmlAnchor();
                        btnVer.HRef = string.Format("Factura.aspx?id={0}", obj.ID_VENTA);
                        btnVer.InnerHtml = "<span class=\"fa fa-search\"> Ver</span>";
                        liVer.Controls.Add(btnVer);

                        HtmlGenericControl liAnula = new HtmlGenericControl();
                        liAnula.TagName = "li";
                        HtmlAnchor btnAnula = new HtmlAnchor();
                        btnAnula.Attributes.Add("data-toggle", "modal");
                        btnAnula.Attributes.Add("data-target", "#modalAnula");
                        btnAnula.Attributes.Add("data-id", obj.ID_VENTA.ToString());
                        btnAnula.HRef = "#";
                        btnAnula.InnerHtml = "<span class=\"fa fa-remove\">Facturar AFIP</span>";
                        liAnula.Controls.Add(btnAnula);

                        mnuGrilla.Controls.Add(liVer);
                        mnuGrilla.Controls.Add(liAnula);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void gvFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                FE.CbteAsoc cbteAsoc = new FE.CbteAsoc();

            }
            catch (Exception ex)
            {

                throw;
            }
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
            List<DAL.DETALLE_VTAS> lst = BLL.DETALLE_VTAS.getByVta(idVta,  id_empresa, id_sucursal);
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
                //            case 1:
                //                cae = FE_AFIP.AutorizaCAE_A_B(PtoVta, 1, 80, Int64.Parse(txtCuitCliente.Text), Math.Round(tot, 2), iva,
                //alicuota.BaseImp, tipoComp, Server.MapPath("certificado.pfx"));
                //                break;
                case 6:
                    cae = FE_AFIP.AutorizaCAE_A_B(PtoVta, 1, 99, 0, Math.Round(tot, 2), iva, 
                        alicuota.BaseImp, tipoComp, Server.MapPath("certificado.pfx"));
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

                    //IMPRIME FACTURA
                    string opcionImpresion = ConfigurationManager.AppSettings["IMPRESION"].ToString();

                    switch (opcionImpresion)
                    {
                        case "LOCAL":
                            Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), id_empresa, id_sucursal);
                            break;
                        case "WS":
                            print(lote);
                            break;
                        default:
                            break;
                    }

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
        static readonly HttpClient client = new HttpClient();
        static async Task print(int lote)
        {
            // Call asynchronous network methods in a try/catch block to handle exceptions.
            try
            {
                string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
                HttpResponseMessage response = await client.GetAsync(string.Format(
                    "{0}?op=factura&idLote={0}",
                    wsprint, lote));

                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine("\nException Caught!");
                Console.WriteLine("Message :{0} ", e.Message);
            }
        }

        protected void cmdSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }
    }
}