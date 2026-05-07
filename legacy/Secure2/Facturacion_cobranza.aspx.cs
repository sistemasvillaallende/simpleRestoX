
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using UIWeb.FE;


namespace UIWeb.Secure
{
    public partial class Facturacion_cobranza : System.Web.UI.Page
        //, System.Web.UI.ICallbackEventHandler
    {

        [WebMethod]
        public static string addItemDescuento(int idProd, int idVenta, decimal descuento, int idUsuario)
        {
            //DAL.DETALLE_COMANDA obj = new DAL.DETALLE_COMANDA();
            //obj.FECHA_AGREGA = DateTime.Now;
            //obj.ID_COMANDA = idVenta;
            //obj.ID_PRODUCTO = idProd;
            //obj.USUARIO_AGREGA = idUsuario;
            //DAL.PRODUCTOS objProd = DAL.PRODUCTOS.getByPk(idProd);
            //obj.PRECIO = objProd.PRECIO;
            //DAL.DETALLE_COMANDA.insert(obj);


            DAL.VENTAS objVenta = new DAL.VENTAS();
            DAL.COMANDA objComanda = BLL.COMANDA.getByPk(int.Parse(hIdVenta.Value));

            List<DAL.DETALLE_COMANDA> lst = BLL.DETALLE_COMANDA.getByVta(objComanda.ID);

            objVenta.ID_CAMARERO = int.Parse(Request.Cookies["UserSimpleResto"]["Id"].ToString());
            objVenta.CANT_PERSONA = objComanda.CANT_PERSONAS;
            objVenta.ID_CLIENTE = objComanda.ID_CLIENTE;
            objVenta.FECHA_VENTA = DateTime.Now;
            objVenta.ID_TIPO_VTA = 1;
            objVenta.ID_COMANDA = objComanda.ID;
            objVenta.IMPORTE_TOTAL = lst.Sum(m => m.PRECIO);
            objVenta.ID_MESA = objComanda.ID_MESA;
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
            int idVta = BLL.VENTAS.nuevaVenta(objVenta, lstVta);

            Response.Redirect("Mesas.aspx");
















            int cant = BLL.DETALLE_COMANDA.getByVta(idVenta).Count;
            return cant.ToString();

            //DAL.VENTAS objVenta = BLL.VENTAS.getByPk(idProd));
            



        }
        //[WebMethod]
        //public static string addItemTagComanda(int idProd, int idVenta, int cantidad, int idUsuario,
        //    List<Tags> tags, string obs)
        //{
        //    //List<Tags> lstTag = JsonConvert.DeserializeObject<List<Tags>>(tags);
        //    DAL.DETALLE_COMANDA obj = new DAL.DETALLE_COMANDA();
        //    obj.FECHA_AGREGA = DateTime.Now;
        //    obj.ID_COMANDA = idVenta;
        //    obj.ID_PRODUCTO = idProd;
        //    obj.USUARIO_AGREGA = idUsuario;
        //    obj.OBS = obs;
        //    DAL.PRODUCTOS objProd = DAL.PRODUCTOS.getByPk(idProd);
        //    obj.PRECIO = objProd.PRECIO;
        //    List<DAL.TAGS_X_COMANDA> lst = new List<DAL.TAGS_X_COMANDA>();
        //    DAL.TAGS_X_COMANDA objT = new DAL.TAGS_X_COMANDA();
        //    foreach (var item in tags)
        //    {
        //        objT = new DAL.TAGS_X_COMANDA();
        //        objT.ID_TAG = int.Parse(item.id);
        //        lst.Add(objT);
        //    }
        //    for (int i = 0; i < cantidad; i++)
        //    {
        //        BLL.DETALLE_COMANDA.insert(obj, lst);
        //    }

        //    int cant = BLL.DETALLE_COMANDA.getByVta(idVenta).Count;
        //    return cant.ToString();

        //}

        //#region Miembros de ICallbackEventHandler

        //private string resCallBack = "";

        //string ICallbackEventHandler.GetCallbackResult()
        //{
        //    return resCallBack;
        //}

        //void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
        //{
        //    int idProd = int.Parse(eventArgument);
        //    //List<DAL.TAGS_PRODUCTOS> lst = BLL.TAGS_PRODUCTOS.getByProducto(idProd);
        //    StringBuilder html = new StringBuilder();
        //    html.AppendLine(string.Format("<span id=spanProducto style=\"display:none;\">{0}</span><br/>", idProd));
        //    html.AppendLine("<ul class=\"list-inline\" id=\"disponibles\">");
        //    //foreach (var item in lst)
        //    //{
        //    //    html.AppendLine(string.Format(
        //    //        "<li ID={0}> <span id={0} style=\"padding: 10px;cursor: pointer;\" onclick ='add_li(this)' class=\"label bg-primary\">{1}</span></li>",
        //    //        item.ID, item.TAG));
        //    //}
        //    //html.AppendLine("</ul>");

        //    html.AppendLine("<div class=\"row\" style=\"margin-top: 10px;\">");
        //    html.AppendLine("<div class=\"col-md-12\">");
        //    html.AppendLine("<div class=\"form-group\">");
        //    html.AppendLine("<label>Otros</label>");
        //    html.AppendLine("<textarea class=\"form-control\" id=\"txtObs\"></textarea>");
        //    html.AppendLine("</div>");
        //    html.AppendLine("</div>");
        //    html.AppendLine("</div>");

        //    html.AppendLine("<ul id=\"lista\" class=\"list-inline nameList\"></ul>");
        //    //hIdProd.Value = idProd.ToString();

        //    resCallBack = html.ToString();
        //}

        //#endregion

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                btnCancelar.Visible = true;
                btnFacturar.Visible = false;
                //CAMBIAR POR NUEVOS BOTONES DE FE
                btnFacturaA.Visible = false;
                btnFacturaB.Visible = false;
                btnSave.Visible = false;


                if (Request.QueryString["id"] == null)
                    Response.Redirect("Mesas.aspx");
                hId.Value = Request.QueryString["id"].ToString();
                DAL.VENTAS objVenta = BLL.VENTAS.getByPk(int.Parse(hId.Value));
                if (objVenta.PAGADO)
                    btnFacturar.Visible = false;

                lblMesaCerrar.InnerHtml = string.Format("CERRAR MESA: {0}", objVenta.NUMERO_MESA);
                hIdMesa.Value = objVenta.ID_MESA.ToString();
                hIdComanda.Value = objVenta.ID_COMANDA.ToString();
                //DAL.TB_FACTURA_VENTA obj = BLL.TB_FACTURA_VENTA.getByPk(
                //    Convert.ToInt32(hId.Value));
                List<DAL.DETALLE_VTAS> lstComanda = BLL.DETALLE_VTAS.getByVta(int.Parse(hId.Value));
                //txtNroFactu.InnerText = lstComanda.Sum(m => m.IMPORTE + m.CANTIDAD).ToString();
                DAL.TB_PAGOS_X_FACTURA objPago =
                    DAL.TB_PAGOS_X_FACTURA.getByPk(Convert.ToInt32(hId.Value));
                //txtFecha.Text = DateTime.Now.ToShortDateString();
                //txtNroFactu.InnerText = obj.ID.ToString();

                txtMontoFactu.InnerText = objPago.PENDIENTE.ToString();
                txtVuelto.InnerText = 0.ToString();
                txtMontoVal.Text = objPago.PENDIENTE.ToString();
                txtSaldo.InnerText = 0.ToString();
                fillMediosPago();
                fillPlanesPago(Convert.ToInt32(DDLMediosPAgo.Items[0].Value));
                gvDetalleVenta.DataSource = BLL.DETALLE_VTAS.getByVta(int.Parse(hId.Value));
                gvDetalleVenta.DataBind();

                if (lstComanda.Sum(c => c.IMPORTE) == 0)
                {
                    btnFacturar.Visible = true;
                }
            }
        }
        private List<DAL.DETALLE_VTAS> leerGrillaComanda()
        {
            decimal tot = 0;
            List<DAL.DETALLE_VTAS> lst = new List<DAL.DETALLE_VTAS>();
            for (int i = 0; i < gvDetalleVenta.Rows.Count; i++)
            {
                GridViewRow row = gvDetalleVenta.Rows[i];
                DAL.DETALLE_VTAS obj = new DAL.DETALLE_VTAS();
                obj.CANTIDAD = Convert.ToInt32(gvDetalleVenta.DataKeys[i].Values["CANTIDAD"]);
                obj.ID_PRODUCTO = Convert.ToInt32(gvDetalleVenta.DataKeys[i].Values["ID_PRODUCTO"]);
                obj.ID_VENTA = Convert.ToInt32(gvDetalleVenta.DataKeys[i].Values["ID_VENTA"]);
                obj.IMPORTE = Convert.ToDecimal(gvDetalleVenta.DataKeys[i].Values["IMPORTE"]);
                obj.NOMBRE_PRODUCTO = gvDetalleVenta.DataKeys[i].Values["NOMBRE_PRODUCTO"].ToString();
                lst.Add(obj);
            }
            //txtTot.Text = tot.ToString();
            return lst;
        }
        private List<DAL.PAGOS_X_FACTURA> leerGrilla()
        {
            decimal tot = 0;
            List<DAL.PAGOS_X_FACTURA> lst = new List<DAL.PAGOS_X_FACTURA>();
            for (int i = 0; i < gvValores.Rows.Count; i++)
            {
                GridViewRow row = gvValores.Rows[i];
                DAL.PAGOS_X_FACTURA obj = new DAL.PAGOS_X_FACTURA();
                obj.MEDIO_PAGO = gvValores.DataKeys[i].Values["MEDIO_PAGO"].ToString();
                obj.PLAN_PAGO = gvValores.DataKeys[i].Values["PLAN_PAGO"].ToString();
                obj.ID_PLAN_PAGO = Convert.ToInt32(gvValores.DataKeys[i].Values["ID_PLAN_PAGO"].ToString());
                obj.MONTO = Convert.ToDecimal(gvValores.DataKeys[i].Values["MONTO"]);
                lst.Add(obj);
            }
            //txtTot.Text = tot.ToString();
            return lst;
        }
        private void fillGrilla(List<DAL.PAGOS_X_FACTURA> lst)
        {
            gvValores.DataSource = lst;
            gvValores.DataBind();
        }
        private void fillMediosPago()
        {
            DDLMediosPAgo.DataValueField = "ID";
            DDLMediosPAgo.DataTextField = "NOMBRE";
            DDLMediosPAgo.DataSource = BLL.TB_MEDIOS_PAGO.read();
            DDLMediosPAgo.DataBind();
        }
        protected void gvValores_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void gvValores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "eliminar")
            {
                List<DAL.PAGOS_X_FACTURA> lst = leerGrilla();
                lst.RemoveAt(Convert.ToInt32(e.CommandArgument));
                fillGrilla(lst);
                lbtnAddValor.Visible = true;


                //CAMBIAR POR NUEVOS BOTONES DE FE
                btnCancelar.Visible = true;
                btnFacturar.Visible = false;

                if ((acumulado() - Convert.ToDecimal(txtMontoFactu.InnerText)) >= 0)
                    txtVuelto.InnerText = (montoEfectivo() - Convert.ToDecimal(txtMontoFactu.InnerText)).ToString();
                else
                    txtVuelto.InnerText = 0.ToString();

                txtMontoVal.Text = (Convert.ToDecimal(txtMontoFactu.InnerText) - acumulado()).ToString();
                txtSaldo.InnerText = acumulado().ToString();
                txtMontoVal.Focus();
                DDLMediosPAgo.SelectedIndex = 0;
                DDLMediosPAgo_SelectedIndexChanged(null, null);
            }
        }
        private void fillPlanesPago(int idTarjeta)
        {
            DDLCuotas.DataValueField = "ID";
            DDLCuotas.DataTextField = "DESCRIPCION";
            DDLCuotas.DataSource = BLL.TB_PLANES_PAGO.read(idTarjeta);
            DDLCuotas.DataBind();
        }
        protected void DDLMediosPAgo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(DDLMediosPAgo.SelectedItem.Value);
            DAL.TB_MEDIOS_PAGO obj = BLL.TB_MEDIOS_PAGO.getByPk(id);
            if (obj.CUPON)
                txtNroCupon.Enabled = true;
            else
                txtNroCupon.Enabled = false;
            fillPlanesPago(id);
        }
        private decimal acumulado()
        {
            try
            {
                return leerGrilla().Sum(p => p.MONTO);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private decimal montoEfectivo()
        {
            decimal monto = 0;
            foreach (var item in leerGrilla())
            {
                if (item.ID_PLAN_PAGO == 1)
                {
                    monto += item.MONTO;
                }
            }

            return monto;
        }
        protected void lbtnAddValor_Click(object sender, EventArgs e)
        {
            try
            {
                divError.Visible = false;
                //TOTAL DE LA FACTURA
                decimal montoFacturado = Convert.ToDecimal(txtMontoFactu.InnerText);
                //MONTO A PAGAR CON EL MEDIO DE PAGO
                decimal montoValor = Convert.ToDecimal(txtMontoVal.Text);

                decimal saldo = 0;
                decimal acumulado_ = 0;
                if (montoValor == 0)
                    return;
                if (montoValor > montoFacturado)
                {
                    divError.Visible = true;
                    txtError.InnerText = "El monto ingresado supera el saldo a pagar";
                    acumulado_ = acumulado();
                    saldo = montoFacturado - acumulado_;

                    if (saldo >= 0)
                    {
                        txtMontoVal.Text = saldo.ToString();
                        txtSaldo.InnerText = acumulado_.ToString();
                    }
                    else
                    {
                        txtMontoVal.Text = 0.ToString();
                        txtSaldo.InnerText = acumulado_.ToString();
                    }
                    if ((acumulado() - montoFacturado) > 0)
                    {
                        decimal diferencia = acumulado() - montoFacturado;
                        if (montoEfectivo() > 0)
                            txtVuelto.InnerText = string.Format("{0:c}", diferencia.ToString());
                    }
                    else
                        txtVuelto.InnerText = 0.ToString();

                    txtMontoVal.Focus();
                    return;
                }
                if (acumulado() + montoValor > montoFacturado)
                {
                    divError.Visible = true;
                    txtError.InnerText = "El monto ingresado mas el acumulado supera el saldo a pagar";
                    acumulado_ = acumulado();
                    saldo = montoFacturado - acumulado_;

                    if (saldo >= 0)
                    {
                        txtMontoVal.Text = saldo.ToString();
                        txtSaldo.InnerText = acumulado_.ToString();
                    }
                    else
                    {
                        txtMontoVal.Text = 0.ToString();
                        txtSaldo.InnerText = acumulado_.ToString();
                    }
                    if ((acumulado() - montoFacturado) > 0)
                    {
                        decimal diferencia = acumulado() - montoFacturado;
                        if (montoEfectivo() > 0)
                            txtVuelto.InnerText = string.Format("{0:c}", diferencia.ToString());
                    }
                    else
                        txtVuelto.InnerText = 0.ToString();

                    txtMontoVal.Focus();
                    return;
                }
                List<DAL.PAGOS_X_FACTURA> lst = leerGrilla();
                DAL.PAGOS_X_FACTURA obj = new DAL.PAGOS_X_FACTURA();

                obj.ID_PLAN_PAGO = Convert.ToInt32(DDLCuotas.SelectedItem.Value);
                obj.MEDIO_PAGO = DDLMediosPAgo.SelectedItem.Text;
                obj.PLAN_PAGO = DDLCuotas.SelectedItem.Text;
                obj.MONTO = montoValor;
                DAL.PAGOS_X_FACTURA control = lst.Find(o => o.MEDIO_PAGO == obj.MEDIO_PAGO);
                if (control == null)
                    lst.Add(obj);
                else
                    lst.Find(o => o.MEDIO_PAGO == obj.MEDIO_PAGO).MONTO += obj.MONTO;
                fillGrilla(lst);
                DDLMediosPAgo.SelectedIndex = 0;
                acumulado_ = acumulado();
                saldo = montoFacturado - acumulado_;

                if (saldo >= 0)
                {
                    txtMontoVal.Text = saldo.ToString();
                    txtSaldo.InnerText = acumulado_.ToString();
                }
                else
                {
                    txtMontoVal.Text = 0.ToString();
                    txtSaldo.InnerText = acumulado_.ToString();
                }
                if ((acumulado() - montoFacturado) > 0)
                {
                    decimal diferencia = acumulado() - montoFacturado;
                    if (montoEfectivo() > 0)
                        txtVuelto.InnerText = string.Format("{0:c}", diferencia.ToString());
                }
                else
                    txtVuelto.InnerText = 0.ToString();

                txtMontoVal.Focus();
                if (saldo <= 0)
                {

                    //CAMBIAR POR NUEVOS BOTONES DE FE
                    btnFacturar.Visible = true;
                    btnCancelar.Visible = true;
                    lbtnAddValor.Visible = false;
                }
                else
                {
                    //CAMBIAR POR NUEVOS BOTONES DE FE
                    lbtnAddValor.Visible = true;
                    btnCancelar.Visible = true;
                    btnFacturar.Visible = false;
                }
                DDLMediosPAgo.SelectedIndex = 0;
                DDLMediosPAgo_SelectedIndexChanged(null, null);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void facturacion()
        {
            try
            {
                DAL.PAGOS_X_FACTURA obj = new DAL.PAGOS_X_FACTURA();
                List<DAL.PAGOS_X_FACTURA> lst = leerGrilla();
                List<DAL.PAGOS_X_FACTURA> lstPagos = new List<DAL.PAGOS_X_FACTURA>();
                foreach (var item in lst)
                {
                    obj = new DAL.PAGOS_X_FACTURA();
                    obj.FECHA = DateTime.Now;
                    obj.ID_FACTURA = Convert.ToInt32(Request.QueryString["id"]);
                    obj.MONTO = item.MONTO;
                    obj.ID_PLAN_PAGO = item.ID_PLAN_PAGO;
                    obj.USUARIO = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);

                    decimal vuelto = Convert.ToDecimal(txtVuelto.InnerText);
                    if (obj.ID_PLAN_PAGO == 1)
                    {
                        obj.MONTO = obj.MONTO - vuelto;
                    }
                    lstPagos.Add(obj);


                }
                BLL.TB_PAGOS_X_FACTURA.insert(lstPagos, Convert.ToInt32(hIdMesa.Value),
                    Convert.ToInt32(hIdComanda.Value), obj.USUARIO, Convert.ToInt32(Request.QueryString["id"]));
                //Response.Redirect("Mesas.aspx");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //NO SE UTILIZA MAS
        protected void btnSave_ServerClick(object sender, EventArgs e)
        {
            try
            {
                DAL.LOTE_FACTURA objLote = new DAL.LOTE_FACTURA();
                objLote.ESTADO = 0;
                objLote.FECHA_ENVIA = DateTime.Now;
                objLote.ID_FACTURA = int.Parse(hId.Value);
                objLote.USUARIO_ENVIA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                objLote.PAGO = true;
                int lote = BLL.LOTE_FACTURA.insert(objLote);


                Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));

                Response.Redirect("Mesas.aspx");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //static readonly HttpClient client = new HttpClient();

        //static async Task print(int lote)
        //{
        //    // Call asynchronous network methods in a try/catch block to handle exceptions.
        //    try
        //    {
        //        string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
        //        HttpResponseMessage response = await client.GetAsync(string.Format(
        //            "{0}?op=factura&idLote={0}",
        //            wsprint, lote));

        //        response.EnsureSuccessStatusCode();
        //        string responseBody = await response.Content.ReadAsStringAsync();
        //    }
        //    catch (HttpRequestException e)
        //    {
        //        Console.WriteLine("\nException Caught!");
        //        Console.WriteLine("Message :{0} ", e.Message);
        //    }
        //}

        protected void btnCargarCliente_ServerClick(object sender, EventArgs e)
        {
            try
            {
                divCliente.Visible = true;
                divFactura.Visible = false;

                gvClientes.DataSource = DAL.CLIENTES.read();
                gvClientes.DataBind();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void btnAddCliente_Click(object sender, EventArgs e)
        {
            divListaCliente.Visible = false;
            divNuevoCliente.Visible = true;
        }
        protected void btnCancelAddCliente_ServerClick(object sender, EventArgs e)
        {
            divListaCliente.Visible = true;
            divNuevoCliente.Visible = false;
            txtApellido.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtCuit.Text = string.Empty;
        }
        protected void btnCancelFactA_Click(object sender, EventArgs e)
        {
            divCliente.Visible = false;
            divFactura.Visible = true;
        }
        //IMPRIMIE TICKET PRECUENTA
        protected void btnCuenta_ServerClick(object sender, EventArgs e)
        {
            try
            {
                DAL.LOTE_FACTURA objLote = new DAL.LOTE_FACTURA();
                objLote.ESTADO = 0;
                objLote.FECHA_ENVIA = DateTime.Now;
                objLote.ID_FACTURA = int.Parse(hId.Value);
                objLote.USUARIO_ENVIA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                objLote.PAGO = false;
                int lote = BLL.LOTE_FACTURA.insert(objLote);

                string opcionImpresion = ConfigurationManager.AppSettings["IMPRESION"].ToString();

                switch (opcionImpresion)
                {
                    case "LOCAL":
                        Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));
                        break;
                    case "WS":
                        string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
                        Response.Redirect(string.Format("{0}?op=factura&idLote={1}",
                            wsprint, lote));
                        //print(lote);
                        break;
                    default:
                        break;
                }


                UpdatePanel1.Update();


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fe_a_b(int tipoComp)
        {
            List<DAL.DETALLE_VTAS> lst = leerGrillaComanda();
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
                case 1:
                    cae = FE_AFIP.AutorizaCAE_A_B(PtoVta, 1, 80, Int64.Parse(txtCuitCliente.Text), Math.Round(tot, 2), iva,
    alicuota.BaseImp, tipoComp, Server.MapPath("certificado.pfx"));
                    break;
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
                    int idFactura = Convert.ToInt32(Request.QueryString["id"]);
                    DAL.VENTAS.setAfip(idFactura, tipoComp, Int64.Parse(cae.FeDetResp[0].CAE), PtoVta, cae.FeDetResp[0].CbteDesde,
                        DateTime.Now, cae.FeCabResp.Cuit, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));

                    DAL.LOTE_FACTURA objLote = new DAL.LOTE_FACTURA();
                    objLote.ESTADO = 0;
                    objLote.FECHA_ENVIA = DateTime.Now;
                    objLote.ID_FACTURA = int.Parse(hId.Value);
                    objLote.USUARIO_ENVIA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                    objLote.PAGO = true;
                    int lote = BLL.LOTE_FACTURA.insert(objLote);


                    //IMPRIME FACTURA
                    string opcionImpresion = ConfigurationManager.AppSettings["IMPRESION"].ToString();

                    switch (opcionImpresion)
                    {
                        case "LOCAL":
                            Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));
                            break;
                        case "WS":
                            string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
                            Response.Redirect(string.Format("{0}?op=factura&idLote={1}",
                                wsprint, lote));
                            //print(lote);
                            break;
                        default:
                            break;
                    }

                    Response.Redirect("Mesas.aspx");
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
        protected void gvDetalleVenta_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HtmlGenericControl lblTotal = (HtmlGenericControl)e.Row.FindControl("lblTotal");
                    DAL.DETALLE_VTAS obj = (DAL.DETALLE_VTAS)e.Row.DataItem;
                    lblTotal.InnerHtml = string.Format("{0:c}", obj.CANTIDAD * obj.IMPORTE);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnFacturarA_ServerClick(object sender, EventArgs e)
        {
            try
            {
                fe_a_b(1);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnFacturaB_ServerClick(object sender, EventArgs e)
        {
            try
            {
                fe_a_b(6);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnFacturar_Click(object sender, EventArgs e)
        {
            facturacion();
            btnFacturaA.Visible = true;
            btnFacturaB.Visible = true;
            btnSave.Visible = true;

            btnFacturar.Visible = false;
        }

        protected void lbtnDescuento_Click(object sender, EventArgs e)
        {

        }

        protected void btnDescuento_ServerClick(object sender, EventArgs e)
        {

        }
    }
}