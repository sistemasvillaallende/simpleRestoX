using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Productos_x_tags : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                if (!IsPostBack)
                {
                    if (Request.QueryString["idProd"] == null)
                        Response.Redirect("Productos.aspx");

                    int idProd = Convert.ToInt32(Request.QueryString["idProd"]);
                    DAL.PRODUCTOS obj = BLL.PRODUCTOS.getByPk(idProd, id_empresa, id_sucursal);
                    lblProducto.InnerHtml = string.Format("{0} - Gestión de Tags", obj.NOMBRE);
                    fillTags();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void fillTags()
        {
            try
            {
                int idProd = Convert.ToInt32(Request.QueryString["idProd"]);
                gvCategorias.DataSource = BLL.TAGS_PRODUCTOS.getByProducto(idProd);
                gvCategorias.DataBind();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void gvCategorias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "activar")
                {
                    BLL.TAGS_PRODUCTOS.updateEstado(Convert.ToInt32(e.CommandArgument), 1);
                    fillTags();
                }
                if (e.CommandName == "desactivar")
                {
                    BLL.TAGS_PRODUCTOS.updateEstado(Convert.ToInt32(e.CommandArgument), 0);
                    fillTags();
                }
                if (e.CommandName == "eliminar")
                {
                    BLL.TAGS_PRODUCTOS.delete(Convert.ToInt32(e.CommandArgument));
                    fillTags();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void gvCategorias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    //LinkButton btnEditar = (LinkButton)e.Row.FindControl("btnEditar");
                    LinkButton btnActivar = (LinkButton)e.Row.FindControl("btnActivar");
                    LinkButton btnDesactivar = (LinkButton)e.Row.FindControl("btnDesactivar");
                    LinkButton btnEliminar = (LinkButton)e.Row.FindControl("btnEliminar");
                    DAL.TAGS_PRODUCTOS obj = (DAL.TAGS_PRODUCTOS)e.Row.DataItem;
                    if (obj.ACTIVO)
                    {
                        btnActivar.Visible = false;
                        btnDesactivar.Visible = true;
                    }
                    else
                    {
                        btnActivar.Visible = true;
                        btnDesactivar.Visible = false;
                    }
                    if (obj.USADO == 0)
                        btnEliminar.Visible = true;
                    else
                        btnEliminar.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void btnAddtag_Click(object sender, EventArgs e)
        {
            try
            {
                DAL.TAGS_PRODUCTOS obj;
                if (hIdTag.Value == string.Empty)
                    obj = new DAL.TAGS_PRODUCTOS();
                else
                    obj = BLL.TAGS_PRODUCTOS.getByPk(int.Parse(hIdTag.Value));

                obj.ID_PRODUCTO = Convert.ToInt32(Request.QueryString["idProd"]);
                obj.TAG = txtTags.Text;

                if (hIdTag.Value == string.Empty)
                    BLL.TAGS_PRODUCTOS.insert(obj);
                else
                    BLL.TAGS_PRODUCTOS.update(obj);

                fillTags();
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}