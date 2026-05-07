using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class caja : System.Web.UI.Page
    {
        #region Declaracion de Variables y Objetos
        //bool ok = false;
        //int intPageSize = 6;
        int intPage = 0;
        #endregion

        protected void btnPopupMsgFromCodeBehind_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(Page.GetType(), "INFORMATION", @"PopupMessage(""CONFIRMATION"", ""Hello, this message pop-up from Server-side. Do you like it?"", true);", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["UserSimpleResto"]["usuario"].ToString() == null)
                Response.Redirect("../index.aspx");
            if ((Request.Cookies["UserSimpleResto"]["id_caja"] == null) || (Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_caja"]) == 0))
                Response.Redirect("../index.aspx");
            try
            {
                divConfirma.Visible = false;
                divError.Visible = false;
                divMsjTraspaso.Visible = false;
                divError.Visible = false;
                divAlerta.Visible = false;

                if (!Page.IsPostBack)
                {
                    Session.Add("opcionMovimiento", 0);
                    Session.Add("opcionPlanilla", 0);
                    CargarCombos();
                }
                //
                //string var = Request.Params["__EVENTARGUMENT"];
                //if (var == "Confirma")
                //    divConfirma.Visible = false;
                //if (var == "Alerta")
                //{
                //    divError.Visible = false;
                //    divMsjTraspaso.Visible = false;
                //    divError.Visible = false;
                //    divAlerta.Visible = false;
                //}
            }
            catch (Exception ex)
            {
                divConfirma.Visible = false;
                divError.Visible = false;
                divMsjTraspaso.Visible = false;
                divError.Visible = false;
                divAlerta.Visible = false;
                txtError.InnerText = ex.Message;
            }
            BindGrillas();
        }

        protected void BindGrillas()
        {
            BindListPlanilla();
        }

        protected void BindListPlanilla()
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            gvPlanilla.DataSource = BLL.PLANILLA_CAJA.read(id_empresa, id_sucursal);
            gvPlanilla.DataBind();
        }

        protected void CargarCombos()
        {
            ddlTurno.DataTextField = "descripcion";
            ddlTurno.DataValueField = "id_turno";
            ddlTurno.DataSource = BLL.PLANILLA_CAJA.ListTurnos(0);
            ddlTurno.DataBind();
            //
            ddlTurno_1.DataTextField = "descripcion";
            ddlTurno_1.DataValueField = "id_turno";
            ddlTurno_1.DataSource = BLL.PLANILLA_CAJA.ListTurnos(0);
            ddlTurno_1.DataBind();

        }

        protected void lbtnNuevo_Click(object sender, EventArgs e)
        {
            //clean();
            divConfirma.Visible = false;
            divError.Visible = false;
            divAlerta.Visible = false;
            int id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta(id_empresa, id_sucursal) == false)
            {

                TimeSpan hora;
                DateTime h;
                hID.Value = string.Empty;
                hID_PLANILLA.Value = "0";
                txtId_planilla.Text = "0";
                txtCaja.Text = Request.Cookies["UserSimpleResto"]["id_caja"].ToString();
                txtHora_cierre.Enabled = false;
                txtHora_apertura.Text = string.Empty;
                txtHora_cierre.Text = string.Empty;
                txtMonto_fijo.Text = "0";
                txtFecha_planilla.Text = DateTime.Now.ToString();
                h = Convert.ToDateTime(txtFecha_planilla.Text);
                hora = new TimeSpan(h.Hour, h.Minute, 0);
                txtHora_apertura.Text = hora.ToString();
                //txtComentario_cierre_caja.Text = string.Empty;
                ddlTurno.SelectedIndex = -1;
                txtMonto_fijo.Focus();
                lbtnNuevo_ModalPopupExtender.Show();
            }
            else
            {
                Alerta("No Puede Crear una Nueva Planilla de Caja porque Existe una Planilla de Caja Abierta...");
            }
        }

        protected void gvPlanilla_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#FFCC80'");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF'");

                DAL.PLANILLA_CAJA o = (DAL.PLANILLA_CAJA)e.Row.DataItem;
                Label lblNro = (Label)e.Row.FindControl("lblNro");

                LinkButton btnVer = (LinkButton)e.Row.FindControl("btnVer");
                LinkButton linkPlanilla = (LinkButton)e.Row.FindControl("linkPlanilla");
                switch (o.CONCILIADA)
                {
                    case true:
                        {
                            lblNro.CssClass = "btn btn-success";
                            btnVer.Visible = true;
                            linkPlanilla.Visible = true;
                            break;
                        }
                    case false:
                        {
                            lblNro.CssClass = "btn btn-warning";
                            btnVer.Visible = false;
                            linkPlanilla.Visible = false;
                            break;
                        }
                }

                lblNro.Text = Convert.ToString(o.ID_PLANILLA);

                Label lblCaja = (Label)e.Row.FindControl("lblCaja");
                lblCaja.Text = Convert.ToString(o.ID_CAJA);

                Label lblFecPlanilla = (Label)e.Row.FindControl("lblFecPlanilla");
                lblFecPlanilla.Text = o.FECHA_PLANILLA.ToString("dd/MM/yyyy");

                Label lblHsApertura = (Label)e.Row.FindControl("lblHsApertura");
                lblHsApertura.Text = o.HORA_APERTURA.ToString();

                Label lblFecCierre = (Label)e.Row.FindControl("lblFecCierre");
                lblFecCierre.Text = o.FECHA_CIERRE.ToString("dd/MM/yyyy");

                Label lblHsCierre = (Label)e.Row.FindControl("lblHsCierre");
                lblHsCierre.Text = o.HORA_CIERRE.ToString();

                Label lblUsuario = (Label)e.Row.FindControl("lblUsuario");
                lblUsuario.Text = Convert.ToString(o.USUARIO);

                Label lblTurno = (Label)e.Row.FindControl("lblTurno");
                lblTurno.Text = Convert.ToString(o.TURNO);

                Label lblMonto_fijo = (Label)e.Row.FindControl("lblMonto_fijo");
                lblMonto_fijo.Text = string.Format("$ {0:N}", o.MONTO_FIJO);

                Label lbIngreso = (Label)e.Row.FindControl("lbIngreso");
                lbIngreso.Text = string.Format("$ {0:N}", o.INGRESOS);

                Label lblEgreso = (Label)e.Row.FindControl("lblEgreso");
                lblEgreso.Text = string.Format("$ {0:N}", o.EGRESOS);

                Label lblEfectivo = (Label)e.Row.FindControl("lblEfectivo");
                lblEfectivo.Text = string.Format("$ {0:N}", o.EFECTIVO);

                //Label lblBanco = (Label)e.Row.FindControl("lblBanco");
                //lblBanco.Text = Convert.ToString(o.BANCO);

                Label lblDebito = (Label)e.Row.FindControl("lblDebito");
                lblDebito.Text = string.Format("$ {0:N}", o.DEBITOS);

                Label lblCredito = (Label)e.Row.FindControl("lblCredito");
                lblCredito.Text = string.Format("$ {0:N}", o.CREDITOS);

                Label lblImporte = (Label)e.Row.FindControl("lblImporte");
                lblImporte.Text = o.IMPORTE.ToString();

                CheckBox chkConciliada = (CheckBox)e.Row.FindControl("chkConciliada");
                chkConciliada.Checked = o.CONCILIADA;
            }
        }

        protected void gvPlanilla_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvPlanilla.PageSize * gvPlanilla.PageIndex);
            int id_planilla = 0;
            TimeSpan hora;
            DateTime h;
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            try
            {
                if (e.CommandName == "Page")
                    return;

                id_planilla = Convert.ToInt32(gvPlanilla.DataKeys[indicePaginado].Values["id_planilla"]);
                hID_PLANILLA.Value = id_planilla.ToString();
                if (e.CommandName == "planilla")
                {
                    Response.Redirect(string.Format("resumen_caja.aspx?idPlanilla={0}", id_planilla));//?idPlanilla={0}", id_planilla));
                }
                if (e.CommandName == "ver")
                {
                    Response.Redirect(string.Format("MisFacturas.aspx?idPlanilla={0}", id_planilla));
                }
                if (e.CommandName == "eliminar")
                {
                    divConfirma.Visible = false;
                    divError.Visible = false;
                    divAlerta.Visible = false;

                    DAL.PLANILLA_CAJA oPC = BLL.PLANILLA_CAJA.getByPk(id_planilla, id_empresa, id_sucursal);                        
                    if (oPC.ESTADO == 0)
                    {
                        if (DAL.PLANILLA_CAJA.Valida_Existe_Cajas_Cerradas(id_planilla,id_empresa, id_sucursal))                            
                        {
                            txtId_planilla_2.Text = Convert.ToString(oPC.ID_PLANILLA);
                            txtCaja_2.Text = Convert.ToString(oPC.ID_CAJA);
                            txtFecha_planilla_2.Text = Convert.ToString(oPC.FECHA_PLANILLA.ToShortDateString());
                            txtHora_apertura_2.Text = Convert.ToString(oPC.HORA_APERTURA);
                            txtFecha_cierre_2.Text = Convert.ToString(oPC.FECHA_CIERRE);
                            txtHora_cierre_2.Text = Convert.ToString(oPC.HORA_CIERRE);
                            txtMonto_fijo_2.Text = Convert.ToString(oPC.MONTO_FIJO);
                            txtIngresos_2.Text = Convert.ToString(oPC.INGRESOS);
                            Session["opcionPlanilla"] = 3;
                            txtHora_cierre_1.Focus();
                            lblEliminaPlanilla.Text = "Esta Seguro que Desea Eliminar la Caja ...?";
                            //UpdatePanelPlanilla.Update();
                            lbtnmodalEliminaPlanillaExtender.Show();
                        }
                        else
                        {
                            Alerta("No se pueden Eliminar la Caja Intermedias...");
                        }
                    }
                    else
                    {
                        Alerta("No se puede Eliminar esta Caja porque se encuentra Abierta...");
                    }
                }
                if (e.CommandName == "cerrar")
                {
                    divConfirma.Visible = false;
                    divError.Visible = false;
                    divAlerta.Visible = false;

                    lblCierrePlanilla.Text = "Cerrar Planilla de Caja...";

                    h = DateTime.Now;
                    hora = new TimeSpan(h.Hour, h.Minute, 0);
                    DAL.PLANILLA_CAJA oPla = BLL.PLANILLA_CAJA.getByPk(id_planilla, id_empresa, id_sucursal);//                    
                    if (oPla.ESTADO == 1)
                    {
                        List<DAL.MESAS> lstMesas;
                        lstMesas = new List<DAL.MESAS>();
                        lstMesas = BLL.MESAS.readOcupadas(id_empresa, id_sucursal);                            
                        if (lstMesas.Count == 0)
                        {

                            txtId_planilla_1.Text = Convert.ToString(oPla.ID_PLANILLA);
                            txtCaja_1.Text = Convert.ToString(oPla.ID_CAJA);
                            txtFecha_planilla_1.Text = Convert.ToString(oPla.FECHA_PLANILLA.ToShortDateString());
                            txtHora_apertura_1.Text = Convert.ToString(oPla.HORA_APERTURA);
                            txtFecha_cierre_1.Text = string.Empty;
                            txtHora_cierre_1.Text = Convert.ToString(hora);
                            txtMonto_fijo_1.Text = Convert.ToString(oPla.MONTO_FIJO);
                            //txtComentario_cierre_caja.Text = string.Empty;
                            ddlTurno_1.SelectedValue = Convert.ToString(oPla.ID_TURNO);
                            hEstado_planilla.Value = oPla.ESTADO.ToString();
                            Session["opcionPlanilla"] = 1;
                            txtFecha_cierre_1.Focus();
                            //UpdatePanelPlanilla.Update();
                            lbtnmodalCerrarCaja.Show();
                        }
                        else
                        {
                            //Alerta("No Puede Cerrar Caja ya que Existen Mesas Abiertas o en espera de Facturar...");
                            //lblEliminaPlanilla.Text = "No Puede Cerrar Caja ya que Existen Mesas Abiertas o en espera de Facturar...que Desea Continuar...?";
                            //lbtnmodalEliminaPlanillaExtender.Show();
                            lblPregunta.Text = "No Puede Cerrar Caja ya que Existen Mesas Abiertas o en Espera de Facturar..., Desea Cerrar de todos modos?";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "myModal", "$('#myModalMessage').modal('show');", true);
                        }

                    }
                    else
                    {
                        Alerta("La Caja ya estada Cerrada...");
                    }
                }

                if (e.CommandName == "comanda")
                {
                    DateTime fecha, fecha_planilla, fecha_cierre;
                    TimeSpan hora_apertura;
                    TimeSpan hora_cierre;
                    string opcion = string.Empty;

                    DAL.PLANILLA_CAJA oPC = BLL.PLANILLA_CAJA.getByPk(id_planilla, id_empresa, id_sucursal);//                    
                    hora_apertura = oPC.HORA_APERTURA;
                    if (oPC.CONCILIADA)
                    {
                        hora_cierre = oPC.HORA_CIERRE;
                        opcion = "1";
                    }
                    else
                    {
                        fecha = DateTime.Now;
                        hora_cierre = new TimeSpan(fecha.Hour, fecha.Minute, 0);
                        opcion = "0";
                    }
                    fecha_planilla = new DateTime(oPC.FECHA_PLANILLA.Year, oPC.FECHA_PLANILLA.Month,
                        oPC.FECHA_PLANILLA.Day, hora_apertura.Hours, hora_apertura.Minutes, hora_apertura.Seconds);
                    fecha_cierre = new DateTime(oPC.FECHA_CIERRE.Year, oPC.FECHA_CIERRE.Month,
                        oPC.FECHA_CIERRE.Day, hora_cierre.Hours, hora_cierre.Minutes, hora_cierre.Seconds);
                    Response.Redirect(string.Format("informecomandas.aspx?opcion={0}&fecha_desde={1}&fecha_hasta={2}&id_planilla={3}",
                        opcion, fecha_planilla, fecha_cierre, id_planilla));
                }

            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
                //PanelInfomacion.Update();
            }
        }

        protected void btnModalYes_ServerClick(object sender, EventArgs e)
        {

            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            int id_planilla = Convert.ToInt32(hID_PLANILLA.Value);
            TimeSpan hora;
            DateTime h;
            DAL.PLANILLA_CAJA oPla = BLL.PLANILLA_CAJA.getByPk(id_planilla, id_empresa, id_sucursal);                
            h = DateTime.Now;
            hora = new TimeSpan(h.Hour, h.Minute, 0);
            //
            txtId_planilla_1.Text = Convert.ToString(oPla.ID_PLANILLA);
            txtCaja_1.Text = Convert.ToString(oPla.ID_CAJA);
            txtFecha_planilla_1.Text = Convert.ToString(oPla.FECHA_PLANILLA);
            txtHora_apertura_1.Text = Convert.ToString(oPla.HORA_APERTURA);
            txtFecha_cierre_1.Text = string.Empty;
            txtHora_cierre_1.Text = Convert.ToString(hora);
            txtMonto_fijo_1.Text = Convert.ToString(oPla.MONTO_FIJO);
            //txtComentario_cierre_caja.Text = string.Empty;
            ddlTurno_1.SelectedValue = Convert.ToString(oPla.ID_TURNO);
            hEstado_planilla.Value = oPla.ESTADO.ToString();
            Session["opcionPlanilla"] = 1;
            txtFecha_cierre_1.Focus();
            //UpdatePanelPlanilla.Update();
            lbtnmodalCerrarCaja.Show();
        }

        protected void gvPlanilla_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlanilla.PageIndex = e.NewPageIndex;
            intPage = gvPlanilla.PageIndex;
            BindGrillas();
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {

        }

        protected void btnCancelarPlanilla_Click(object sender, EventArgs e)
        {

        }

        protected void btnConfirmarPlanilla_Click(object sender, EventArgs e)
        {
            string message = string.Empty;
            DAL.PLANILLA_CAJA oPla = new DAL.PLANILLA_CAJA();
            TimeSpan hora;
            DateTime h;
            try
            {
                oPla.ID_PLANILLA = int.Parse(txtId_planilla.Text);
                oPla.ID_CAJA = Convert.ToInt32(txtCaja.Text);
                oPla.FECHA_PLANILLA = Convert.ToDateTime(txtFecha_planilla.Text);
                h = Convert.ToDateTime(txtFecha_planilla.Text);
                hora = new TimeSpan(h.Hour, h.Minute, 0);
                oPla.HORA_APERTURA = hora;
                oPla.ID_USUARIO = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                oPla.COMENTARIO = "";
                oPla.MONTO_FIJO = Convert.ToDecimal(txtMonto_fijo.Text);
                oPla.INGRESOS = 0;
                oPla.EGRESOS = 0;
                oPla.EFECTIVO = 0;
                oPla.DEBITOS = 0;
                oPla.CREDITOS = 0;
                oPla.IMPORTE = 0;
                oPla.CONCILIADA = false;
                oPla.ID_TURNO = Convert.ToInt16(ddlTurno.SelectedValue);
                oPla.ID_SUCURSAL = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                BLL.PLANILLA_CAJA.Apertura_caja(oPla);
                lbtnNuevo_ModalPopupExtender.Hide();
                //msjConfirmar.InnerText = "El Proceso de Nueva Planilla de Caja Finalizo con éxito..";
                //divConfirma.Visible = true;
                //PanelInfomacion.Update();
                Alerta("El Proceso de Nueva Planilla de Caja Finalizo con éxito...");
                BindGrillas();

            }
            catch (Exception ex)
            {
                //lbtnMovimiento_ModalPopupExtender.Hide();
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                //PanelInfomacion.Update();
            }
        }

        protected void btnAceptaCierreCaja_Click(object sender, EventArgs e)
        {
            DateTime fecha_planilla, fecha_Cierre;
            TimeSpan hora_apertura;
            TimeSpan hora_cierre = TimeSpan.Parse(txtHora_cierre_1.Text);

            DAL.PLANILLA_CAJA oPC = new DAL.PLANILLA_CAJA();
            string message = string.Empty;
            try
            {
                oPC.ID_PLANILLA = int.Parse(txtId_planilla_1.Text);
                oPC.ID_CAJA = Convert.ToInt32(txtCaja_1.Text);
                oPC.FECHA_PLANILLA = DateTime.Parse(txtFecha_planilla_1.Text);
                oPC.HORA_APERTURA = TimeSpan.Parse(txtHora_apertura_1.Text);
                oPC.FECHA_CIERRE = DateTime.Parse(txtFecha_cierre_1.Text);
                oPC.HORA_CIERRE = TimeSpan.Parse(txtHora_cierre_1.Text);
                oPC.CONCILIADA = true;
                oPC.MONTO_FIJO = Decimal.Parse(txtMonto_fijo_1.Text);
                oPC.COMENTARIO = "Caja Cerrada por el Usuario : " +
                    Request.Cookies["UserSimpleResto"]["usuario"].ToString() + ", Fecha y hora : " + DateTime.Now.ToString();
                //Marco la planilla como cerrada...
                oPC.ESTADO = 0;
                oPC.ID_USUARIO = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                hora_apertura = oPC.HORA_APERTURA;
                fecha_planilla = new DateTime(oPC.FECHA_PLANILLA.Year, oPC.FECHA_PLANILLA.Month, oPC.FECHA_PLANILLA.Day, hora_apertura.Hours, hora_apertura.Minutes, hora_apertura.Seconds);
                fecha_Cierre = new DateTime(oPC.FECHA_CIERRE.Year, oPC.FECHA_CIERRE.Month, oPC.FECHA_CIERRE.Day, hora_cierre.Hours, hora_cierre.Minutes, hora_cierre.Seconds);
                oPC.ID_TURNO = Convert.ToInt16(ddlTurno_1.SelectedValue);
                oPC.ID_SUCURSAL = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                //
                BLL.PLANILLA_CAJA.Cierre_caja(fecha_planilla, fecha_Cierre, ref oPC);
                lbtnmodalCerrarCaja.Hide();
                msjConfirmar.InnerText = "El Proceso de Cierre de Caja Finalizo con éxito..";
                divConfirma.Visible = true;
                BindGrillas();
                //UpdatePanelPlanilla.Update();
            }
            catch (Exception ex)
            {
                lbtnmodalCerrarCaja.Hide();
                message = "Error en el Cierre de Caja..." + ex.StackTrace;
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.StackTrace;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                throw ex;
            }
        }

        protected void btnCloseCerrarCaja_ServerClick(object sender, EventArgs e)
        {

        }

        protected void Alerta(string mensaje)
        {
            uPanelMSj.Visible = true;
            divAlerta.Visible = true;
            msj.InnerText = mensaje;
            popUpMSJ.Show();
        }


        protected void btnCancelaEliminaPlanilla_Click(object sender, EventArgs e)
        {

        }

        protected void btnAceptaEliminaPlanilla_Click(object sender, EventArgs e)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            DAL.PLANILLA_CAJA oPC = new DAL.PLANILLA_CAJA();
            string message = string.Empty;
            try
            {
                oPC = BLL.PLANILLA_CAJA.getByPk(int.Parse(txtId_planilla_2.Text), id_empresa, id_sucursal);                
                BLL.PLANILLA_CAJA.Elimina_caja(DateTime.Today, DateTime.Today, oPC);
                lbtnmodalCerrarCaja.Hide();
                msjConfirmar.InnerText = "Se Elimino la Caja con Exito..";
                divConfirma.Visible = true;
                BindGrillas();
            }
            catch (Exception ex)
            {
                lbtnmodalCerrarCaja.Hide();
                message = "Error en la Eliminacion de Caja...";
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                throw;
            }
        }

        protected void btnCancelaCierreCaja_Click(object sender, EventArgs e)
        {

        }

        protected void btnCloseEliminaPlanilla_ServerClick(object sender, EventArgs e)
        {

        }

        protected void lbtnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }



    }
}