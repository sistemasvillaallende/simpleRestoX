using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.MP
{
    public partial class Back : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                divError.Visible = false;
                divOk.Visible = false;
                int id = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.USUARIOS objUsu = BLL.USUARIOS.getByPk(id, id_empresa, id_sucursal);
                if (objUsu != null)
                {
                    lblUsuarioDerecha.InnerText = objUsu.USUARIO;
                    lblUsuarioDerecha2.InnerText = string.Format("{0} {1}", objUsu.NOMBRE, objUsu.APELLIDO);
                    lblUsuarioIzquierda.InnerText = string.Format("{0} {1}", objUsu.NOMBRE, objUsu.APELLIDO);

                    DDLComandaElectronica.DataValueField = "ID_COCINA";
                    DDLComandaElectronica.DataTextField = "DESCRIPCION";
                    DDLComandaElectronica.DataSource = DAL.COCINAS.read(id_empresa, id_sucursal);                        
                    DDLComandaElectronica.DataBind();
                    switch (objUsu.ROL)
                    {
                        case 1:
                            mnuAdministrador.Visible = false;
                            mnuCamarero.Visible = true;
                            mnuAdministracion.Visible = true;
                            mnuCompra.Visible = true;
                            divSideBar.Visible = true;
                            divSideBarCajero.Visible = false;
                            break;
                        case 2:
                            mnuAdministrador.Visible = false;
                            mnuCamarero.Visible = true;
                            mnuAdministracion.Visible = true;
                            divSideBar.Visible = false;
                            divSideBarCajero.Visible = true;
                            break;
                        case 3:
                            mnuAdministrador.Visible = false;
                            mnuCamarero.Visible = true;
                            mnuAdministracion.Visible = false;
                            divSideBar.Visible = false;
                            divSideBarCajero.Visible = false;
                            break;
                        default:
                            break;
                    }

                }
                else
                    Response.Redirect("../index.aspx");
            }
        }

        protected void btnOkError_Click(object sender, EventArgs e)
        {
            divError.Visible = false;
            divLogIn.Visible = true;
        }

        protected void btnIngresar_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(Request.Cookies["UserSimpleERP"]["Id"]);
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                int control = BLL.USUARIOS.cambioPass(txtOldPass.Value, txtNewPass2.Value, id, id_empresa, id_sucursal);
                if (control > 0)
                {
                    divOk.Visible = true;
                    divLogIn.Visible = false;
                }
                else
                {
                    divError.Visible = true;
                    lblError.InnerText = "La contraseña no se pudo cambiar verifique los datos ingresados";
                    divLogIn.Visible = false;
                }
            }
            catch (Exception ex)
            {
                divError.Visible = true;
                lblError.InnerText = ex.Message;
                divLogIn.Visible = false;
            }
        }

        protected void btnCarrito_ServerClick(object sender, EventArgs e)
        {
            if (Request.QueryString["idVenta"] != null && Request.QueryString["Mesa"] != null)
            {
                Response.Redirect(string.Format("Mesas.aspx?idVta={0}&Mesa={1}", Request.QueryString["idVenta"],
                    Request.QueryString["Mesa"]));
            }
        }

        protected void btnCerrarSesion_ServerClick(object sender, EventArgs e)
        {
            Response.Cookies["UserSimpleERP"].Expires = DateTime.Now.AddDays(-1d);
            Response.Redirect("../index.aspx");
        }

        protected void btnComandaElectronica_Click(object sender, EventArgs e)
        {
            try
            {
                int id_cocina = Convert.ToInt32(DDLComandaElectronica.SelectedItem.Value);
                Response.Redirect(string.Format("../Back/ComandaElectronica.aspx?idCocina={0}", id_cocina));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}