using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Medios_de_pago : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                fillMedios();
            }

        }

        protected void fillMedios()
        {
            gvMedios.DataSource = DAL.TB_MEDIOS_PAGO.read();
            gvMedios.DataBind();
            //uPanelCliente.Update();
        }

        protected void gvMedios_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lbtnActivar = (LinkButton)e.Row.FindControl("lbtnActivar");
                    LinkButton lbtnDesactivar = (LinkButton)e.Row.FindControl("lbtnDesactivar");
                    LinkButton lbtnPorDefecto = (LinkButton)e.Row.FindControl("lbtnPorDefecto");
                    LinkButton lbtnNoDefecto = (LinkButton)e.Row.FindControl("lbtnNoDefecto");
                    DAL.TB_MEDIOS_PAGO obj = (DAL.TB_MEDIOS_PAGO)e.Row.DataItem;
                    if (obj.ACTIVA)
                    {
                        lbtnActivar.Visible = false;
                        lbtnDesactivar.Visible = true;
                    }
                    else
                    {
                        lbtnActivar.Visible = true;
                        lbtnDesactivar.Visible = false;
                    }
                    if (obj.POR_DEFECTO)
                    {
                        lbtnPorDefecto.Visible = true;
                        lbtnNoDefecto.Visible = false;
                    }
                    else
                    {
                        lbtnPorDefecto.Visible = false;
                        lbtnNoDefecto.Visible = true;
                    }
                    DropDownList ddListTipoMov = (DropDownList)e.Row.FindControl("ddListTipoMov");
                    ddListTipoMov.SelectedIndex =
                        ddListTipoMov.Items.IndexOf(ddListTipoMov.Items.FindByValue(obj.ID_TIPO_PAGO.ToString()));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void gvMedios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvMedios.PageSize * gvMedios.PageIndex);
            try
            {
                if (e.CommandName == "Page")
                    return;

                int ID = Convert.ToInt32(gvMedios.DataKeys[indicePaginado].Values["id"]);
                if (e.CommandName == "editar")
                    uPanelCliente.Update();
                if (e.CommandName == "desactivar")
                {
                    DAL.TB_MEDIOS_PAGO.activaDesactiva(ID, false);
                    fillMedios();
                }
                if (e.CommandName == "activar")
                {//
                    DAL.TB_MEDIOS_PAGO.activaDesactiva(ID, true);
                    fillMedios();
                }
                if (e.CommandName == "por_defecto")
                {
                    DAL.TB_MEDIOS_PAGO.activapordefecto(ID, false);
                    fillMedios();
                }
                if (e.CommandName == "no_defecto")
                {
                    DAL.TB_MEDIOS_PAGO.activapordefecto(ID, true);
                    fillMedios();
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //txtError.InnerText = ex.Message;
                //divError.Visible = true;
            }
        }

        protected void btnCancelarModal_Click(object sender, EventArgs e)
        {
            clean();
            uPanelCliente.Update();
            //lbtnNuevo_ModalPopupExtender.Hide();
        }

        protected void btnCrearCliente_Click(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                DAL.USUARIOS obj;
                if (hID.Value == string.Empty)
                    obj = new DAL.USUARIOS();
                else
                    obj = DAL.USUARIOS.getByPk(Convert.ToInt32(hID.Value), id_empresa, id_sucursal);
                if (hID.Value == string.Empty)
                {
                    obj.ID = 0;
                    obj.ACTIVO = true;
                    //obj.APELLIDO = txtApellido.Text.Trim().ToUpper();
                    //obj.NOMBRE = txtNombre.Text.Trim().ToUpper();
                    //obj.CEL = txtCel.Text.Trim().ToUpper();
                    //obj.MAIL = txtMail.Text.Trim().ToUpper();
                    //obj.FECHA_ALTA = DateTime.Now;
                    //obj.ROL = Convert.ToInt32(ddlRol.SelectedValue);
                    //obj.USUARIO = txtUsuario.Text.Trim().ToUpper();
                    //obj.DOMICILIO = txtDomicilio.Text.Trim().ToUpper();
                    //obj.PASS = txtPass.Text;
                    BLL.USUARIOS.insert(obj);
                }
                else
                {
                    obj.ID = int.Parse(hID.Value);
                    //obj.APELLIDO = txtApellido.Text.Trim().ToUpper();
                    //obj.NOMBRE = txtNombre.Text.Trim().ToUpper();
                    //obj.CEL = txtCel.Text.Trim().ToUpper();
                    //obj.MAIL = txtMail.Text.Trim().ToUpper();
                    //obj.ROL = Convert.ToInt32(ddlRol.SelectedValue);
                    //obj.USUARIO = txtUsuario.Text.Trim().ToUpper();
                    //obj.DOMICILIO = txtDomicilio.Text.Trim().ToUpper();
                    BLL.USUARIOS.update(obj);
                }

                //fillUsuarios();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void CargarCombos()
        {
            //ddlRol.DataTextField = "descripcion";
            //ddlRol.DataValueField = "id_rol";
            //ddlRol.DataSource = BLL.USUARIOS.readRoles(0);
            //ddlRol.DataBind();
        }


        private void clean()
        {
            try
            {
                //txtApellido.Text = string.Empty;
                //txtNombre.Text = string.Empty;
                //txtMail.Text = string.Empty;
                //txtCel.Text = string.Empty;
                //txtDomicilio.Text = string.Empty;
                //txtUsuario.Text = string.Empty;
                //ddlRol.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
        protected void lbtnNuevo_Click(object sender, EventArgs e)
        {
            clean();
            hID.Value = "0";
            uPanelCliente.Update();
            //lbtnNuevo_ModalPopupExtender.Show();
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {
            clean();
            uPanelCliente.Update();
            //lbtnNuevo_ModalPopupExtender.Hide();
        }

        //protected void Button1_ServerClick(object sender, EventArgs e)
        //{
        //  clean();
        //  uPanelCliente.Update();
        //  lbtnNuevo_ModalPopupExtender.Hide();
        //}

        protected void cmdConfirmaPassword_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(hID.Value);
                //BLL.USUARIOS.NuevaPassword(tbPassword.Text, id);
                //lblTituloFormModal.Text = "CAMBIO DE PASSWORD REALIZADO...";
                uPanelCliente.Update();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void cmdClose_Click(object sender, EventArgs e)
        {
            clean();
            uPanelCliente.Update();
            //lbtnNuevo_ModalPopupExtender.Hide();
        }

        protected void btnAceptar_ServerClick(object sender, EventArgs e)
        {

        }

        protected void Button2_ServerClick(object sender, EventArgs e)
        {

        }
    }
}