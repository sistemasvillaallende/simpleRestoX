using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Plan_cuentas : System.Web.UI.Page
    {

        #region Declaracion de Variables y Objetos
        //bool ok = false;
        //int intPageSize = 6;
        int intPage = 0;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                CargarCombos();
            }
            BindList();
        }

        protected void CargarCombos()
        {
            ddlTipo_cuenta.DataTextField = "descripcion";
            ddlTipo_cuenta.DataValueField = "id_tipo_cuenta";
            ddlTipo_cuenta.DataSource = BLL.PLAN_CUENTAS.ListTipos_cuenta(0);
            ddlTipo_cuenta.DataBind();

            ddlGrupo_cuenta.DataTextField = "descripcion";
            ddlGrupo_cuenta.DataValueField = "id_grupo_cuenta";
            ddlGrupo_cuenta.DataSource = BLL.PLAN_CUENTAS.ListGrupo_cuenta(0,
                int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            ddlGrupo_cuenta.DataBind();

            //ddlOperacion.DataTextField = "descripcion";
            //ddlOperacion.DataValueField = "id_tipo_operacion";
            //ddlOperacion.DataSource = BLL.Tipo_operacionB.listTipo_operacion(0);
            //ddlOperacion.DataBind();
        }

        protected void gvPlanCuentas_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#FFCC80'");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF'");

                DAL.PLAN_CUENTAS oPlan_cuenta = (DAL.PLAN_CUENTAS)e.Row.DataItem;
                Label lblTipo_cuenta = (Label)e.Row.FindControl("lblTipo_cuenta");


                switch (oPlan_cuenta.ID_TIPO_CUENTA)
                {
                    case 1:
                        {
                            lblTipo_cuenta.CssClass = "btn btn-success";
                            break;
                        }
                    case 2:
                        {
                            lblTipo_cuenta.CssClass = "btn btn-danger";
                            break;
                        }
                    default:
                        lblTipo_cuenta.CssClass = "btn btn-warning";
                        break;
                }

                lblTipo_cuenta.Text = oPlan_cuenta.TIPO_CUENTA;

                Label lblGrupo = (Label)e.Row.FindControl("lblGrupo");
                lblGrupo.Text = oPlan_cuenta.GRUPO_CUENTA;

                Label lblCuenta = (Label)e.Row.FindControl("lblCuenta");
                lblCuenta.Text = oPlan_cuenta.CUENTA;


                Label lblAnio = (Label)e.Row.FindControl("lblAnio");
                lblAnio.Text = Convert.ToString(oPlan_cuenta.ANIO);

                //= 0 ? 0 : oPlan_cuenta.ANIO.ToString();
                //oEmp.cod_cargo > 0 ? oEmp.cod_cargo : 0)

                CheckBox chkActivo = (CheckBox)e.Row.FindControl("chkActivo");
                chkActivo.Checked = Convert.ToBoolean(oPlan_cuenta.ACTIVO);

                //Label lblCuenta = (Label)e.Row.FindControl("lblCuenta");
                //lblCuenta.Text = oPlan_cuenta.TIPO_CUENTA.DESCRIPCION;

            }
        }

        protected void gvPlanCuentas_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvPlanCuentas.PageSize * gvPlanCuentas.PageIndex);
            int id_tipo_cuenta = 0;
            int id_grupo_cuenta = 0;
            int id_cuenta = 0;
            int anio = 0;
            try
            {
                if (e.CommandName == "Page")
                    return;

                id_tipo_cuenta = Convert.ToInt32(gvPlanCuentas.DataKeys[indicePaginado].Values["id_tipo_cuenta"]);
                id_grupo_cuenta = Convert.ToInt32(gvPlanCuentas.DataKeys[indicePaginado].Values["id_grupo_cuenta"]);
                id_cuenta = Convert.ToInt32(gvPlanCuentas.DataKeys[indicePaginado].Values["id_cuenta"]);
                anio = Convert.ToInt32(gvPlanCuentas.DataKeys[indicePaginado].Values["anio"]);

                if (e.CommandName == "editar")
                {
                    hID.Value = ID.ToString();
                    DAL.PLAN_CUENTAS obj = BLL.PLAN_CUENTAS.getByPk(id_tipo_cuenta, 
                        id_grupo_cuenta, id_cuenta, anio,
                        int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                    ddlTipo_cuenta.SelectedValue = Convert.ToString(obj.ID_TIPO_CUENTA);
                    ddlGrupo_cuenta.SelectedValue = Convert.ToString(obj.ID_GRUPO_CUENTA);
                    txtAnio.Text = obj.ANIO.ToString();
                    hId_cuenta.Value = Convert.ToString(obj.ID_CUENTA);
                    txtDescripcion.Text = obj.CUENTA;
                    chkCuenta_activa.Checked = Convert.ToBoolean(obj.ACTIVO);
                    txtDescripcion.Focus();
                    //uPanelCliente.Update();
                    lbtnNuevo_ModalPopupExtender.Show();
                }
                if (e.CommandName == "eliminar")
                {
                    BLL.PLAN_CUENTAS.deletePlan(id_tipo_cuenta, id_grupo_cuenta, 
                        id_cuenta, anio,
                        int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                    BindList();
                }
                //uPanelCliente.Update();
                //lbtnNuevo_ModalPopupExtender.Show();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }


        protected void btnCancelarModal_Click(object sender, EventArgs e)
        {
            clean();
            lbtnNuevo_ModalPopupExtender.Hide();
        }

        protected void lbtnNuevo_Click(object sender, EventArgs e)
        {
            clean();
            hID.Value = string.Empty;
            hId_cuenta.Value = "0";
            ddlTipo_cuenta.Focus();
            lbtnNuevo_ModalPopupExtender.Show();
        }

        private void clean()
        {
            try
            {
                ddlGrupo_cuenta.SelectedIndex = 0;
                ddlTipo_cuenta.SelectedIndex = 0;
                txtDescripcion.Text = string.Empty;

            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {

        }

        protected void btnCrearPlan_Click(object sender, EventArgs e)
        {
            DAL.PLAN_CUENTAS oPC = new DAL.PLAN_CUENTAS();
            string message = string.Empty;
            try
            {
                oPC.ID_GRUPO_CUENTA = Convert.ToInt32(ddlGrupo_cuenta.SelectedValue);
                oPC.ID_TIPO_CUENTA = Convert.ToInt32(ddlTipo_cuenta.SelectedValue);
                oPC.ID_CUENTA = Convert.ToInt32(hId_cuenta.Value);
                oPC.DESCRIPCION = txtDescripcion.Text;
                oPC.ANIO = Convert.ToInt16(txtAnio.Text);
                oPC.ACTIVO = Convert.ToInt16(chkCuenta_activa.Checked);
                oPC.FECHA_ALTA = DateTime.Now;
                oPC.ID_SUCURSAL = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                //DateTime.Now.ToShortDateString();
                //oPC.Usuario = Convert.ToInt32(Request.Cookies["UserSimpleERP"]["Id"]);
                //if (hID.Value == string.Empty)

                if (hId_cuenta.Value == "0")
                {
                    if (BLL.PLAN_CUENTAS.ValidaDescripcion(oPC) == 0)
                        BLL.PLAN_CUENTAS.insertPlan_Cuentas(oPC,
                            int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                    else
                        message = "Ya Existe una Descripcion para esta Cuenta...";

                }
                else
                    BLL.PLAN_CUENTAS.updateDescripcion(oPC, oPC.ID_TIPO_CUENTA, 
                        oPC.ID_GRUPO_CUENTA, oPC.ID_CUENTA, oPC.ANIO,
                        int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                BindList();
            }
            catch (Exception ex)
            {
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                throw;
            }
        }


        protected void gvPlanCuentas_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPlanCuentas.PageIndex = e.NewPageIndex;
            intPage = gvPlanCuentas.PageIndex;
            BindList();
        }

        protected void BindList()
        {
            gvPlanCuentas.DataSource = BLL.PLAN_CUENTAS.read(0,
                int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
            gvPlanCuentas.DataBind();
        }

        protected void btnCloseModal_plan_cta_ServerClick(object sender, EventArgs e)
        {

        }

        protected void btnCancela_plan_Click(object sender, EventArgs e)
        {
            lbtnPlan_cta_ModalPopupExtender.Hide();
        }

        protected void btnAceptar_plan_Click(object sender, EventArgs e)
        {

            string message = string.Empty;
            try
            {
                BLL.PLAN_CUENTAS.nuevoPlanCta(int.Parse(txtAnio_anterior.Text), 
                    int.Parse(txtAnio_plan.Text),
                    int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                lbtnPlan_cta_ModalPopupExtender.Hide();
                BindList();
            }
            catch (Exception ex)
            {
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                throw;
            }

        }

        protected void lbtNuevo_plan_cta_Click(object sender, EventArgs e)
        {
            txtAnio_anterior.Focus();
            lbtnPlan_cta_ModalPopupExtender.Show();
        }

        protected void lbtActiva_plan_cta_Click(object sender, EventArgs e)
        {
            txtAnio_activar.Focus();
            lbtnActivaPlan_cta_ModalPopupExtender.Show();
        }


        protected void btnCloseModal_Activa_plan_cta_ServerClick(object sender, EventArgs e)
        {


        }

        protected void btnCancela_activar_plan_Click(object sender, EventArgs e)
        {

        }


        protected void btnAceptar_activar_plan_Click(object sender, EventArgs e)
        {
            string message = string.Empty;
            short activar = 0;
            try
            {

                if (chkActivar.Checked) activar = 1;
                if (chkDesactivar.Checked) activar = 0;

                BLL.PLAN_CUENTAS.ActivarPlan(int.Parse(txtAnio_activar.Text), activar,
                    int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                lbtnActivaPlan_cta_ModalPopupExtender.Hide();
                BindList();
            }
            catch (Exception ex)
            {
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                throw;
            }
        }

        protected void lbtnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }
    }
}