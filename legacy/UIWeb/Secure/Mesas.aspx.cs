using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft;
using Newtonsoft.Json;
using System.Drawing.Printing;
using BarControls;
using System.Transactions;
using System.IO;

using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using RestSharp;

namespace UIWeb.Secure
{
    public partial class Mesas : System.Web.UI.Page
    {
        decimal total = 0;
        bool controlLiberar = false;
        bool comanda = false;


        protected void Page_Load(object sender, EventArgs e)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            DAL.USUARIOS objUsu = BLL.USUARIOS.getByPk(int.Parse(Request.Cookies["UserSimpleResto"]["Id"].ToString()), id_empresa, id_sucursal);
            btnCerrarMesa.Visible = false;
            btnPrintTick.Visible = false;
            HtmlGenericControl mnuCamarero = this.Master.FindControl("mnuCamarero") as HtmlGenericControl;
            mnuCamarero.Visible = false;
            HtmlGenericControl mnuCompra = this.Master.FindControl("mnuCompra") as HtmlGenericControl;
            mnuCompra.Visible = false;

            if (Request.QueryString["id"] != null)
                hIdSalon.Value = Request.QueryString["id"].ToString();
            else
                hIdSalon.Value = "1";

            if (Request.QueryString["hIdPress"] != null)
            {
                hIdPress.Value = Request.QueryString["hIdPress"].ToString();
                if (hIdPress.Value == "1")
                {
                    tbMesa.Visible = true;
                    gvMesas.Visible = false;
                }
                else
                {
                    tbMesa.Visible = false;
                    gvMesas.Visible = true;
                }
            }
            else
            {
                hIdPress.Value = "2";
                tbMesa.Visible = false;
                gvMesas.Visible = true;
            }

            fillMesas();
            fillSalones();
            if (Request.QueryString["idVta"] != null)
            {
                hMesa.Value = Request.QueryString["Mesa"].ToString();
                fillCuenta(Convert.ToInt32(Request.QueryString["idVta"]));
            }
            if (Request.Params["__EVENTTARGET"] == "comanda")
            {
                fillCuenta(Convert.ToInt32(Request.Params["__EVENTARGUMENT"].ToString()));
            }
            if (Request.Params["__EVENTTARGET"] == "abreMesa")
            {
                hIdMesa.Value = Request.Params["__EVENTARGUMENT"].ToString();
                divAbrirMesa.Visible = true;

                //divMesas.Visible = false;
                divCuenta.Visible = false;
            }
            if (Request.Params["__EVENTTARGET"] == "cancelMesa")
            {
                divAbrirMesa.Visible = false;
                //divMesas.Visible = true;
                divCuenta.Visible = false;
            }



            if (Request.Params["__EVENTTARGET"] == "facturar")
            {
                if (objUsu.ROL == 3)
                    return;
                if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta(id_empresa, id_sucursal) == false)
                {
                    divError.Visible = true;
                    txtError.InnerText = "Para poder facturar debe haber una caja abierta";
                }
                else
                    Response.Redirect(string.Format("Facturacion_cobranza.aspx?id={0}", Request.Params["__EVENTARGUMENT"].ToString()));
            }

            if (!IsPostBack)
            {
                //LLENO COMBO SALONES
                List<DAL.SALONES> lstSalones = DAL.SALONES.read(id_empresa, id_sucursal);
                DDLSalon.DataValueField = "ID";
                DDLSalon.DataTextField = "NOMBRE";
                DDLSalon.DataSource = lstSalones;
                DDLSalon.DataBind();
                fillComboMesa(Convert.ToInt32(hIdSalon.Value), id_empresa, id_sucursal);
                uPanelCambioMesa.Update();
            }

