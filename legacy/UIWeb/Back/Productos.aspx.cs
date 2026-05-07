using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Productos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            if (!IsPostBack)
            {
                fillCate();
                fillProductos();
                DDLCocina.DataTextField = "DESCRIPCION";
                DDLCocina.DataValueField = "ID_COCINA";
                DDLCocina.DataSource = DAL.COCINAS.read(id_empresa, id_sucursal);
                DDLCocina.DataBind();
            }
        }
        private void fillCate()
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                DDLCategoria.DataValueField = "ID_CATE_PRODUCTO";
                DDLCategoria.DataTextField = "DESCRIPCION";
                DDLCategoria.DataSource = BLL.CATEGORIA_PRODUCTOS.getNoRaiz(id_empresa, id_sucursal);
                DDLCategoria.DataBind();

            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void fillProductos()
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                List<DAL.PRODUCTOS> lst = BLL.PRODUCTOS.read(id_empresa, id_sucursal);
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
                    DAL.PRODUCTOS obj = (DAL.PRODUCTOS)e.Row.DataItem;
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
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                if (e.CommandName == "activar")
                {
                    BLL.PRODUCTOS.activarProducto(Convert.ToInt32(e.CommandArgument), true);
                    fillProductos();
                }
                if (e.CommandName == "desactivar")
                {
                    BLL.PRODUCTOS.activarProducto(Convert.ToInt32(e.CommandArgument), false);
                    fillProductos();
                }
                if (e.CommandName == "editar")
                {
                    DAL.PRODUCTOS obj = BLL.PRODUCTOS.getByPk(Convert.ToInt32(e.CommandArgument), id_empresa, id_sucursal);
                    txtNombreProducto.Text = obj.NOMBRE;
                    txtPrecio.Text = obj.PRECIO.ToString();
                    editor1.Text = obj.CARACTERISTICAS;
                    DDLCategoria.SelectedValue = obj.ID_CATE_PRODUCTO.ToString();
                    Random r = new Random();
                    imgMuestra.Src = string.Format("img/{0}?v={1}", obj.IMAGEN, r.Next(2));
                    divAcepta.Visible = false;
                    divActualiza.Visible = false;
                    divLista.Visible = false;
                    DDLCocina.SelectedValue = obj.ID_COCINA.ToString();
                    modalAdd.Visible = true;
                    hId.Value = obj.ID.ToString();
                }
                if (e.CommandName == "eliminar")
                {
                    BLL.PRODUCTOS.delete(Convert.ToInt32(e.CommandArgument));
                    fillProductos();
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        protected void btnAceptar_ServerClick(object sender, EventArgs e)
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

                DAL.PRODUCTOS obj;
                if (hId.Value == string.Empty)
                    obj = new DAL.PRODUCTOS();
                else
                    obj = BLL.PRODUCTOS.getByPk(int.Parse(hId.Value), id_empresa, id_sucursal);

                obj.ACTIVO = true;
                obj.CARACTERISTICAS = editor1.Text;
                obj.FECHA_ALTA = DateTime.Now;
                obj.ID_CATE_PRODUCTO = Convert.ToInt32(DDLCategoria.SelectedItem.Value);
                obj.NOMBRE = txtNombreProducto.Text;
                obj.USUARIO_ALTA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                obj.PRECIO = Convert.ToDecimal(txtPrecio.Text);
                obj.ID_COCINA = int.Parse(DDLCocina.SelectedItem.Value);
                if (hId.Value == string.Empty)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int id = BLL.PRODUCTOS.insert(obj);
                        BLL.PRODUCTOS.setImagen(id, uploadFile(id));
                        scope.Complete();
                    }
                }
                else
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        BLL.PRODUCTOS.update(obj);
                        if (fUpImagen.HasFile)
                            BLL.PRODUCTOS.setImagen(obj.ID,
                                uploadFile(obj.ID));
                        else
                        {
                            if (hQuitarImagen.Value == "SI")
                                BLL.PRODUCTOS.setImagen(obj.ID,
                                    "nodisponible.png");
                        }
                        scope.Complete();
                    }
                }

                btnCancelAdd_ServerClick(null, null);

            }
            catch (Exception ex)
            {

                throw;
            }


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
                        string nombreImagen = string.Format("Producto_{0}{1}", id,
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
        protected void btnAceptarPrecio_Click(object sender, EventArgs e)
        {
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            using (TransactionScope scope = new TransactionScope())
            {
                foreach (GridViewRow item in gvCategorias.Rows)
                {
                    if (item.RowType == DataControlRowType.DataRow)
                    {

                        TextBox txtPrecio = (TextBox)item.FindControl("txtPrecio");
                        if (txtPrecio != null)
                        {
                            int id = int.Parse(gvCategorias.DataKeys[item.RowIndex].Values["ID"].ToString());
                            DAL.PRODUCTOS obj = BLL.PRODUCTOS.getByPk(id, id_empresa, id_sucursal);
                            obj.PRECIO = Convert.ToDecimal(txtPrecio.Text);
                            txtPrecio.Enabled = false;
                            BLL.PRODUCTOS.updatePrecio(id, obj.PRECIO, id_empresa, id_sucursal);
                        }
                    }
                }
                scope.Complete();
            }
            divActualiza.Visible = true;
            divAcepta.Visible = false;
            fillProductos();
        }

        protected void btnCancelarPrecio_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow item in gvCategorias.Rows)
            {
                if (item.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtPrecio = (TextBox)item.FindControl("txtPrecio");
                    if (txtPrecio != null)
                        txtPrecio.Enabled = false;
                }
            }
            divActualiza.Visible = true;
            divAcepta.Visible = false;
            fillProductos();
        }

        protected void btnActualizaPrecios_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow item in gvCategorias.Rows)
            {
                if (item.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtPrecio = (TextBox)item.FindControl("txtPrecio");
                    if (txtPrecio != null)
                        txtPrecio.Enabled = true;
                }
            }
            divActualiza.Visible = false;
            divAcepta.Visible = true;
        }

        protected void btnAddProd_ServerClick(object sender, EventArgs e)
        {
            try
            {
                divActualiza.Visible = false;
                divAcepta.Visible = false;
                divLista.Visible = false;
                modalAdd.Visible = true;
                txtNombreProducto.Text = string.Empty;
                txtPrecio.Text = string.Empty;
                editor1.Text = string.Empty;
                DDLCategoria.SelectedIndex = 0;
                imgMuestra.Src = "img/nodisponible.png";
                hId.Value = string.Empty;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        protected void btnCancelAdd_ServerClick(object sender, EventArgs e)
        {
            divActualiza.Visible = true; //BOTONES AGREGAR - ACTUALIZAR PRECIO - SALIR
            divAcepta.Visible = false; //BOTONES ACEPTAR CANCELAR PRECIOS
            divLista.Visible = true; //LISTA DE PRODUCTOS
            modalAdd.Visible = false;//FORMULARIO PRODUCTOS
            txtNombreProducto.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            editor1.Text = string.Empty;
            DDLCategoria.SelectedIndex = 0;
            imgMuestra.Src = "img/nodisponible.png";
            hId.Value = string.Empty;
            fillProductos();
        }
    }
}