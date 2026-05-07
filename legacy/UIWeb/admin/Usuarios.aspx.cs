using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UIWeb.FE;

namespace UIWeb.admin
{
    public partial class Usuarios : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            divError.Visible = false;
            if (Request.QueryString["id_sucursal"] == null)
                Response.Redirect("Empresas.aspx");

            
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            if (!IsPostBack)
            {

                DAL.SUCURSALES objSucursal = DAL.SUCURSALES.getByPk(int.Parse(Request.QueryString["idSucursal"]));
                DAL.EMPRESA objEmpresa = DAL.EMPRESA.getByPk(objSucursal.ID, objSucursal.ID_EMPRESA, objSucursal.ID);

                lblEmpresa.InnerHtml = string.Format("Empresa: {0} ({1}) - Sucursal: {2} ({3})",
                    objEmpresa.RAZON_SOCIAL, objEmpresa.NOMBRE_FANTASIA,
                    objSucursal.RAZON_SOCIAL, objSucursal.NOMBRE);
                CargarCombos();
                fillUsuarios();
            }

        }

        protected void fillUsuarios()
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
            List<DAL.USUARIOS> lst = BLL.USUARIOS.read(id_empresa, id_sucursal);
            gvUsuarios.DataSource = lst;
            gvUsuarios.DataBind();
            if (lst.Count > 0)
            {
                gvUsuarios.UseAccessibleHeader = true;
                gvUsuarios.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            uPanelCliente.Update();

        }

        protected void gvUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //Literal txtCondIva = (Literal)e.Row.FindControl("txtCondIva");
                    Literal txtDomicilio = (Literal)e.Row.FindControl("txtDomicilio");
                    LinkButton lbtnDesactivar = (LinkButton)e.Row.FindControl("lbtnDesactivar");
                    LinkButton lbtnActivar = (LinkButton)e.Row.FindControl("lbtnActivar");

                    DAL.USUARIOS obj = (DAL.USUARIOS)e.Row.DataItem;
                    if (obj.ACTIVO)
                    {
                        lbtnActivar.Visible = false;
                        lbtnDesactivar.Visible = true;
                    }
                    else
                    {
                        lbtnActivar.Visible = true;
                        lbtnDesactivar.Visible = false;
                    }
                    //txtCondIva.Text = string.Format("{0} - CUIT: {1}", obj.CONDICION_IVA_NOMBRE, obj.CUIT);
                    //txtProvincia.Text = obj.PROVINCIA_NOMBRE;
                }
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvUsuarios.PageSize * gvUsuarios.PageIndex);
            try
            {

                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);


                if (e.CommandName == "Page")
                    return;

                int ID = Convert.ToInt32(gvUsuarios.DataKeys[indicePaginado].Values["id"]);
                if (e.CommandName == "editar")
                {
                    hID.Value = ID.ToString();
                    DAL.USUARIOS obj = BLL.USUARIOS.getByPk(ID, id_empresa, id_sucursal);

                    txtApellido.Text = obj.APELLIDO;
                    txtNombre.Text = obj.NOMBRE;
                    txtDomicilio.Text = obj.DOMICILIO;
                    txtCel.Text = obj.CEL;
                    txtMail.Text = obj.MAIL;
                    ddlRol.SelectedValue = obj.ROL.ToString();
                    txtMail.Text = obj.USUARIO;
                    //uPanelCliente.Update();
                    uPanelCliente.Update();
                    lbtnNuevo_ModalPopupExtender.Show();
                }
                if (e.CommandName == "desactivar")
                {
                    BLL.USUARIOS.activaDesactiva(ID, false, id_empresa, id_sucursal);
                    fillUsuarios();
                }
                if (e.CommandName == "activar")
                {
                    BLL.USUARIOS.activaDesactiva(ID, true, id_empresa, id_sucursal);
                    fillUsuarios();
                }

                if (e.CommandName == "cambiarpass")
                {
                    lblTituloFormModal.Text = "CAMBIO DE PASSWORD...";
                    hID.Value = ID.ToString();
                    tbPassword.Focus();
                    lbtnCambiaPass.Show();
                    uPanelCliente.Update();
                }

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
            uPanelCliente.Update();
            lbtnNuevo_ModalPopupExtender.Hide();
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
                    obj.APELLIDO = txtApellido.Text.Trim().ToUpper();
                    obj.NOMBRE = txtNombre.Text.Trim().ToUpper();
                    obj.CEL = txtCel.Text.Trim().ToUpper();
                    obj.MAIL = txtMail.Text.Trim().ToLower();
                    obj.FECHA_ALTA = DateTime.Now;
                    obj.ROL = Convert.ToInt32(ddlRol.SelectedValue);
                    obj.USUARIO = txtMail.Text.Trim().ToLower();
                    obj.DOMICILIO = txtDomicilio.Text.Trim().ToUpper();
                    obj.PASS = txtPass.Text;
                    //DAL.SUCURSALES objSucursal = DAL.SUCURSALES.getByPk(id_empresa, id_sucursal);
                    obj.ID_EMPRESA = id_empresa;
                    obj.ID_SUCURSAL = id_sucursal;

                    BLL.USUARIOS.insert(obj);
                }
                else
                {
                    obj.ID = int.Parse(hID.Value);
                    obj.APELLIDO = txtApellido.Text.Trim().ToUpper();
                    obj.NOMBRE = txtNombre.Text.Trim().ToUpper();
                    obj.CEL = txtCel.Text.Trim().ToUpper();
                    obj.MAIL = txtMail.Text.Trim().ToUpper();
                    obj.ROL = Convert.ToInt32(ddlRol.SelectedValue);
                    obj.USUARIO = txtMail.Text.Trim().ToLower();
                    obj.DOMICILIO = txtDomicilio.Text.Trim().ToUpper();
                    obj.ID_EMPRESA = id_empresa;
                    obj.ID_SUCURSAL = id_sucursal;

                    BLL.USUARIOS.update(obj);
                }

                fillUsuarios();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void CargarCombos()
        {
            ddlRol.DataTextField = "descripcion";
            ddlRol.DataValueField = "id_rol";
            ddlRol.DataSource = BLL.USUARIOS.readRoles(0);
            ddlRol.DataBind();
        }


        private void clean()
        {
            try
            {
                txtApellido.Text = string.Empty;
                txtNombre.Text = string.Empty;
                txtMail.Text = string.Empty;
                txtCel.Text = string.Empty;
                txtDomicilio.Text = string.Empty;
                ddlRol.SelectedIndex = 0;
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
            lbtnNuevo_ModalPopupExtender.Show();
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {
            clean();
            uPanelCliente.Update();
            lbtnNuevo_ModalPopupExtender.Hide();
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
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                int id = int.Parse(hID.Value);
                BLL.USUARIOS.NuevaPassword(tbPassword.Text, id, id_empresa, id_sucursal);
                lblTituloFormModal.Text = "CAMBIO DE PASSWORD REALIZADO...";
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
            lbtnNuevo_ModalPopupExtender.Hide();
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            try
            {
                DAL.SUCURSALES objSucursal = DAL.SUCURSALES.getByPk(
int.Parse(Request.QueryString["idSucursal"]));
                Response.Redirect(string.Format(
                    "Sucursales.aspx?idEmpresa={0}",
                    objSucursal.ID_EMPRESA));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}