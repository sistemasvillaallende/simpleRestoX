using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.admin
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogIn_ServerClick(object sender, EventArgs e)
        {
            int id_empresa = 1;
            int id_sucursal = 1;
            DAL.USUARIOS obj = BLL.USUARIOS.valida(txtUser.Value, txtPass.Value, id_empresa, id_sucursal);
            //AFIP.demo();
            //resultado = (txtUser.Text.ToUpper() == "MANUEL") ? true : false;
            if (obj == null)
            {
                lblErrorLogin.Text = "Usuario o contraseña inválida, por favor vuelva a intentarlo...";
                txtPass.Focus();
            }
            else
            {
                //Por defecto pongo un variable de session con id_caja = 1
                //Session["id_caja"] = "1";
                //
                HttpCookie cookie = new HttpCookie("UserSimpleResto");
                cookie["Id"] = obj.ID.ToString();
                cookie["usuario"] = obj.USUARIO.ToString();
                cookie["id_caja"] = 1.ToString();
                cookie["ID_EMPRESA"] = obj.ID_EMPRESA.ToString();
                cookie["ID_SUCURSAL"] = obj.ID_SUCURSAL.ToString();
                cookie.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Add(cookie);
                id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                switch (obj.ROL)
                {
                    case 1:
                        if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta(id_empresa, id_sucursal) == false)
                            Response.Redirect("Back/apertura_caja.aspx");
                        else
                        {
                            Response.Redirect("Back/index.aspx");
                        }
                        break;
                    case 2:
                        if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta(id_empresa, id_sucursal) == false)
                            Response.Redirect("Back/apertura_caja.aspx");
                        else
                        {
                            Response.Redirect("Back/index.aspx");
                        }
                        break;
                    case 3:
                        //if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta() == true)
                        Response.Redirect("Secure/Mesas.aspx");
                        //else
                        //{
                        //  msjConfirmar.InnerHtml = "No hay una Caja Abierta, Por Favor consulte con el Cajero...";
                        //  divConfirma.Visible = true;
                        //  PanelInfomacion.Update();
                        //}
                        break;
                    default:
                        break;
                }
            }
        }

        protected void btnOkError_Click(object sender, EventArgs e)
        {

        }
    }
}