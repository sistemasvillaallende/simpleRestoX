
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using UIWeb.FE;

namespace UIWeb.Secure
{
    public partial class Facturacion_cobranza : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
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
                DAL.VENTAS objVenta = BLL.VENTAS.getByPk(int.Parse(hId.Value), id_empresa, id_sucursal);
                if (objVenta.PAGADO)
                    btnFacturar.Visible = false;

                lblMesaCerrar.InnerHtml = string.Format("CERRAR MESA: {0}", objVenta.NUMERO_MESA);
                hIdMesa.Value = objVenta.ID_MESA.ToString();
                hIdComanda.Value = objVenta.ID_COMANDA.ToString();
                //DAL.TB_FACTURA_VENTA obj = BLL.TB_FACTURA_VENTA.getByPk(
                //    Convert.ToInt32(hId.Value));
                List<DAL.DETALLE_VTAS> lstComanda = BLL.DETALLE_VTAS.getByVta(int.Parse(hId.Value), id_empresa, id_sucursal);
                //txtNroFactu.InnerText = lstComanda.Sum(m => m.IMPORTE + m.CANTIDAD).ToString();
                DAL.TB_PAGOS_X_FACTURA objPago = DAL.TB_PAGOS_X_FACTURA.getByPk(Convert.ToInt32(hId.Value));
                //txtFecha.Text = DateTime.Now.ToShortDateString();
                //txtNroFactu.InnerText = obj.ID.ToString();

                txtMontoFactu.InnerText = objPago.PENDIENTE.ToString();
                txtVuelto.InnerText = 0.ToString();
                txtMontoVal.Text = objPago.PENDIENTE.ToString();
                txtSaldo.InnerText = 0.ToString();
                Span1.InnerText = 0.ToString();
                Span2.InnerText = 0.ToString();
                fillMediosPago();
                fillPlanesPago(Convert.ToInt32(DDLMediosPAgo.Items[0].Value));
                gvDetalleVenta.DataSource = BLL.DETALLE_VTAS.getByVta(int.Parse(hId.Value), id_empresa, id_sucursal);
                gvDetalleVenta.DataBind();

                if (lstComanda.Sum(c => c.IMPORTE) == 0)
                {
                    btnFacturar.Visible = true;
                }


