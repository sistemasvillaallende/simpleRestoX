using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            //if (ValidaLicencia() <= 1)
            //{
            if (!IsPostBack)
            {
                txtPass.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + btnLogIn.UniqueID + "','')");

                if (Request.QueryString["cerrar"] != null)
                {
                    Session.Abandon();
                }
                txtUser.Focus();
            }
            //}
            //
            string var = Request.Params["__EVENTARGUMENT"];
            if (var == "Confirma")
                divConfirma.Visible = false;
            if (var == "Alerta")
            {
                divConfirma.Visible = false;
                divError.Visible = false;
            }
        }
        //
        protected int ValidaLicencia()
        {
            string mensaje = string.Empty;
            int licencia = 0;
            licencia = Library.Util.Licencia(out mensaje);

            switch (licencia)
            {
                case 0:
                    break;
                case 1:
                    divError.Visible = true;
                    lblErrorMensaje.InnerHtml = mensaje;
                    divLogIn.Visible = false;
                    txtUser.Focus();
                    break;
                case 2:
                    divError.Visible = true;
                    lblErrorMensaje.InnerHtml = mensaje;
                    divLogIn.Visible = false;
                    //txtUsuario.Focus();
                    break;
                default:
                    break;
            }
            return licencia;
        }
        //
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
                //HttpCookie cookie = new HttpCookie("UserSimpleResto");
                //cookie["Id"] = obj.ID.ToString();
                //cookie["usuario"] = obj.USUARIO.ToString();
                //cookie["id_caja"] = 1.ToString();
                //cookie["ID_EMPRESA"] = "1"; //obj.ID_EMPRESA.ToString();
                //cookie["ID_SUCURSAL"] = "1";// obj.ID_SUCURSAL.ToString();
                //cookie.Expires = DateTime.Now.AddDays(1);
                //Response.Cookies.Add(cookie);


                this.Response.Cookies.Add(new HttpCookie("UserSimpleResto")
                {
                    ["administrador"] = "1",
                    ["nombre"] = "prueba",
                    ["apellido"] = "prueba",
                    ["cuit"] = "20225378232",
                    ["Id"] = obj.ID.ToString(),
                    ["id_empresa"] = "1",
                    ["id_sucursal"] = "1",
                    ["id_caja"] = 1.ToString(),
                    ["usuario"] = obj.USUARIO.ToString(),
                    ["SesionHash"] = "6A6764776575367953635830595561576F747536664351783243673D",
                    ["lstPermisos"] = "SOY ADMIN",
                    Expires = DateTime.Now.AddDays(1000.0)
                });
                                             

                //id_empresa = int.Parse(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
                //id_sucursal = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);

                switch (obj.ROL)
                {
                    case 1:
                        if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta(id_empresa, id_sucursal) == false)
                            Response.Redirect("Back/apertura_caja.aspx");
                        else
                            Response.Redirect("Back/index.aspx");
                        break;
                    case 2:
                        if (BLL.PLANILLA_CAJA.Valida_Existe_Caja_Abierta(id_empresa, id_sucursal) == false)
                            Response.Redirect("Back/apertura_caja.aspx");
                        else
                            Response.Redirect("Back/index.aspx");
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
            if (ValidaLicencia() <= 10000)
            {
                divError.Visible = false;
                lblErrorMensaje.InnerHtml = string.Empty;
                divLogIn.Visible = true;
                txtUser.Focus();
            }

        }
    }
}