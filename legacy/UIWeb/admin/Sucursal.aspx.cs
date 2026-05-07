using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.admin
{
    public partial class Sucursal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["idEmpresa"] == null)
                        Response.Redirect("Sucursales.aspx");

                    if (Request.QueryString["id"] != null)
                        fill(int.Parse(Request.QueryString["id"]));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void fill(int id)
        {
            try
            {
                DAL.SUCURSALES obj = DAL.SUCURSALES.getByPk(id);
                txtCuit.Text = obj.CUIT;
                txtDireccion.Text = obj.DIRECCION;
                txtertificado.Text = obj.CERTIFICADO;
                txtNomFantasia.Text = obj.NOMBRE;
                txtPuntoVenta.Text = obj.PUNTO_VENTA.ToString();
                txtRazonSocial.Text = obj.RAZON_SOCIAL;
                DDLImpresionComanda.SelectedValue = obj.TIPO_IMPRESION_COMANDA;
                DDLImpresionFactura.SelectedValue = obj.TIPO_IMPRESION_FACTURA;
                imgLogo.ImageUrl = string.Format("img/{0}", obj.LOGO);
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
                        string nombreImagen = string.Format("Logo_sucursal_{0}{1}", id,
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
                    DAL.SUCURSALES.setImagen(
                        int.Parse(Request.QueryString["id"]),
                        "nodisponible.png");
                imgLogo.ImageUrl = "img/nodisponible.png";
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
                DAL.SUCURSALES obj = null;
                if (Request.QueryString["id"] != null)
                    obj = DAL.SUCURSALES.getByPk(int.Parse(
                        Request.QueryString["id"]));
                else
                    obj = new DAL.SUCURSALES();

                obj.CUIT = txtCuit.Text;
                obj.DIRECCION = txtDireccion.Text;
                obj.CERTIFICADO = txtertificado.Text;
                obj.NOMBRE = txtNomFantasia.Text;
                obj.PUNTO_VENTA = int.Parse(txtPuntoVenta.Text);
                obj.RAZON_SOCIAL = txtRazonSocial.Text;
                obj.TIPO_IMPRESION_COMANDA = DDLImpresionComanda.SelectedValue;
                obj.TIPO_IMPRESION_FACTURA = DDLImpresionFactura.SelectedValue;
                obj.ID_EMPRESA = int.Parse(Request.QueryString["idEmpresa"]);

                if (Request.QueryString["id"] != null)
                {
                    if (fUpload.HasFile)
                    {
                        obj.LOGO = uploadFile(obj.ID);
                    }
                    DAL.SUCURSALES.update(obj);
                }
                else
                {
                    obj.ID = DAL.SUCURSALES.insert(obj);
                    if (fUpload.HasFile)
                    {
                        obj.LOGO = uploadFile(obj.ID);
                    }
                    DAL.SUCURSALES.setImagen(obj.ID, obj.LOGO);
                }
                Response.Redirect(string.Format("sucursales.aspx?idEmpresa={0}",
                    Request.QueryString["idEmpresa"]));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void brnCancelar_ServerClick(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect(string.Format("sucursales.aspx?idEmpresa={0}",
                    Request.QueryString["idEmpresa"]));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}