using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb.admin
{
    public partial class Sucursales : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["idEmpresa"] != null)
                    fillSucursales(
                        int.Parse(Request.QueryString["idEmpresa"]));
            }
            catch (Exception ex)
            {
                divError.Visible = true;
                txtError.InnerHtml = ex.Message;
            }
        }
        private void fillSucursales(int idEmpresa)
        {
            try
            {
                List<DAL.SUCURSALES> lst = DAL.SUCURSALES.read(idEmpresa);
                gvSucursales.DataSource = lst;
                gvSucursales.DataBind();
                if (lst.Count > 0)
                {
                    gvSucursales.UseAccessibleHeader = true;
                    gvSucursales.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void gvSucursales_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void gvSucursales_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DAL.SUCURSALES obj = (DAL.SUCURSALES)e.Row.DataItem;
                    StringBuilder html = new StringBuilder();
                    html.AppendLine("<span class=\"info-box-icon bg-aqua\" style=\"background-color: transparent !important; border-right:solid 1px lightgrey;\">");
                    html.AppendLine(string.Format(
                        "<img src=\"img/{0}\" style=\"height: 70%;\"></span>",
                        obj.LOGO));
                    html.AppendLine("<div class=\"info-box-content\">");
                    html.AppendLine(string.Format(
                        "<span class=\"info-box-number\">Nombre: {0}</span>",
                        obj.NOMBRE));
                    html.AppendLine(string.Format(
                        "<span class=\"info-box-text\">Razón Social: {0}</span>",
                        obj.RAZON_SOCIAL));
                    html.AppendLine(string.Format(
                        "<span class=\"info-box-text\">Direccion: {0} - CUIT: {1}</span>",
                        obj.DIRECCION, obj.CUIT));
                    html.AppendLine("</div> ");
                    HtmlGenericControl divEmpresa =
                        (HtmlGenericControl)e.Row.FindControl("divEmpresa");
                    divEmpresa.InnerHtml = html.ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAddSucursal_ServerClick(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect(string.Format(
                    "Sucursal.aspx?idEmpresa={0}",
                    Request.QueryString["idEmpresa"]));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnVolver_ServerClick(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("Empresas.aspx");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}