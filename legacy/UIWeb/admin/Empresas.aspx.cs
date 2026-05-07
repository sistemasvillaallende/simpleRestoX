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
    public partial class Empresas : System.Web.UI.Page
    {    
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    fillGrilla();
                }
            }
            catch (Exception ex)
            {
                divError.Visible = true;
                txtError.InnerHtml = ex.Message;
            }
        }
        private void fillGrilla()
        {
            try
            {
                List<DAL.EMPRESA> lst = DAL.EMPRESA.read();
                gvEmpresas.DataSource = lst;
                gvEmpresas.DataBind();
                if (lst.Count > 0)
                {
                    gvEmpresas.UseAccessibleHeader = true;
                    gvEmpresas.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void gvEmpresas_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void gvEmpresas_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    DAL.EMPRESA obj = (DAL.EMPRESA)e.Row.DataItem;
                    StringBuilder html = new StringBuilder();
                    html.AppendLine("<span class=\"info-box-icon bg-aqua\" style=\"background-color: transparent !important; border-right:solid 1px lightgrey;\">");
                    html.AppendLine(string.Format(
                        "<img src=\"img/{0}\" style=\"height: 70%;\"></span>",
                        obj.LOGO));
                    html.AppendLine("<div class=\"info-box-content\">");
                    html.AppendLine(string.Format(
                        "<span class=\"info-box-number\">Nombre: {0}</span>",
                        obj.NOMBRE_FANTASIA));
                    html.AppendLine(string.Format(
                        "<span class=\"info-box-text\">Razón Social: {0}</span>",
                        obj.RAZON_SOCIAL));
                    html.AppendLine(string.Format(
                        "<span class=\"info-box-text\">CUIT: {0} - Ing. Brutos: {1}</span>",
                        obj.CUIT, obj.ING_BRUTOS));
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
    }
}