                hDescuentoSiNo.Value = "0";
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
                obj.id_empresa = Convert.ToInt32(gvDetalleVenta.DataKeys[i].Values["id_empresa"]);
                obj.id_sucursal = Convert.ToInt32(gvDetalleVenta.DataKeys[i].Values["id_sucursal"]);
                lst.Add(obj);
            }
            //txtTot.Text = tot.ToString();
            return lst;
        }
        private List<DAL.PAGOS_X_FACTURA> leerGrilla()
        {
            //decimal tot = 0;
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
            //Decimal descuento = 0;

            try
            {
                //if (hDescuentoSiNo.Value == "0")
                return leerGrilla().Sum(p => p.MONTO);
                //else
                //{
                //    descuento = Convert.ToDecimal(hDescuentoMonto.Value);
                //    return leerGrilla().Sum(p => p.MONTO) - descuento;
                //}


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
                //
                decimal saldo = 0;
                decimal acumulado_ = 0;
                //
                if (hDescuentoSiNo.Value == "0")
                    montoFacturado = Convert.ToDecimal(txtMontoFactu.InnerText);
                else
                    montoFacturado = Convert.ToDecimal(txtMontoFinal.InnerText);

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
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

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
                //Response.Redirect("Mesas.aspx");
                //Si tiene Descuento
                if (hDescuentoSiNo.Value == "0")
                {
                    BLL.TB_PAGOS_X_FACTURA.insert(lstPagos, Convert.ToInt32(hIdMesa.Value),
                    Convert.ToInt32(hIdComanda.Value), obj.USUARIO, Convert.ToInt32(Request.QueryString["id"]), id_empresa, id_sucursal);
                }
                else
                {
                    BLL.TB_PAGOS_X_FACTURA.insert_con_descuento(lstPagos, Convert.ToInt32(hIdMesa.Value),
                    Convert.ToInt32(hIdComanda.Value), obj.USUARIO, Convert.ToInt32(Request.QueryString["id"]), sumarGrillaDescuentos(),
                    id_empresa, id_sucursal);
                    //
                    List<DAL.DESCUENTOS> lstItem = leerGrillaDescuentos();
                    //
                    DAL.DESCUENTOS objD = new DAL.DESCUENTOS();
                    objD.fecha_descuento = lstItem[0].fecha_descuento;
                    objD.id_comanda = lstItem[0].id_comanda;
                    objD.id_venta = int.Parse(hId.Value);
                    objD.opcion = lstItem[0].opcion;
                    objD.tipo = lstItem[0].tipo;
                    objD.total = lstItem[0].total;
                    objD.descuento = lstItem[0].descuento;
                    objD.montodescuento = lstItem[0].montodescuento;
                    objD.montofinal = lstItem[0].montofinal;
                    objD.usuario = lstItem[0].usuario;
                    objD.id_cupon = lstItem[0].id_cupon;
                    objD.observaciones = lstItem[0].observaciones;
                    obj.ID_SUCURSAL = Convert.ToInt32(
                    Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                    BLL.DESCUENTOS.insert(objD);
                }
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
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.LOTE_FACTURA objLote = new DAL.LOTE_FACTURA();
                objLote.ESTADO = 0;
                objLote.FECHA_ENVIA = DateTime.Now;
                objLote.ID_FACTURA = int.Parse(hId.Value);
                objLote.USUARIO_ENVIA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                objLote.PAGO = true;
                objLote.id_empresa = id_empresa;
                objLote.id_sucursal = id_sucursal;
                int lote = BLL.LOTE_FACTURA.insert(objLote);

                Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), id_empresa, id_sucursal);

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

                gvClientes.DataSource = DAL.CLIENTES.read(
                    Convert.ToInt32(
                        Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                gvClientes.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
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
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.LOTE_FACTURA objLote = new DAL.LOTE_FACTURA();
                objLote.ESTADO = 0;
                objLote.FECHA_ENVIA = DateTime.Now;
                objLote.ID_FACTURA = int.Parse(hId.Value);
                objLote.USUARIO_ENVIA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                objLote.PAGO = false;
                int lote = BLL.LOTE_FACTURA.insert(objLote);
                string monto_descuento = "";
                string opcionImpresion = ConfigurationManager.AppSettings["IMPRESION"].ToString();
                switch (opcionImpresion)
                {
                    case "LOCAL":
                        if (hDescuentoSiNo.Value == "0")
                            Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), id_empresa, id_sucursal);
                        else
                            Imprimir.printFacturaConDescuento(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), sumarGrillaDescuentos(), id_empresa, id_sucursal);
                        break;
                    case "WS":
                        string wsprint = ConfigurationManager.AppSettings["WSIMPRESION"].ToString();
                        if (hDescuentoSiNo.Value == "0")
                            Response.Redirect(string.Format("{0}?op=factura&idLote={1}", wsprint, lote));
                        else
                        {
                            monto_descuento = sumarGrillaDescuentos().ToString();
                            //Imprimir.printFacturaConDescuento(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), monto_descuento);
                            Response.Redirect(string.Format("{0}?op=factura&idLote={1}&descuento={2}", wsprint, lote, monto_descuento));
                        }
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
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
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
                            Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), id_empresa, id_sucursal);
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
            btnDescuento.Disabled = true;
        }

        protected void btnAceptarDescuento_ServerClick(object sender, EventArgs e)
        {
            int idOpcion = 0;
            //1 Dto Monto, 2 Dto Porcentaje 
            int idTipo = 0;
            //  1 Invitacion, 2 Empleados, 3 Propietarios, 4 Cupon, 5 Promocion
            DAL.DESCUENTOS objDescuento = new DAL.DESCUENTOS();
            idOpcion = Convert.ToInt32(ddListOpcion.SelectedValue);
            idTipo = Convert.ToInt32(ddListTipo.SelectedValue);
            AddRowDescuento();
            btnDescuento.Disabled = true;
        }
        private List<DAL.DESCUENTOS> leerGrillaDescuentos()
        {
            //decimal total = 0;
            List<DAL.DESCUENTOS> lst = new List<DAL.DESCUENTOS>();
            for (int i = 0; i < gvDescuentos.Rows.Count; i++)
            {
                GridViewRow row = gvDescuentos.Rows[i];
                DAL.DESCUENTOS obj = new DAL.DESCUENTOS();//DAL.DESCUENTOS.getByPk(0);
                obj.id_descuento = Convert.ToInt32(gvDescuentos.DataKeys[i].Values["id_descuento"]);
                obj.fecha_descuento = Convert.ToDateTime(gvDescuentos.DataKeys[i].Values["fecha_descuento"]);
                obj.id_comanda = Convert.ToInt32(gvDescuentos.DataKeys[i].Values["id_comanda"]);
                obj.opcion = Convert.ToInt16(gvDescuentos.DataKeys[i].Values["opcion"]);
                obj.tipo = Convert.ToInt16(gvDescuentos.DataKeys[i].Values["tipo"]);
                obj.total = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["total"]);
                obj.descuento = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["descuento"]);
                obj.montodescuento = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["montodescuento"]);
                obj.montofinal = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["montofinal"]);
                obj.usuario = Convert.ToString(gvDescuentos.DataKeys[i].Values["usuario"]);
                obj.id_cupon = string.Empty;
                obj.observaciones = Convert.ToString(gvDescuentos.DataKeys[i].Values["observaciones"]);
                lst.Add(obj);
            }
            //txtTot.Text = tot.ToString();
            return lst;
        }
        private decimal sumarGrillaDescuentos()
        {
            decimal total = 0;
            List<DAL.DESCUENTOS> lst = new List<DAL.DESCUENTOS>();
            for (int i = 0; i < gvDescuentos.Rows.Count; i++)
            {
                GridViewRow row = gvDescuentos.Rows[i];
                DAL.DESCUENTOS obj = new DAL.DESCUENTOS();//DAL.DESCUENTOS.getByPk(0);
                obj.id_descuento = Convert.ToInt32(gvDescuentos.DataKeys[i].Values["id_descuento"]);
                obj.fecha_descuento = Convert.ToDateTime(gvDescuentos.DataKeys[i].Values["fecha_descuento"]);
                obj.id_comanda = Convert.ToInt32(gvDescuentos.DataKeys[i].Values["id_comanda"]);
                obj.opcion = Convert.ToInt16(gvDescuentos.DataKeys[i].Values["opcion"]);
                obj.tipo = Convert.ToInt16(gvDescuentos.DataKeys[i].Values["tipo"]);
                obj.total = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["total"]);
                obj.descuento = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["descuento"]);
                obj.montodescuento = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["montodescuento"]);
                obj.montofinal = Convert.ToDecimal(gvDescuentos.DataKeys[i].Values["montofinal"]);
                obj.usuario = Convert.ToString(gvDescuentos.DataKeys[i].Values["usuario"]);
                obj.id_cupon = string.Empty;
                obj.observaciones = Convert.ToString(gvDescuentos.DataKeys[i].Values["observaciones"]);
                lst.Add(obj);
            }

            total = lst.Sum(a => a.montodescuento);
            return total;
        }

        private void AddRowDescuento()
        {
            decimal total = 0;
            decimal descuento = 0;
            decimal montofinal = 0;
            decimal montodescuento = 0;
            try
            {
                List<DAL.DESCUENTOS> lst = leerGrillaDescuentos();
                DAL.DESCUENTOS obj = new DAL.DESCUENTOS();
                obj.id_descuento = 0;
                obj.fecha_descuento = DateTime.Now;
                obj.id_comanda = Convert.ToInt32(hIdComanda.Value);
                obj.opcion = Convert.ToInt16(ddListOpcion.SelectedValue);
                obj.tipo = Convert.ToInt16(ddListTipo.SelectedValue);
                total = Convert.ToDecimal(txtMontoFactu.InnerText);
                obj.total = total;
                descuento = Convert.ToDecimal(txtCant.Value);
                //  1 Dto Monto, 2 Dto Porcentaje
                switch (Convert.ToInt32(ddListOpcion.SelectedValue))
                {
                    case 1:
                        {
                            montodescuento = descuento;
                            montofinal = total - descuento;
                            break;
                        }
                    case 2:
                        {
                            descuento = Math.Round(total * descuento / 100, 2);
                            montodescuento = descuento;
                            montofinal = total - descuento;
                            break;
                        }

                    default:
                        break;
                }
                obj.descuento = Convert.ToDecimal(txtCant.Value);
                obj.montodescuento = montodescuento;
                obj.montofinal = montofinal;
                obj.usuario = Convert.ToString(Request.Cookies["UserSimpleResto"]["usuario"]);
                obj.id_cupon = string.Empty;
                obj.observaciones = txtObservaciones.Text;
                if (obj != null)
                {
                    lst.Add(obj);
                    fillGrillaDescuento(lst);
                    divTotalDto.Visible = true;
                    txtMontoFinal.InnerText = montofinal.ToString();
                    txtMontoVal.Text = montofinal.ToString();
                    divTotalDto.Visible = true;
                    gvDescuentos.Visible = true;
                    hDescuentoSiNo.Value = "1";
                    hDescuentoMonto.Value = obj.descuento.ToString();
                    //
                    txtSaldo.InnerText = 0.ToString();
                    lbtnAddValor.Visible = true;
                    gvValores.DataSource = null;
                    gvValores.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void fillGrillaDescuento(List<DAL.DESCUENTOS> lst)
        {
            gvDescuentos.DataSource = lst;
            gvDescuentos.DataBind();
        }

        protected void gvValores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            decimal montoFacturado = 0;
            if (e.CommandName == "eliminar")
            {
                List<DAL.PAGOS_X_FACTURA> lst = leerGrilla();
                lst.RemoveAt(Convert.ToInt32(e.CommandArgument));
                fillGrilla(lst);
                lbtnAddValor.Visible = true;

                //CAMBIAR POR NUEVOS BOTONES DE FE
                btnCancelar.Visible = true;
                btnFacturar.Visible = false;

                if (hDescuentoSiNo.Value == "0")
                    montoFacturado = Convert.ToDecimal(txtMontoFactu.InnerText);
                else
                    montoFacturado = Convert.ToDecimal(txtMontoFinal.InnerText);

                if ((acumulado() - montoFacturado) >= 0)
                    txtVuelto.InnerText = (montoEfectivo() - montoFacturado).ToString();
                else
                    txtVuelto.InnerText = 0.ToString();

                txtMontoVal.Text = (montoFacturado - acumulado()).ToString();
                txtSaldo.InnerText = acumulado().ToString();
                txtMontoVal.Focus();
                DDLMediosPAgo.SelectedIndex = 0;
                DDLMediosPAgo_SelectedIndexChanged(null, null);
            }
        }

        protected void gvDescuentos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "eliminar")
            {
                List<DAL.DESCUENTOS> lst = leerGrillaDescuentos();
                lst.RemoveAt(Convert.ToInt32(e.CommandArgument));
                fillGrillaDescuento(lst);
                divTotalDto.Visible = false;
                gvDescuentos.Visible = false;
                txtMontoVal.Text = txtMontoFactu.InnerText;
                btnDescuento.Disabled = false;
                hDescuentoSiNo.Value = "0";
                hDescuentoMonto.Value = "0";
                //
                txtSaldo.InnerText = 0.ToString();
                lbtnAddValor.Visible = true;
                gvValores.DataSource = null;
                gvValores.DataBind();
            }
        }

        protected void gvDescuentos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            decimal total = 0;
            decimal descuento = 0;
            decimal montofinal = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HtmlGenericControl lblImpDto = (HtmlGenericControl)e.Row.FindControl("lblImpDto");
                    HtmlGenericControl lblOpcion = (HtmlGenericControl)e.Row.FindControl("lblOpcion");
                    HtmlGenericControl lblTipo = (HtmlGenericControl)e.Row.FindControl("lblTipo");
                    DAL.DESCUENTOS obj = (DAL.DESCUENTOS)e.Row.DataItem;

                    total = obj.total;
                    descuento = obj.descuento;
                    //  1 Dto Monto, 2 Dto Porcentaje
                    string strOpcion = string.Empty;
                    //1 Invitacion, 2 Empleados, 3 Propietarios, 4 Cupon, 5 Promocion
                    string strTipo = string.Empty;
                    switch (obj.opcion)
                    {
                        case 1:
                            {
                                strOpcion = "Monto";
                                montofinal = total - descuento;
                                break;
                            }
                        case 2:
                            {
                                strOpcion = "%";
                                descuento = Math.Round(total * descuento / 100, 2);
                                montofinal = total - descuento;
                                break;
                            }

                        default:
                            break;
                    }

                    switch (obj.tipo)
                    {
                        case 1:
                            {
                                strTipo = "Invitacion";
                                break;
                            }
                        case 2:
                            {
                                strTipo = "Empleados";
                                break;
                            }
                        case 3:
                            {
                                strTipo = "Propietarios";
                                break;
                            }
                        case 4:
                            {
                                strTipo = "Cupon";
                                break;
                            }
                        case 5:
                            {
                                strTipo = "Promocion";
                                break;
                            }
                        default:
                            break;
                    }
                    lblOpcion.InnerHtml = string.Format("{0}", strOpcion);
                    lblTipo.InnerHtml = string.Format("{0}", strTipo);
                    lblImpDto.InnerHtml = string.Format("{0:C}", descuento);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}


//if (hDescuentoSiNo.Value == "0")
//    Imprimir.printFactura(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));
//else
//{
//    idComanda = 1;
//    //Imprimir.printFacturaConDescuento(lote, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]), leerGrillaDescuentos());
//}