using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Cocinas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                if (!IsPostBack)
                {
                    gvCocinas.DataSource = DAL.COCINAS.read(id_empresa, id_sucursal);                        
                    gvCocinas.DataBind();

                    // Add list of installed printers found to the combo box.
                    // The pkInstalledPrinters string will be used to provide the display string.
                    //String pkInstalledPrinters;
                    //for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
                    //{
                    //    pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                    //    DDLImpresora.Items.Add(new ListItem(pkInstalledPrinters, pkInstalledPrinters));

                    //}
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        protected void gvCocinas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton btnActivar = (LinkButton)e.Row.FindControl("btnActivar");
                    LinkButton btnDesactivar = (LinkButton)e.Row.FindControl("btnDesactivar");
                    DAL.COCINAS obj = (DAL.COCINAS)e.Row.DataItem;
                    if (obj.ACTIVA)
                    {
                        btnActivar.Visible = false;
                        btnDesactivar.Visible = true;
                    }
                    else
                    {
                        btnActivar.Visible = true;
                        btnDesactivar.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void gvCocinas_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void btnAceptar_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_EMPRESA"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
           
                DAL.COCINAS obj;
                if (hIdCocina.Value == string.Empty)
                    obj = new DAL.COCINAS();
                else
                    obj = DAL.COCINAS.getByPk(int.Parse(hIdCocina.Value));

                obj.DESCRIPCION = txtNombreProducto.Text;
                obj.COMANDERA = txtImpresora.Text;
                obj.ID_SUCURSAL = Convert.ToInt32(
                    Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                if (hIdCocina.Value == string.Empty)
                    DAL.COCINAS.insert(obj);
                else
                    DAL.COCINAS.update(obj);
                gvCocinas.DataSource = DAL.COCINAS.read(id_empresa, id_sucursal);                    
                gvCocinas.DataBind();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}