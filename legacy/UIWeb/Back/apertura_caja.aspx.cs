using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class apertura_caja : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                lbtnConfirmar.Attributes.Add("onKeyPress", "javascript:if (event.keyCode == 13) __doPostBack('" + lbtnConfirmar.UniqueID + "','')");

                if (Request.QueryString["cerrar"] != null)
                {
                    Session.Abandon();
                }
                txtHora_apertura.Focus();
                CargarCombos();

            }

            string var = Request.Params["__EVENTARGUMENT"];
            if (var == "Confirma")
                divConfirma.Visible = false;
            if (var == "Alerta")
            {
                divConfirma.Visible = false;
                divError.Visible = false;
            }
            //
            SeteoCaja();
            //
        }
        //
        protected void CargarCombos()
        {
            ddlTurno.DataTextField = "descripcion";
            ddlTurno.DataValueField = "id_turno";
            ddlTurno.DataSource = BLL.PLANILLA_CAJA.ListTurnos(0);
            ddlTurno.DataBind();
        }
        private void SeteoCaja()
        {
            TimeSpan hora;
            DateTime h;
            h = Convert.ToDateTime(DateTime.Now.ToString());
            hora = new TimeSpan(h.Hour, h.Minute, 0);
            txtId_planilla.Text = "0";
            txtFecha_planilla.Text = DateTime.Now.ToString();
            txtUsuario.Text = Request.Cookies["UserSimpleResto"]["usuario"].ToString();
            txtMonto_fijo.Text = "0";
            txtHora_apertura.Text = hora.ToString();
            ddlCaja.Focus();
        }
        //
        protected void lbtnConfirmar_Click(object sender, EventArgs e)
        {

            string message = string.Empty;
            DAL.PLANILLA_CAJA oPla = new DAL.PLANILLA_CAJA();
            TimeSpan hora;
            DateTime h;
            try
            {
                //Boton confirma
                oPla.ID_PLANILLA = int.Parse(txtId_planilla.Text);
                oPla.ID_CAJA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_caja"]);
                //oPla.ID_CAJA = Convert.ToInt32(ddlCaja.SelectedValue);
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
                oPla.ESTADO = 1;
                oPla.ID_TURNO = Convert.ToInt16(ddlTurno.SelectedValue);
                oPla.ID_SUCURSAL = int.Parse(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                BLL.PLANILLA_CAJA.Apertura_caja(oPla);
                //divConfirma.Visible = true;
                //msjConfirmar.InnerHtml = "Ok en el la Apertura de Caja Habilitada...";
                //PanelInfomacion.Update(); 
                Response.Redirect("../Back/index.aspx");
            }
            catch (Exception ex)
            {
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                PanelInfomacion.Update();
            }


        }

        protected void lbtnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("../Back/index.aspx");
        }

        protected void lbtnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../Back/index.aspx");
        }
    }
}