            if (objUsu != null)
            {
                if (objUsu.ROL <= 2)
                {
                    divMesas.Attributes.Remove("class");
                    divMesas.Attributes.Add("class", "col-md-7");

                    divEsperaFactura.Attributes.Remove("class");
                    divEsperaFactura.Attributes.Add("class", "col-md-5");

                    gvEsperaFactura.DataSource = DAL.MESAS_CAJERO.getEsperaFactura();
                    gvEsperaFactura.DataBind();
                }
                else
                {
                    divMesas.Attributes.Remove("class");
                    divMesas.Attributes.Add("class", "col-md-12");
                }
            }
        }
        private void fillCuenta(int idVta)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            comanda = false;
            List<DAL.DETALLE_COMANDA> lst = BLL.DETALLE_COMANDA.getByVta(idVta, id_empresa, id_sucursal);
            gvCustomers.DataSource = lst;
            gvCustomers.DataBind();
            divAbrirMesa.Style.Add("display", "none");
            divMesas.Style.Add("display", "none");
            divEsperaFactura.Style.Add("display", "none");
            divCuenta.Style.Add("display", "block");
            lblNroMesa.InnerText = hMesa.Value;
            hIdVenta.Value = idVta.ToString();
        }
        private void fillSalones()
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                divSalones.Controls.Clear();
                List<DAL.SALONES> lst = BLL.SALONES.read(id_empresa, id_sucursal);
                int id = int.Parse(hIdSalon.Value);
                foreach (DAL.SALONES item in lst)
                {
                    if (item.ID == id)
                    {
                        divSalones.Controls.Add(new LiteralControl(
                            string.Format("<li class=\"active\"><a href=\"javascript:;\" >{0}&nbsp;</a>", item.NOMBRE)));

                    }
                    else
                    {
                        divSalones.Controls.Add(new LiteralControl(
                            string.Format("<li><a href=\"Mesas.aspx?id={0}&hIdPress={1}\">{2}</a></li>", item.ID, hIdPress.Value, item.NOMBRE)));
                    }
                }

                if (hIdPress.Value == "1")
                {
                    divSalones.Controls.Add(new LiteralControl(string.Format(
            "<li class=\"pull-right\"><a href=\"Mesas.aspx?id={0}&hIdPress={1}\"><span class=\"fa fa-bars\"></span></a>",
            hIdSalon.Value, 2)));
                    divSalones.Controls.Add(new LiteralControl(string.Format(
                                "<li class=\"pull-right\"><a style=\"margin-bottom: 5px;background-color:#3c8dbc;color:white;\" href=\"Mesas.aspx?id={0}&hIdPress={1}\"><span class=\"fa fa-th\"></span></a>",
                                hIdSalon.Value, 1)));
                }
                else
                {
                    divSalones.Controls.Add(new LiteralControl(string.Format(
                                "<li class=\"pull-right\"><a style=\"margin-bottom: 5px;background-color:#3c8dbc;color:white;\" href=\"Mesas.aspx?id={0}&hIdPress={1}\"><span class=\"fa fa-bars\"></span></a>",
                                hIdSalon.Value, 2)));
                    divSalones.Controls.Add(new LiteralControl(string.Format(
                                "<li class=\"pull-right\"><a href=\"Mesas.aspx?id={0}&hIdPress={1}\"><span class=\"fa fa-th\"></span></a>",
                                hIdSalon.Value, 1)));
                }
                //divSalones.Controls.Add(new LiteralControl("<li class=\"dropdown pull-right\">"));
                //divSalones.Controls.Add(new LiteralControl("<a class=\"dropdown-toggle\" data-toggle=\"dropdown\" href=\"javascript:;\" aria-expanded=\"true\"><span class=\"fa fa-bars\"></span></a>"));
                //divSalones.Controls.Add(new LiteralControl("<ul class=\"dropdown-menu\">"));
                //divSalones.Controls.Add(new LiteralControl(string.Format("<li role=\"presentation\"><a role=\"menuitem\" tabindex=\"-1\" href=\"javascript:;\" onclick='agregarSalon();'>Agregar Salon</a></li>")));
                //divSalones.Controls.Add(new LiteralControl(string.Format("<li role=\"presentation\"><a role=\"menuitem\" tabindex=\"-1\" href=\"javascript:;\">Salir</a></li>")));
                //divSalones.Controls.Add(new LiteralControl("</ul></li>"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fillMesas()
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            TableRow fila = new TableRow();
            TableCell celda = new TableCell();
            celda.Height = Unit.Pixel(80);
            celda.Width = Unit.Pixel(40);
            celda.BackColor = System.Drawing.Color.FromName("#e4e4e4");
            celda.BorderStyle = BorderStyle.None;
            List<DAL.MESAS> lst = BLL.MESAS.readActivas(int.Parse(hIdSalon.Value), id_empresa, id_sucursal);
            List<DAL.MESAS_CAJERO> lstMC = BLL.MESAS_CAJERO.read(int.Parse(hIdSalon.Value), id_empresa, id_sucursal);
            gvMesas.DataSource = lstMC;
            gvMesas.DataBind();


            tbMesa.Rows.Clear();
            tbMesa.Width = Unit.Percentage(100);
            //tbMesa.Height = Unit.Pixel(500);

            LinkButton lbtnEditar = new LinkButton();
            LinkButton lbtnEliminar = new LinkButton();
            celda.Style.Add("border", "none");
            for (int i = 0; i < 10; i++)
            {
                fila = new TableRow();
                tbMesa.Rows.Add(fila);
                for (int e = 0; e < 10; e++)
                {
                    celda = new TableCell();
                    //celda.Height = Unit.Pixel(40);
                    //celda.Width = Unit.Pixel(20);
                    //celda.BackColor = System.Drawing.Color.FromName("#e4e4e4");
                    int posicion = Convert.ToInt32((i.ToString() + e.ToString()));
                    celda.ID = posicion.ToString();
                    DAL.MESAS obj = lst.Find(pos => pos.POSICION == posicion);



                    if (obj != null)
                    {
                        HtmlGenericControl ocupada = new HtmlGenericControl();

                        //ocupada.ID = obj.ID_MESA.ToString();
                        ocupada.Style.Add("font-size", "20px;");
                        ocupada.Style.Add("text-align", "center");
                        ocupada.Style.Add("border-style", "solid");
                        ocupada.Style.Add("cursor", "pointer");
                        ocupada.Style.Add("box-shadow", "0px 0px 11px 9px rgba(0, 0, 0, 0.16)");
                        ocupada.Attributes.Add("onClick", string.Format("abreMesa('{0}','{1}','{2}','{3}')", obj.ID_MESA,
                            obj.NUMERO_MESA, obj.ESTADO, obj.ID_VTA));
                        switch (obj.FORMA)
                        {
                            case 0:
                                ocupada.Style.Add("width", "55px");
                                ocupada.Style.Add("height", "55px");
                                //ocupada.Style.Add("background-color", "#d4edda");
                                //ocupada.Style.Add("color", "#155724");

                                break;
                            case 1:
                                ocupada.Style.Add("width", "60px");
                                ocupada.Style.Add("height", "40px");
                                //ocupada.Style.Add("background-color", "#cce5ff");
                                //ocupada.Style.Add("color", "#004085");

                                break;

                            case 2:
                                ocupada.Style.Add("width", "55px");
                                ocupada.Style.Add("height", "55px");
                                ocupada.Style.Add("border-radius", "50%");
                                //ocupada.Style.Add("background-color", "#fff3cd");
                                //ocupada.Style.Add("color", "#856404");


                                break;
                            default:
                                break;
                        }
                        ocupada.InnerText = obj.NUMERO_MESA.ToString();
                        switch (obj.ESTADO)
                        {
                            case 0:
                                ocupada.Attributes.Add("class", "btn btn-success");
                                hEstado.Value = 0.ToString();
                                break;
                            case 1:
                                ocupada.Attributes.Add("class", "btn btn-danger");
                                hEstado.Value = 1.ToString();
                                break;
                            case 2:
                                ocupada.Attributes.Add("class", "btn btn-info");
                                hEstado.Value = 2.ToString();
                                break;
                            case 3:
                                ocupada.Attributes.Add("class", "btn btn-info");
                                hEstado.Value = 3.ToString();
                                break;
                            default:
                                break;
                        }

                        ocupada.Controls.Add(new LiteralControl("&nbsp;"));
                        celda.Controls.Add(ocupada);
                    }


                    fila.Cells.Add(celda);
                }
            }
        }

        protected void btnAceptar_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                DAL.MESAS objMesa = BLL.MESAS.getByPk(int.Parse(hIdMesa.Value));
                if (objMesa.ESTADO == 0)
                {
                    int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                    DAL.COMANDA obj = new DAL.COMANDA();
                    obj.USUARIO_APERTURA = id;
                    obj.CANT_PERSONAS = 0;
                    obj.ID_CLIENTE = Convert.ToInt32(DDLCliente.SelectedItem.Value);
                    obj.OBS = txtObs.Text;
                    obj.ESTADO = 1;
                    obj.FECHA_APERTURA = DateTime.Now;
                    obj.ID_MESA = obj.ID_MESA = int.Parse(hIdMesa.Value);
                    obj.ID_EMPRESA = id_empresa;
                    obj.ID_SUCURSAL = id_sucursal;
                    obj.ID = BLL.COMANDA.insert(obj);
                    Response.Redirect(string.Format("Camarero.aspx?idMesa={0}&idVenta={1}&prod=0&Mesa={2}", hIdMesa.Value,
                        obj.ID, hMesa.Value));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void Unnamed_ServerClick(object sender, EventArgs e)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            int cant = BLL.DETALLE_COMANDA.getByVta(Convert.ToInt32(hIdVenta.Value), id_empresa, id_sucursal).Count;

            Response.Redirect(string.Format("Camarero.aspx?idMesa={0}&idVenta={1}&prod={2}&Mesa={3}", hIdMesa.Value,
                hIdVenta.Value, cant, hMesa.Value));
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            gvCustomers.DataSource = null;
            gvCustomers.DataBind();
            divMesas.Style.Add("display", "block");
            divEsperaFactura.Style.Add("display", "block");
            divCuenta.Style.Add("display", "none");
            fillMesas();
            fillSalones();
        }

        protected void gvCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                if (e.CommandName == "eliminar")
                {
                    total = 0;
                    BLL.DETALLE_COMANDA.delete(Convert.ToInt32(e.CommandArgument), id_empresa, id_sucursal);
                    gvCustomers.DataSource = BLL.DETALLE_COMANDA.getByVta(Convert.ToInt32(hIdVenta.Value), id_empresa, id_sucursal);
                    gvCustomers.DataBind();
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        protected void gvCustomers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                string tags = string.Empty;
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DAL.DETALLE_COMANDA obj = (DAL.DETALLE_COMANDA)e.Row.DataItem;
                    List<DAL.TAGS_X_COMANDA> lst = BLL.TAGS_X_COMANDA.read(obj.ID, id_empresa, id_sucursal);
                    Label lblListaTags = (Label)e.Row.FindControl("lblListaTags");

                    LinkButton lbtnEliminar = (LinkButton)e.Row.FindControl("lbtnEliminar");
                    HtmlGenericControl btnImpreso = (HtmlGenericControl)e.Row.FindControl("btnImpreso");

                    HtmlAnchor btnEliminaComanda =
                        (HtmlAnchor)e.Row.FindControl("btnEliminaComanda");

                    foreach (var item in lst)
                    {
                        tags += string.Format("{0} - ", item.TAGS);
                    }
                    if (tags.Length > 0)
                    {
                        tags = tags.Substring(0, tags.Length - 2);
                    }
                    lblListaTags.Text = tags;
                    total += Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "PRECIO"));

                    switch (obj.ESTADO)
                    {
                        case 0:
                            lbtnEliminar.Visible = true;
                            btnImpreso.Visible = false;
                            comanda = true;
                            btnEliminaComanda.Visible = false;
                            break;
                        case 1:
                            lbtnEliminar.Visible = false;
                            btnImpreso.Visible = true;
                            btnImpreso.Style.Add("color", "#ea9a44");
                            controlLiberar = true;
                            btnEliminaComanda.Visible = true;
                            break;
                        case 2:
                            lbtnEliminar.Visible = false;
                            btnImpreso.Visible = true;
                            btnImpreso.Style.Add("color", "#00a65a");
                            controlLiberar = true;
                            btnEliminaComanda.Visible = true;
                            break;
                        default:
                            break;
                    }
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {
                    e.Row.Cells[0].Text = "Total : ";
                    e.Row.Cells[1].Text = total.ToString("c");
                    e.Row.Cells[1].HorizontalAlign = HorizontalAlign.Right;
                    e.Row.Font.Bold = true;
                }
                if (comanda)
                {
                    btnPrintTick.Visible = true;
                    btnCerrarMesa.Visible = false;

                }
                else
                {
                    btnPrintTick.Visible = false;
                    btnCerrarMesa.Visible = true;

                }
                if (controlLiberar)
                {
                    btnLiberar.Visible = false;
                }
                else
                {
                    btnLiberar.Visible = true;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        protected void btnPrintTicket_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                List<DAL.DETALLE_COMANDA> lst = BLL.DETALLE_COMANDA.getByVta(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
                int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                DAL.USUARIOS objUsu = BLL.USUARIOS.getByPk(id, id_empresa, id_sucursal);
                DAL.SALONES objSalon = BLL.SALONES.getByPk(int.Parse(hIdSalon.Value), id_empresa, id_sucursal);
                int lote = 0;

                string opcionImpresion = ConfigurationManager.AppSettings["IMPRESION"].ToString();


                using (TransactionScope scope = new TransactionScope())
                {


                    DAL.LOTE objLote = new DAL.LOTE();
                    objLote.ESTADO = 0;
                    objLote.FECHA_ENVIA = DateTime.Now;
                    objLote.ID_COMANDA = int.Parse(hIdVenta.Value);
                    objLote.USUARIO_ENVIA = id;
                    objLote.NOMBRE_SALON = objSalon.NOMBRE;
                    objLote.NRO_MESA = int.Parse(lblNroMesa.InnerText);
                    objLote.NOMBRE_USUARIO_ENVIA = objUsu.NOMBRE;
                    objLote.ID_SUCURSAL = id_sucursal;
                    objLote.ID_EMPRESA = id_empresa;
                    lote = DAL.LOTE.insert(objLote);

                    foreach (var item in lst)
                    {
                        if (item.ESTADO == 0)
                        {
                            DAL.DETALLE_COMANDA.updateEstado(item.ID, 1, objUsu.ID, lote);
                        }
                    }
                    //IMPREMIR COMANDA
                    //
                    scope.Complete();
                }

                switch (opcionImpresion)
                {
                    case "LOCAL":
                        Imprimir.print(lote, id, id_empresa, id_sucursal);
                        break;
                    case "WS":
                        string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
                        Response.Redirect(string.Format("{0}?op=comanda&idLote={1}",
                            wsprint, lote));
                        break;
                    case "ELECTRONICA":
                        break;
                    default:
                        break;
                }


                fillCuenta(int.Parse(hIdVenta.Value));
            }
            catch (Exception ex)
            {

                throw;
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
                    "{0}?op=comanda&idLote={1}",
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


        protected void btnCerrarMesa_Click(object sender, EventArgs e)
        {
            if (Request.Cookies["UserSimpleResto"]["Id"].ToString() == null)
                Response.Redirect("Mesas.aspx");
            //
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            //
            DAL.VENTAS objVenta = new DAL.VENTAS();
            DAL.COMANDA objComanda = BLL.COMANDA.getByPk(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
            List<DAL.DETALLE_COMANDA> lst = BLL.DETALLE_COMANDA.getByVta(objComanda.ID, id_empresa, id_sucursal);
            //
            objVenta.ID_CAMARERO = int.Parse(Request.Cookies["UserSimpleResto"]["Id"].ToString());
            objVenta.CANT_PERSONA = objComanda.CANT_PERSONAS;
            objVenta.ID_CLIENTE = objComanda.ID_CLIENTE;
            objVenta.FECHA_VENTA = DateTime.Now;
            objVenta.ID_TIPO_VTA = 1;
            objVenta.ID_COMANDA = objComanda.ID;
            objVenta.IMPORTE_TOTAL = lst.Sum(m => m.PRECIO);
            objVenta.ID_MESA = objComanda.ID_MESA;
            objVenta.ID_SUCURSAL = id_sucursal;
            objVenta.ID_EMPRESA = id_empresa;
            List<DAL.DETALLE_VTAS> lstVta = new List<DAL.DETALLE_VTAS>();
            foreach (var item in lst)
            {
                DAL.DETALLE_VTAS objDet = new DAL.DETALLE_VTAS();
                objDet.ID_PRODUCTO = item.ID_PRODUCTO;
                objDet.CANTIDAD = 1;
                objDet.IMPORTE = item.PRECIO;
                if (!lstVta.Exists(p => p.ID_PRODUCTO == item.ID_PRODUCTO))
                {
                    lstVta.Add(objDet);
                }
                else
                {
                    int id = lstVta.FindIndex(p => p.ID_PRODUCTO == item.ID_PRODUCTO);
                    lstVta[id].CANTIDAD = lstVta[id].CANTIDAD + 1;
                }
            }

            int idVta = BLL.VENTAS.nuevaVenta(objVenta, lstVta, id_empresa, id_sucursal);

            Response.Redirect("Mesas.aspx");
        }

        protected void gvMesas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DAL.MESAS_CAJERO obj = (DAL.MESAS_CAJERO)e.Row.DataItem;
                Label lblEstado = (Label)e.Row.FindControl("lblEstado");
                HtmlGenericControl divAccion = (HtmlGenericControl)e.Row.FindControl("divAccion");
                DAL.MESAS objM = BLL.MESAS.getByPk(obj.ID_MESA);


                switch (obj.ESTADO)
                {
                    case 0:
                        e.Row.BorderColor = System.Drawing.Color.FromName("#c3e6cb");
                        e.Row.Style.Add("border-collapse", "separate");
                        e.Row.Style.Add("border-spacing", "10px 5px");
                        e.Row.Style.Add("border-style", "solid");
                        e.Row.BackColor = System.Drawing.Color.FromName("#d4edda");
                        e.Row.ForeColor = System.Drawing.Color.FromName("#155724");
                        if (lblEstado != null)
                            lblEstado.Text = "LIBRE";

                        divAccion.InnerHtml = string.Format(
                            "<a onclick=abreMesa('{0}','{1}','{2}','{3}')><span style= \"cursor:hand;color:#155724; font-size:20px;\" class=\"fa fa-hand-o-right\"></span></a>", objM.ID_MESA,
                            objM.NUMERO_MESA, objM.ESTADO, objM.ID_VTA);
                        break;
                    case 1:
                        e.Row.BorderColor = System.Drawing.Color.FromName("#f5c6cb");
                        e.Row.Style.Add("border-collapse", "separate");
                        e.Row.Style.Add("border-spacing", "10px 5px");
                        e.Row.Style.Add("border-style", "solid");
                        e.Row.ForeColor = System.Drawing.Color.FromName("#721c24");
                        e.Row.BackColor = System.Drawing.Color.FromName("#f8d7da");
                        if (lblEstado != null)
                            lblEstado.Text = "OCUPADA";
                        divAccion.InnerHtml = string.Format(
                            "<a onclick=abreMesa('{0}','{1}','{2}','{3}')><span style= \"cursor:hand;color:#155724; font-size:20px;\" class=\"fa fa-hand-o-right\"></span></a>", objM.ID_MESA,
                            objM.NUMERO_MESA, objM.ESTADO, objM.ID_VTA);
                        break;
                    case 2:
                        e.Row.BorderColor = System.Drawing.Color.FromName("#b8daff");
                        e.Row.Style.Add("border-collapse", "separate");
                        e.Row.Style.Add("border-spacing", "10px 5px");
                        e.Row.Style.Add("border-style", "solid");
                        e.Row.ForeColor = System.Drawing.Color.FromName("#004085");
                        e.Row.BackColor = System.Drawing.Color.FromName("#cce5ff");
                        if (lblEstado != null)
                            lblEstado.Text = "ESPERA FACTURACION";
                        divAccion.InnerHtml = string.Format(
                            "<a onclick=abreMesa('{0}','{1}','{2}','{3}')><span style= \"cursor:hand;color:#155724; font-size:20px;\" class=\"fa fa-hand-o-right\"></span></a>", objM.ID_MESA,
                            objM.NUMERO_MESA, objM.ESTADO, objM.ID_VTA);
                        break;
                    case 3:
                        e.Row.BorderColor = System.Drawing.Color.FromName("#b8daff");
                        e.Row.Style.Add("border-collapse", "separate");
                        e.Row.Style.Add("border-spacing", "10px 5px");
                        e.Row.Style.Add("border-style", "solid");
                        e.Row.ForeColor = System.Drawing.Color.FromName("#004085");
                        e.Row.BackColor = System.Drawing.Color.FromName("#cce5ff");
                        if (lblEstado != null)
                            lblEstado.Text = "ESPERA FACTURACION";
                        divAccion.InnerHtml = string.Format(
                            "<a onclick=abreMesa('{0}','{1}','{2}','{3}')><span style= \"cursor:hand;color:#155724; font-size:20px;\" class=\"fa fa-hand-o-right\"></span></a>", objM.ID_MESA,
                            objM.NUMERO_MESA, objM.ESTADO, objM.ID_VTA);
                        break;
                    default:
                        break;
                }
            }
        }

        protected void btnLiberar_Click(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
                int id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);

                DAL.COMANDA objComanda = BLL.COMANDA.getByPk(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
                DAL.COMANDA.delete(objComanda.ID, objComanda.ID_MESA, id_empresa, id_sucursal);
                gvCustomers.DataSource = null;
                gvCustomers.DataBind();
                divMesas.Style.Add("display", "block");
                divCuenta.Style.Add("display", "none");
                fillMesas();
                fillSalones();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void btnCancelaComanda_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.USUARIOS obj = BLL.USUARIOS.valida(txtUsuNC.Text, txtClaveNC.Text, id_empresa, id_sucursal);
                //AFIP.demo();
                //resultado = (txtUser.Text.ToUpper() == "MANUEL") ? true : false;
                if (obj == null)
                {
                    divError.Visible = true;
                    txtError.InnerHtml = "Usuario o clave invalido";
                }
                else
                {
                    if (obj.ROL <= 2)
                    {
                        DAL.DETALLE_COMANDA objItem = DAL.DETALLE_COMANDA.getByPk(
                            int.Parse(hIdDetalleComanda.Value), id_empresa, id_sucursal);
                        int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                        DAL.SALONES objSalon = BLL.SALONES.getByPk(int.Parse(hIdSalon.Value), id_empresa, id_sucursal);
                        int lote = 0;
                        using (TransactionScope scope = new TransactionScope())
                        {
                            DAL.LOTE objLote = new DAL.LOTE();
                            objLote.ESTADO = 0;
                            objLote.FECHA_ENVIA = DateTime.Now;
                            objLote.ID_COMANDA = int.Parse(hIdVenta.Value);
                            objLote.USUARIO_ENVIA = id;
                            objLote.NOMBRE_SALON = objSalon.NOMBRE;
                            objLote.NRO_MESA = int.Parse(lblNroMesa.InnerText);
                            objLote.NOMBRE_USUARIO_ENVIA = obj.NOMBRE;
                            objLote.ID_SUCURSAL = id_sucursal;
                            objLote.ID_EMPRESA = id_empresa;
                            lote = DAL.LOTE.insert(objLote);

                            DAL.DETALLE_COMANDA.updateEstadoAnula(objItem.ID, 1, obj.ID, lote, id_empresa, id_sucursal);

                            scope.Complete();
                        }
                        //IMPRIME CANCELACION DE COMANDA
                        string opcionImpresion = ConfigurationManager.AppSettings["IMPRESION"].ToString();

                        switch (opcionImpresion)
                        {
                            case "LOCAL":
                                Imprimir.print(lote, id, id_empresa, id_sucursal);
                                break;
                            case "WS":
                                string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
                                Response.Redirect(string.Format("{0}?op=comanda&idLote={1}",
                                    wsprint, lote));
                                break;
                            default:
                                break;
                        }

                        fillCuenta(int.Parse(hIdVenta.Value));
                    }
                    else
                    {
                        divError.Visible = true;
                        txtError.InnerHtml = "Usuario no autorizado a cancelar comandas";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void DDLSalon_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                fillComboMesa(Convert.ToInt32(DDLSalon.SelectedItem.Value), id_empresa, id_sucursal);
                uPanelCambioMesa.Update();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fillComboMesa(int idSalon, int id_empresa, int id_sucursal)
        {
            try
            {
                List<DAL.MESAS> lst = DAL.MESAS.readLibre(idSalon, id_empresa, id_sucursal);
                DDLMesa.DataValueField = "ID_MESA";
                DDLMesa.DataTextField = "NUMERO_MESA";
                DDLMesa.DataSource = lst;
                DDLMesa.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnCambioMesa_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.USUARIOS obj = BLL.USUARIOS.valida(txtUsuCambioMesa.Text, txtPassCambioMesa.Text, id_empresa, id_sucursal);
                //AFIP.demo();
                //resultado = (txtUser.Text.ToUpper() == "MANUEL") ? true : false;
                if (obj == null)
                {
                    divError.Visible = true;
                    txtError.InnerHtml = "Usuario o clave invalido";
                }
                else
                {
                    if (obj.ROL <= 2)
                    {
                        DAL.COMANDA objComanda = BLL.COMANDA.getByPk(int.Parse(hIdVenta.Value), id_empresa, id_sucursal);
                        DAL.MESAS.cambioMesa(objComanda.ID, objComanda.ID_MESA, Convert.ToInt32(DDLMesa.SelectedItem.Value),
                            id_empresa, id_sucursal);
                        Response.Redirect("Mesas.aspx");
                    }
                    else
                    {
                        divError.Visible = true;
                        txtError.InnerHtml = "Usuario no autorizado a cancelar comandas";
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}