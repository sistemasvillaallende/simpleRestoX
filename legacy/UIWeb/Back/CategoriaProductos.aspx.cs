using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class CategoriaProductos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    fillHijos(Convert.ToInt32(Request.QueryString["id"]));
                    hIdPadre.Value = Request.QueryString["id"].ToString();
                    DAL.CATEGORIA_PRODUCTOS obj = BLL.CATEGORIA_PRODUCTOS.getByPk(
                        Convert.ToInt32(Request.QueryString["id"]));
                    lblSubCate.InnerText = obj.DESCRIPCION;
                    btnSalir.Visible = false;
                    btnVolver.Visible = true;
                    DDLTipoCategoria.SelectedIndex = 1;
                    DDLTipoCategoria.Enabled = false;
                }
                else
                {
                    fillRaiz();
                    hIdPadre.Value = string.Empty;
                    lblSubCate.InnerText = "CATEGORIAS PRINCIPALES";
                    btnSalir.Visible = true;
                    btnVolver.Visible = false;
                    DDLTipoCategoria.SelectedIndex = 0;
                    DDLTipoCategoria.Enabled = true;
                }
            }
        }
        private void fillRaiz()
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                List<DAL.CATEGORIA_PRODUCTOS> lst = BLL.CATEGORIA_PRODUCTOS.getRaiz(id_empresa, id_sucursal);
                gvCategorias.DataSource = lst;
                gvCategorias.DataBind();
                if (lst.Count > 0)
                {
                    gvCategorias.UseAccessibleHeader = true;
                    gvCategorias.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void fillHijos(int id)
        {
            try
            {
                gvCategorias.DataSource = BLL.CATEGORIA_PRODUCTOS.getByPadre(id);
                gvCategorias.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void gvCategorias_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton btnEditar = (LinkButton)e.Row.FindControl("btnEditar");
                    LinkButton btnActivar = (LinkButton)e.Row.FindControl("btnActivar");
                    LinkButton btnDesactivar = (LinkButton)e.Row.FindControl("btnDesactivar");
                    LinkButton btnEliminar = (LinkButton)e.Row.FindControl("btnEliminar");
                    LinkButton btnSubir = (LinkButton)e.Row.FindControl("btnSubir");
                    LinkButton btnBajar = (LinkButton)e.Row.FindControl("btnBajar");
                    LinkButton btnConfig = (LinkButton)e.Row.FindControl("btnConfig");
                    DAL.CATEGORIA_PRODUCTOS obj = (DAL.CATEGORIA_PRODUCTOS)e.Row.DataItem;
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
                    if (obj.SUBCATEGORIA)
                        btnConfig.Visible = true;
                    else
                        btnConfig.Visible = false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void gvCategorias_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "activar")
                {
                    BLL.CATEGORIA_PRODUCTOS.activarCategoria(Convert.ToInt32(e.CommandArgument),
                         true);
                    if (hIdPadre.Value == string.Empty)
                        fillRaiz();
                    else
                        fillHijos(Convert.ToInt32(hIdPadre.Value));
                }
                if (e.CommandName == "desactivar")
                {
                    BLL.CATEGORIA_PRODUCTOS.activarCategoria(Convert.ToInt32(e.CommandArgument),
                        false);
                    if (hIdPadre.Value == string.Empty)
                        fillRaiz();
                    else
                        fillHijos(Convert.ToInt32(hIdPadre.Value));
                }
                if (e.CommandName == "SubCategorias")
                {
                    Response.Redirect(string.Format("CategoriaProductos.aspx?id={0}",
                        e.CommandArgument));
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        protected void btnAceptar_ServerClick(object sender, EventArgs e)
        {
            DAL.CATEGORIA_PRODUCTOS obj;
            if (hId.Value == string.Empty)
                obj = new DAL.CATEGORIA_PRODUCTOS();
            else
                obj = BLL.CATEGORIA_PRODUCTOS.getByPk(int.Parse(hId.Value));
            obj.ACTIVO = true;
            obj.APP_MOVIL = false;
            obj.DESCRIPCION = txtNombreCategoria.Text;
            obj.FECHA_ALTA = DateTime.Now;
            if (hIdPadre.Value == string.Empty)
                obj.ID_CATE_PADRE = 0;
            else
                obj.ID_CATE_PADRE = Convert.ToInt32(hIdPadre.Value);

            if (DDLTipoCategoria.SelectedIndex == 0)
                obj.SUBCATEGORIA = true;
            else
                obj.SUBCATEGORIA = false;
            obj.USUARIO_ALTA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
            obj.ORDEN = 0;
            obj.ID_SUCURSAL = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
            if (hId.Value == string.Empty)
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    int id = BLL.CATEGORIA_PRODUCTOS.insert(obj);
                    BLL.CATEGORIA_PRODUCTOS.setImagen(id, uploadFile(id));
                    scope.Complete();
                }
            }
            else
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    BLL.CATEGORIA_PRODUCTOS.update(obj);
                    if (fUpImagen.HasFile)
                        BLL.CATEGORIA_PRODUCTOS.setImagen(obj.ID_CATE_PRODUCTO,
                            uploadFile(obj.ID_CATE_PRODUCTO));
                    else
                    {
                        if (hQuitarImagen.Value == "SI")
                            BLL.CATEGORIA_PRODUCTOS.setImagen(obj.ID_CATE_PRODUCTO,
                                "nodisponible.png");
                    }
                    scope.Complete();
                }
            }
            if (hIdPadre.Value == string.Empty)
                fillRaiz();
            else
                fillHijos(Convert.ToInt32(hIdPadre.Value));

        }

        protected string uploadFile(int id)
        {
            string ret = "nodisponible.png";
            try
            {

                String path = Server.MapPath("img/");

                if (fUpImagen.HasFile)
                {
                    try
                    {
                        string nombreImagen = string.Format("Categoria_{0}{1}", id,
                            System.IO.Path.GetExtension(fUpImagen.FileName).ToLower());

                        fUpImagen.PostedFile.SaveAs(path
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
    }
}