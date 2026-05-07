using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class MesasConfig : System.Web.UI.Page
    {

        protected override void OnInit(EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                    hIdSalon.Value = Request.QueryString["id"].ToString();
                else
                    hIdSalon.Value = "1";
                fillMesas();
                fillSalones();
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {


        }
        [WebMethod]
        public static string ActualizaPosicion(string idMesa, string posicionNueva, int id_empresa, int id_sucursal)
        {
            BLL.MESAS.updatePosicion(int.Parse(idMesa), int.Parse(posicionNueva), id_empresa, id_sucursal);
            return "OK";

        }
        [WebMethod]
        public static string validaDisponibilidad(string idMesa, string idSalon)
        {
            DAL.MESAS obj = BLL.MESAS.getByNroMesa(int.Parse(idMesa), int.Parse(idSalon));
            if (obj != null)
                return "NO";
            else
                return "OK";
        }
        [WebMethod]
        public static string eliminar(string id, int id_empresa, int id_sucursal)
        {
            try
            {
                BLL.MESAS.delete(Convert.ToInt32(id), id_empresa, id_sucursal);
                return "OK";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        [WebMethod]
        public static string ocultar(string id, int id_empresa, int id_sucursal)
        {
            try
            {
                BLL.MESAS.ocultar(Convert.ToInt32(id), id_empresa, id_sucursal);
                return "OK";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fillSalones()
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                divSalones.Controls.Clear();
                List<DAL.SALONES> lst = BLL.SALONES.read(id_empresa, id_sucursal);
                int id = int.Parse(hIdSalon.Value);
                foreach (DAL.SALONES item in lst)
                {
                    if (item.ID == id)
                    {
                        divSalones.Controls.Add(new LiteralControl(
                            string.Format("<li class=\"active\"><a class=\"dropdown-toggle\" data-toggle=\"dropdown\" href=\"javascript:;\" aria-expanded=\"true\">{0}&nbsp;<span class=\"fa fa-caret-down\"></span></a>", item.NOMBRE)));
                        divSalones.Controls.Add(new LiteralControl("<ul class=\"dropdown-menu\">"));
                        divSalones.Controls.Add(new LiteralControl("<li role=\"presentation\">"));
                        divSalones.Controls.Add(new LiteralControl("<a role=\"menuitem\" tabindex=\"-1\""));
                        divSalones.Controls.Add(new LiteralControl(string.Format("href =\"javascript:;\" onclick='editSalon({0}, \"{1}\");'>Editar</a></li>",
                            item.ID, item.NOMBRE)));
                        if (item.ID != 1)
                            divSalones.Controls.Add(new LiteralControl(string.Format("<li role=\"presentation\"><a role=\"menuitem\" tabindex=\"-1\" href=\"javascript:;\" onclick='eliminaSalon();'>Eliminar</a></li>")));
                        divSalones.Controls.Add(new LiteralControl("</ul></li>"));
                    }
                    else
                    {
                        divSalones.Controls.Add(new LiteralControl(
                            string.Format("<li><a href=\"MesasConfig.aspx?id={0}\">{1}</a></li>", item.ID, item.NOMBRE)));
                    }
                }
                divSalones.Controls.Add(new LiteralControl("<li class=\"dropdown pull-right\">"));
                divSalones.Controls.Add(new LiteralControl("<a class=\"dropdown-toggle\" data-toggle=\"dropdown\" href=\"javascript:;\" aria-expanded=\"true\"><span class=\"fa fa-bars\"></span></a>"));
                divSalones.Controls.Add(new LiteralControl("<ul class=\"dropdown-menu\">"));
                divSalones.Controls.Add(new LiteralControl(string.Format("<li role=\"presentation\"><a role=\"menuitem\" tabindex=\"-1\" href=\"javascript:;\" onclick='agregarSalon();'>Agregar Salon</a></li>")));
                divSalones.Controls.Add(new LiteralControl(string.Format("<li role=\"presentation\"><a role=\"menuitem\" tabindex=\"-1\" href=\"javascript:;\">Salir</a></li>")));
                divSalones.Controls.Add(new LiteralControl("</ul></li>"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void fillMesas()
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            TableRow fila = new TableRow();
            TableCell celda = new TableCell();
            celda.Height = Unit.Pixel(80);
            celda.Width = Unit.Pixel(40);
            celda.BackColor = System.Drawing.Color.FromName("#e4e4e4");
            List<DAL.MESAS> lst = BLL.MESAS.read(int.Parse(hIdSalon.Value), id_empresa, id_sucursal);
            tbMesa.Rows.Clear();
            tbMesa.Width = Unit.Percentage(100);
            //tbMesa.Height = Unit.Pixel(500);

            LinkButton lbtnEditar = new LinkButton();
            LinkButton lbtnEliminar = new LinkButton();
            LinkButton lbtnOcultar = new LinkButton();


            for (int i = 0; i < 10; i++)
            {
                fila = new TableRow();
                tbMesa.Rows.Add(fila);
                for (int e = 0; e < 10; e++)
                {
                    celda = new TableCell();
                    celda.Height = Unit.Pixel(80);
                    celda.Width = Unit.Pixel(80);
                    celda.BackColor = System.Drawing.Color.FromName("#e4e4e4");
                    int posicion = Convert.ToInt32((i.ToString() + e.ToString()));
                    celda.ID = posicion.ToString();
                    DAL.MESAS obj = lst.Find(pos => pos.POSICION == posicion);
                    lbtnEditar = new LinkButton();
                    lbtnEliminar = new LinkButton();
                    lbtnOcultar = new LinkButton();

                    lbtnEditar.Text = "<span class=\"fa fa-edit\"></span>";
                    lbtnEliminar.Text = "<span class=\"fa fa-remove\"></span>";
                    lbtnOcultar.Text = "<span class=\"fa fa-lock\"></span>";


                    if (obj != null)
                    {
                        Panel ocupada = new Panel();
                        ocupada.ID = obj.ID_MESA.ToString();
                        ocupada.Style.Add("font-size", "20px;");
                        ocupada.Style.Add("text-align: center;", "20px;");
                        lbtnEliminar.CommandArgument = obj.ID_MESA.ToString();
                        lbtnEliminar.OnClientClick = string.Format("elimina({0}); return false", obj.ID_MESA);
                        lbtnEditar.OnClientClick = string.Format("edit({0},{1},{2},{3}); return false",
                            obj.ID_MESA, obj.NUMERO_MESA, obj.CANT_SILLAS, obj.FORMA);
                        lbtnOcultar.CommandArgument = obj.ID_MESA.ToString();
                        lbtnOcultar.OnClientClick = string.Format("ocultar({0}); return false", obj.ID_MESA);

                        switch (obj.FORMA)
                        {
                            case 0:
                                ocupada.Style.Add("width", "80px");
                                ocupada.Style.Add("height", "75px");
                                ocupada.Style.Add("background-color", "#d4edda");
                                ocupada.Style.Add("color", "#155724");

                                lbtnEditar.Style.Add("color", "#155724");
                                lbtnEliminar.Style.Add("color", "#155724");
                                lbtnOcultar.Style.Add("color", "#155724");

                                break;
                            case 1:
                                ocupada.Style.Add("width", "80px");
                                ocupada.Style.Add("height", "65px");
                                ocupada.Style.Add("background-color", "#cce5ff");
                                ocupada.Style.Add("color", "#004085");

                                lbtnEditar.Style.Add("color", "#004085");
                                lbtnEliminar.Style.Add("color", "#004085");
                                lbtnOcultar.Style.Add("color", "#004085");
                                break;

                            case 2:
                                ocupada.Style.Add("width", "80px");
                                ocupada.Style.Add("height", "75px");
                                ocupada.Style.Add("border-radius", "50%");
                                ocupada.Style.Add("background-color", "#fff3cd");
                                ocupada.Style.Add("color", "#856404");

                                lbtnEditar.Style.Add("color", "#856404");
                                lbtnEliminar.Style.Add("color", "#856404");
                                lbtnOcultar.Style.Add("color", "#856404");
                                break;
                            default:
                                break;
                        }

                        if (obj.ESTADO == -1)
                            ocupada.ToolTip = "Mesa deshabilitada.";
                        else ocupada.ToolTip = "Mesa activa.";
                        ocupada.Controls.Add(new LiteralControl(string.Format("{0}", obj.NUMERO_MESA)));
                        ocupada.Controls.Add(new LiteralControl("<hr style=\"border-top: 1px solid #9c9999; margin:0px;\"/>"));

                        ocupada.CssClass = "redips-drag";
                        ocupada.Controls.Add(lbtnEditar);
                        ocupada.Controls.Add(new LiteralControl("&nbsp;"));
                        ocupada.Controls.Add(lbtnEliminar);
                        ocupada.Controls.Add(new LiteralControl("&nbsp;"));
                        ocupada.Controls.Add(lbtnOcultar);

                        celda.Controls.Add(ocupada);
                    }


                    fila.Cells.Add(celda);
                }
            }
        }

        protected void btnAceptarMesa_Click(object sender, EventArgs e)
        {

            int posicion = 0;
            DAL.MESAS obj = null;

            if (hId.Value == string.Empty)
            {
                obj = new DAL.MESAS();
                posicion = int.Parse(hPos.Value);
                obj.POSICION = posicion;
            }
            else
                obj = BLL.MESAS.getByPk(int.Parse(hId.Value));

            obj.CANT_SILLAS = Convert.ToInt32(txtSillas.Text);
            obj.FORMA = DDLForma.SelectedIndex;
            obj.ID_SALON = Convert.ToInt32(hIdSalon.Value);
            obj.NUMERO_MESA = Convert.ToInt32(txtNroMesa.Text);

            if (hId.Value == string.Empty)
                BLL.MESAS.insert(obj);
            else
                BLL.MESAS.update(obj);

            fillMesas();
            fillSalones();
        }

        protected void btnCancelarMesa_Click(object sender, EventArgs e)
        {
            fillMesas();
            fillSalones();
        }

        protected void btnAceptarEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                BLL.MESAS.delete(Convert.ToInt32(int.Parse(hId.Value)), id_empresa, id_sucursal);
                fillMesas();
                fillSalones();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAceptarSalon_Click(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                if (hAgregaEdita.Value == "A")
                {
                    hIdSalon.Value = BLL.SALONES.insert(txtNombreSalon.Text, id_empresa, id_sucursal).ToString();
                    fillMesas();
                    fillSalones();
                }
                else
                {
                    DAL.SALONES obj = new DAL.SALONES();
                    obj.ID = int.Parse(hIdSalon.Value);
                    obj.NOMBRE = txtNombreSalon.Text;
                    obj.ID_EMPRESA = id_empresa;
                    obj.ID_SUCURSAL = id_sucursal;
                    BLL.SALONES.update(obj);
                    fillMesas();
                    fillSalones();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnEliminarSalon_Click(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                BLL.SALONES.delete(Convert.ToInt32(int.Parse(hIdSalon.Value)), id_empresa, id_sucursal);
                hIdSalon.Value = "1";
                fillMesas();
                fillSalones();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnAceptarOcultar_Click(object sender, EventArgs e)
        {

            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                BLL.MESAS.ocultar(Convert.ToInt32(int.Parse(hId.Value)), id_empresa, id_sucursal);
                fillMesas();
                fillSalones();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}