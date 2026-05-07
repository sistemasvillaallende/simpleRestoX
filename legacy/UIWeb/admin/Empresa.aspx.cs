using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.admin
{
    public partial class Empresa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["id"] != null)
                        fill(int.Parse(Request.QueryString["id"]));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fill(int id)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.EMPRESA obj = DAL.EMPRESA.getByPk(id, id_empresa, id_sucursal);
                txtInicioAct.Text = string.Format("{0}-{1}-{2}",
                    obj.INICIO_ACTIVIDADES.Year,
                    obj.INICIO_ACTIVIDADES.Month.ToString().PadLeft(2,
                    Convert.ToChar("0")),
                    obj.INICIO_ACTIVIDADES.Day.ToString().PadLeft(2,
                    Convert.ToChar("0")));
                txtCuit.Text = obj.CUIT;
                txtDireccion.Text = obj.DIRECCION;

                txtIngBrutos.Text = obj.ING_BRUTOS;
                txtLocalidad.Text = obj.LOCALIDAD;
                txtNomFantasia.Text = obj.NOMBRE_FANTASIA;
                txtProvincia.Text = obj.PROVINCIA;
                txtRazonSocial.Text = obj.RAZON_SOCIAL;
                DDLCondIva.Text = obj.CONDICION_IVA;
                txtInicioAct.Text = string.Format("{0}-{1}-{2}",
                    obj.INICIO_ACTIVIDADES.Year, obj.INICIO_ACTIVIDADES.Month,
                    obj.INICIO_ACTIVIDADES.Day);
                imgLogo.ImageUrl = string.Format("img/{0}", obj.LOGO);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DAL.EMPRESA obj = null;
                if (Request.QueryString["id"] != null)
                    obj = DAL.EMPRESA.getByPk(int.Parse(Request.QueryString["id"]), id_empresa, id_sucursal);
                else
                    obj = new DAL.EMPRESA();
                obj.CONDICION_IVA = DDLCondIva.SelectedItem.Value;
                obj.CUIT = obj.CUIT;
                obj.DIRECCION = txtDireccion.Text;

                obj.ING_BRUTOS = txtIngBrutos.Text;
                if (txtInicioAct.Text != string.Empty)
                    obj.INICIO_ACTIVIDADES = Convert.ToDateTime(txtInicioAct.Text);
                obj.LOCALIDAD = txtLocalidad.Text;
                obj.NOMBRE_FANTASIA = txtNomFantasia.Text;
                obj.PROVINCIA = txtProvincia.Text;
                obj.RAZON_SOCIAL = txtRazonSocial.Text;
                obj.id_sucursal = 1;
                obj.id_empresa = 1;



                if (Request.QueryString["id"] != null)
                {
                    if (fUpload.HasFile)
                    {
                        obj.LOGO = uploadFile(obj.ID);
                    }
                    DAL.EMPRESA.update(obj);
                }
                else
                {
                    obj.ID = DAL.EMPRESA.insert(obj);
                    if (fUpload.HasFile)
                    {
                        obj.LOGO = uploadFile(obj.ID);
                    }
                    DAL.EMPRESA.setImagen(obj.ID, obj.LOGO);
                }
                Response.Redirect("Empresas.aspx");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected string uploadFile(int id)
        {
            string ret = "nodisponible.png";
            try
            {

                String path = Server.MapPath("img/");

                if (fUpload.HasFile)
                {
                    try
                    {
                        string nombreImagen = string.Format("Logo_empresa_{0}{1}", id,
                            System.IO.Path.GetExtension(fUpload.FileName).ToLower());

                        fUpload.PostedFile.SaveAs(path
                            + nombreImagen);

                        ret = nombreImagen;
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            return ret;
        }
        protected void btnQuitarImagen_ServerClick(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["id"] != null)
                    DAL.EMPRESA.setImagen(
                        int.Parse(Request.QueryString["id"]),
                        "nodisponible.png");
                imgLogo.ImageUrl = "img/nodisponible.png";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}