using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class generar_movimientos : System.Web.UI.Page
    {

        #region Declaracion de Variables y Objetos
        //bool ok = false;
        //int intPageSize = 6;
        int intPage = 0;
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Request.Cookies["UserSimpleResto"]["usuario"].ToString() == null)
                Response.Redirect("../index.aspx");
            if ((Request.Cookies["UserSimpleResto"]["id_caja"] == null) || (Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_caja"]) == 0))
                Response.Redirect("../index.aspx");


            if (!Page.IsPostBack)
            {
                CargarCombos();
                Session.Add("opcionMovimiento", 0);
                Session.Add("opcionPlanilla", 0);
            }

            string var = Request.Params["__EVENTARGUMENT"];
            if (var == "Confirma")
                divConfirma.Visible = false;
            if (var == "Alerta")
                divError.Visible = false;

            //divAlerta.Visible = false;

            BindGrillas();
        }

        protected void BindGrillas()
        {
            BindListMovimiento();
        }

        protected void BindListMovimiento()
        {
            gvMovimientos_caja.DataSource = BLL.MOVIMIENTOS_CUENTAS.read(
                int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            gvMovimientos_caja.DataBind();
        }

        protected void CargarCombos()
        {
            //Movimiento de caja
            ddlTipo_cuenta.Items.Clear();
            ddlTipo_cuenta.DataTextField = "descripcion";
            ddlTipo_cuenta.DataValueField = "id_tipo_cuenta";
            ddlTipo_cuenta.DataSource = BLL.TIPO_CUENTA.read(); ;
            ddlTipo_cuenta.DataBind();

            int id_tipo_cuenta = Convert.ToInt32(ddlTipo_cuenta.SelectedValue);
            ddlGrupo_cuenta.Items.Clear();
            ddlGrupo_cuenta.DataTextField = "descripcion";
            ddlGrupo_cuenta.DataValueField = "id_grupo_cuenta";
            ddlGrupo_cuenta.DataSource = BLL.PLAN_CUENTAS.ListGrupo_cuenta(id_tipo_cuenta,
                Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            ddlGrupo_cuenta.DataBind();

            int id_grupo_cuenta = Convert.ToInt32(ddlGrupo_cuenta.SelectedValue);
            ddlPlan_cuenta.Items.Clear();
            ddlPlan_cuenta.DataTextField = "descripcion";
            ddlPlan_cuenta.DataValueField = "id_cuenta";
            ddlPlan_cuenta.DataSource = BLL.PLAN_CUENTAS.ListPlan_cuenta(id_tipo_cuenta, 
                id_grupo_cuenta,
                Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            ddlPlan_cuenta.DataBind();

            ddlTipo_movimiento.Items.Clear();
            ddlTipo_movimiento.DataTextField = "des_tipo_movimiento";
            ddlTipo_movimiento.DataValueField = "id_tipo_movimiento";
            ddlTipo_movimiento.DataSource = BLL.PLAN_CUENTAS.ListTipos_mov_cta(0);
            ddlTipo_movimiento.DataBind();
        }

        protected void ddlTipo_cuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(ddlTipo_cuenta.SelectedValue);
            ddlGrupo_cuenta.Items.Clear();
            ddlGrupo_cuenta.DataTextField = "descripcion";
            ddlGrupo_cuenta.DataValueField = "id_grupo_cuenta";
            ddlGrupo_cuenta.DataSource = BLL.PLAN_CUENTAS.ListGrupo_cuenta(id,
                Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            ddlGrupo_cuenta.DataBind();
            ddlGrupo_cuenta_SelectedIndexChanged(sender, e);
            lbtnMovimiento_ModalPopupExtender.Show();
        }

        protected void ddlGrupo_cuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id_tipo_cuenta = Convert.ToInt32(ddlTipo_cuenta.SelectedValue);
            int id_grupo_cuenta = Convert.ToInt32(ddlGrupo_cuenta.SelectedValue);
            ddlPlan_cuenta.Items.Clear();
            ddlPlan_cuenta.DataTextField = "descripcion";
            ddlPlan_cuenta.DataValueField = "id_cuenta";
            ddlPlan_cuenta.DataSource = BLL.PLAN_CUENTAS.ListPlan_cuenta(id_tipo_cuenta, 
                id_grupo_cuenta,
                Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            ddlPlan_cuenta.DataBind();
            lbtnMovimiento_ModalPopupExtender.Show();
        }

        protected void lnkNvo_movimiento_Click(object sender, EventArgs e)
        {
            Session["opcionMovimiento"] = 1;
            //hID.Value = string.Empty;
            hID_movimiento.Value = "0";
            txtNro_comprobante.Text = "0";
            txtImporte_movimiento.Text = string.Empty;
            txtConcepto.Text = string.Empty;
            txtCaja_.Text = Convert.ToString(Request.Cookies["UserSimpleResto"]["id_caja"]);
            txtFec_movimiento.Focus();
            txtFec_movimiento.Text = DateTime.Now.ToString();
            lbtnMovimiento_ModalPopupExtender.Show();
        }

        protected void gvMovimientos_caja_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#FFCC80'");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF'");


                DAL.MOVIMIENTOS_CUENTAS o = (DAL.MOVIMIENTOS_CUENTAS)e.Row.DataItem;
                Label lblTipo_cuenta = (Label)e.Row.FindControl("lblTipo_cuenta");


                switch (o.ID_TIPO_CUENTA)
                {
                    case 1:
                        {
                            lblTipo_cuenta.CssClass = "btn btn-success";
                            break;
                        }
                    case 2:
                        {
                            lblTipo_cuenta.CssClass = "btn btn-warning";
                            break;
                        }
                }

                lblTipo_cuenta.Text = Convert.ToString(o.TIPO_CUENTA);

                Label lblGrupo = (Label)e.Row.FindControl("lblGrupo");
                lblGrupo.Text = Convert.ToString(o.GRUPO_CUENTA);


                Label lblCuenta = (Label)e.Row.FindControl("lblCuenta");
                lblCuenta.Text = Convert.ToString(o.CUENTA);


                Label lblMovimiento = (Label)e.Row.FindControl("lblMovimiento");
                lblMovimiento.Text = Convert.ToString(o.TIPO_MOVIMIENTO);

                Label lblNroComprobante = (Label)e.Row.FindControl("lblNroComprobante");
                lblNroComprobante.Text = Convert.ToString(o.NRO_COMPROBANTE);


                Label lblFecMovimiento = (Label)e.Row.FindControl("lblFecMovimiento");
                lblFecMovimiento.Text = Convert.ToString(o.FECHA_MOVIMIENTO.ToString("dd/MM/yyyyy HH:mm:ss"));


                Label lblImporte = (Label)e.Row.FindControl("lblImporte");
                lblImporte.Text = Convert.ToString(o.IMPORTE);

                Label lblAnio = (Label)e.Row.FindControl("lblAnio");
                lblAnio.Text = o.ANIO.ToString();

                Label lblConcepto = (Label)e.Row.FindControl("lblConcepto");
                lblConcepto.Text = o.CONCEPTO.ToString();

                CheckBox chkConciliado = (CheckBox)e.Row.FindControl("chkConciliado");
                chkConciliado.Checked = o.CONCILIADO;

                CheckBox chkCancelado = (CheckBox)e.Row.FindControl("chkCancelado");
                chkCancelado.Checked = o.CANCELADO;
            }

        }

        protected void gvMovimientos_caja_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvMovimientos_caja.PageSize * gvMovimientos_caja.PageIndex);
            int id_tipo_cuenta = 0;
            int id_grupo_cuenta = 0;
            int id_cuenta = 0;
            int id_tipo_movimiento = 0;
            int nro_comprobante = 0;
            try
            {
                if (e.CommandName == "Page")
                    return;

                id_tipo_cuenta = Convert.ToInt32(gvMovimientos_caja.DataKeys[indicePaginado].Values["id_tipo_cuenta"]);
                id_grupo_cuenta = Convert.ToInt32(gvMovimientos_caja.DataKeys[indicePaginado].Values["id_grupo_cuenta"]);
                id_cuenta = Convert.ToInt32(gvMovimientos_caja.DataKeys[indicePaginado].Values["id_cuenta"]);
                id_tipo_movimiento = Convert.ToInt32(gvMovimientos_caja.DataKeys[indicePaginado].Values["id_tipo_movimiento"]);
                nro_comprobante = Convert.ToInt32(gvMovimientos_caja.DataKeys[indicePaginado].Values["nro_comprobante"]);

                if (e.CommandName == "editar")
                {
                    DAL.MOVIMIENTOS_CUENTAS obj = BLL.MOVIMIENTOS_CUENTAS.getByPk(
                        id_tipo_cuenta, id_grupo_cuenta, id_cuenta, id_tipo_movimiento, 
                        nro_comprobante,
                        Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                    txtCaja_.Text = obj.ID_CAJA.ToString();
                    ddlTipo_cuenta.SelectedValue = Convert.ToString(obj.ID_TIPO_CUENTA);
                    ddlGrupo_cuenta.SelectedValue = Convert.ToString(obj.ID_GRUPO_CUENTA);
                    ddlPlan_cuenta.SelectedValue = Convert.ToString(obj.ID_CUENTA);
                    ddlTipo_movimiento.SelectedValue = Convert.ToString(obj.ID_TIPO_MOVIMIENTO);
                    txtNro_comprobante.Text = obj.NRO_COMPROBANTE.ToString();
                    txtFec_movimiento.Text = obj.FECHA_MOVIMIENTO.ToString();
                    txtConcepto.Text = obj.CONCEPTO;
                    txtImporte_movimiento.Text = obj.IMPORTE.ToString();
                    Session["opcionMovimiento"] = 1;
                    //UpdatePanelPlanilla.Update();
                    lbtnMovimiento_ModalPopupExtender.Show();
                }
                if (e.CommandName == "conciliar")
                {
                    lblMovimiento.Text = "Cerrar Planilla de Caja...";
                    //DAL.PLANILLA_CAJA oPla = BLL.PLANILLA_CAJA.getByPk(id_planilla);
                    //txtId_planilla_1.Text = Convert.ToString(oPla.ID_PLANILLA);
                    //txtFecha_planilla_1.Text = Convert.ToString(oPla.FECHA_PLANILLA);
                    //txtHora_apertura_1.Text = Convert.ToString(oPla.HORA_APERTURA);
                    //txtHora_cierre_1.Text = Convert.ToString(oPla.HORA_CIERRE);
                    //txtMonto_inicial_1.Text = Convert.ToString(oPla.MONTO_INICIAL);
                    Session["opcionMovimiento"] = 2;
                    //txtHora_cierre_1.Focus();
                    //UpdatePanelPlanilla.Update();
                    //lbtnmodalCerrarCaja.Show();
                }
                if (e.CommandName == "eliminar")
                {
                    DAL.MOVIMIENTOS_CUENTAS obj = BLL.MOVIMIENTOS_CUENTAS.getByPk(
                        id_tipo_cuenta, id_grupo_cuenta, id_cuenta, 
                        id_tipo_movimiento, nro_comprobante,
                        Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                    if (obj.ID_PLANILLA == 0)
                    {
                        lblMovimiento.Text = "Esta Seguro de Eliminar el Movimiento...?";
                        ddlTipo_cuenta.SelectedValue = Convert.ToString(obj.ID_TIPO_CUENTA);
                        ddlGrupo_cuenta.SelectedValue = Convert.ToString(obj.ID_GRUPO_CUENTA);
                        ddlPlan_cuenta.SelectedValue = Convert.ToString(obj.ID_CUENTA);
                        ddlTipo_movimiento.SelectedValue = Convert.ToString(obj.ID_TIPO_MOVIMIENTO);
                        txtCaja_.Text = obj.ID_CAJA.ToString();
                        txtNro_comprobante.Text = obj.NRO_COMPROBANTE.ToString();
                        txtFec_movimiento.Text = obj.FECHA_MOVIMIENTO.ToString();
                        txtConcepto.Text = obj.CONCEPTO;
                        txtImporte_movimiento.Text = obj.IMPORTE.ToString();
                        Session["opcionMovimiento"] = 3;
                        //UpdatePanelPlanilla.Update();
                        lbtnMovimiento_ModalPopupExtender.Show();
                    }
                    else
                    {
                        Alerta("No se pueden Eliminar este Movimiento porque el Mismo forma parte de una Planilla de Caja...");
                    }

                    //if (e.CommandName == "contactos")
                    //{
                    //  Response.Redirect(string.Format("Proveedores_contactos.aspx?idEmpresa={0}", e.CommandArgument));
                    //}

                    //UpdatePanelPlanilla.Update();
                    //lbtnNuevo_ModalPopupExtender.Show();
                }
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
                //PanelInfomacion.Update();
            }
        }

        protected void Alerta(string mensaje)
        {
            uPanelMSj.Visible = true;
            divAlerta.Visible = true;
            msj.InnerText = mensaje;
            popUpMSJ.Show();
        }

        protected void gvMovimientos_caja_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovimientos_caja.PageIndex = e.NewPageIndex;
            intPage = gvMovimientos_caja.PageIndex;
            BindListMovimiento();
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {

        }

        protected void btnCancelarMovimiento_Click(object sender, EventArgs e)
        {

        }

        protected void btnConfirmarMovimiento_Click(object sender, EventArgs e)
        {
            int opcion = Convert.ToInt32(Session["opcionMovimiento"]);
            switch (opcion)
            {
                case 1:
                    {
                        AltaMovimiento();
                        break;
                    }
                case 3:
                    {
                        EliminaMovimiento();
                        break;
                    }
            }
        }


        protected void AltaMovimiento()
        {
            string message = string.Empty;
            DAL.MOVIMIENTOS_CUENTAS oMov = new DAL.MOVIMIENTOS_CUENTAS();
            try
            {
                oMov.ID_TIPO_CUENTA = Convert.ToInt32(ddlTipo_cuenta.SelectedValue);
                oMov.ID_GRUPO_CUENTA = Convert.ToInt32(ddlGrupo_cuenta.SelectedValue);
                oMov.ID_CUENTA =
                    Convert.ToInt32(ddlPlan_cuenta.SelectedValue);
                oMov.ID_TIPO_MOVIMIENTO = Convert.ToInt32(ddlTipo_movimiento.SelectedValue);
                oMov.ANIO = DateTime.Today.Year;
                oMov.ID_CAJA = Convert.ToInt32(txtCaja_.Text);
                oMov.NRO_COMPROBANTE = int.Parse(txtNro_comprobante.Text);
                oMov.FECHA_MOVIMIENTO = Convert.ToDateTime(txtFec_movimiento.Text);
                //oMov.FECHA_ACREDITACION = DateTime.Today;
                oMov.CONCEPTO = txtConcepto.Text;
                oMov.IMPORTE = Convert.ToDecimal(txtImporte_movimiento.Text);
                oMov.CONCILIADO = false;
                oMov.PENDIENTE = true;
                oMov.CANCELADO = false;
                oMov.ID_SUCURSAL =
                    Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                BLL.MOVIMIENTOS_CUENTAS.Insert(oMov, Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]));
                lbtnMovimiento_ModalPopupExtender.Hide();
                BindListMovimiento();
                divConfirma.Visible = true;
                msjConfirmar.InnerHtml = "Ok en el Alta del Movimiento...";
                //PanelInfomacion.Update();
            }
            catch (Exception ex)
            {
                lbtnMovimiento_ModalPopupExtender.Hide();
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                //PanelInfomacion.Update();
            }
        }

        protected void EliminaMovimiento()
        {
            string message = string.Empty;
            DAL.MOVIMIENTOS_CUENTAS oMC = new DAL.MOVIMIENTOS_CUENTAS();
            try
            {
                oMC.ID_TIPO_CUENTA = Convert.ToInt32(ddlTipo_cuenta.SelectedValue);
                oMC.ID_GRUPO_CUENTA = Convert.ToInt32(ddlGrupo_cuenta.SelectedValue);
                oMC.ID_CUENTA = Convert.ToInt32(ddlPlan_cuenta.SelectedValue);
                oMC.ID_TIPO_MOVIMIENTO = Convert.ToInt32(ddlTipo_movimiento.SelectedValue);
                oMC.NRO_COMPROBANTE = int.Parse(txtNro_comprobante.Text);
                oMC.ID_CAJA = int.Parse(txtCaja_.Text);
                oMC.ID_SUCURSAL = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                BLL.MOVIMIENTOS_CUENTAS.Delete_Movimiento(oMC);
                lbtnMovimiento_ModalPopupExtender.Hide();
                BindListMovimiento();
                divConfirma.Visible = true;
                msjConfirmar.InnerHtml = "Ok en La Eliminacion del Movimiento...";
                //PanelInfomacion.Update();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void lbtnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }
    }
}