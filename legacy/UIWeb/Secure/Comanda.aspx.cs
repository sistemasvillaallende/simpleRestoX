using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb.Secure
{
    public partial class Comanda : System.Web.UI.Page
    {
        [WebMethod]
        public static string addItemComanda(int idProd, int idVenta, int idUsuario, int id_empresa, int id_sucursal)
        {
            DAL.DETALLE_COMANDA obj = new DAL.DETALLE_COMANDA();
            obj.FECHA_AGREGA = DateTime.Now;
            obj.ID_COMANDA = idVenta;
            obj.ID_PRODUCTO = idProd;
            obj.USUARIO_AGREGA = idUsuario;

            DAL.DETALLE_COMANDA.insert(obj);
            int cant = BLL.DETALLE_COMANDA.getByVta(idVenta, id_empresa, id_sucursal).Count;
            return cant.ToString();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["idMesa"] == null)
                Response.Redirect("Mesas.aspx");
            else
                hIdVenta.Value = Request.QueryString["idVenta"].ToString();
            hIdUsuario.Value = Request.Cookies["UserSimpleResto"]["Id"];
            if (!IsPostBack)
            {
                fillMenu();
            }
        }

        private void fillMenu()
        {
            try
            {
                int i = 0;
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                List<DAL.CATEGORIA_PRODUCTOS> lstCate = BLL.CATEGORIA_PRODUCTOS.getRaiz(id_empresa, id_sucursal);
                foreach (var item in lstCate)
                {
                    Panel divPrincipal = Back.GeneraorHTML.div("default", "panel panel-default");
                    //CABECERA
                    divPrincipal.Controls.Add(fillCabecera(item));

                    //CUERPO
                    divPrincipal.Controls.Add(fillCuerpo(item));

                    accordion.Controls.Add(divPrincipal);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }



        private Panel fillCabecera(DAL.CATEGORIA_PRODUCTOS item)
        {
            try
            {
                Panel divCabecera = Back.GeneraorHTML.div(string.Format("heading_{0}", item.ID_CATE_PRODUCTO), "panel-heading");
                HtmlGenericControl lblTitulo = Back.GeneraorHTML.generico(string.Format(
                    "tit_{0}", item.ID_CATE_PRODUCTO), "panel-title collapsed", "h4");
                lblTitulo.Attributes.Add("role", "button");
                lblTitulo.Attributes.Add("data-toggle", "collapse");
                lblTitulo.Attributes.Add("data-parent", "#accordion");
                lblTitulo.Attributes.Add("href", string.Format("#collapse_{0}", item.ID_CATE_PRODUCTO));
                lblTitulo.Attributes.Add("aria-expanded", "false");
                lblTitulo.Attributes.Add("aria-controls", string.Format("collapse_{0}", item.ID_CATE_PRODUCTO));
                HtmlImage imagenCategoria = Back.GeneraorHTML.imagen(string.Format("img_", item.ID_CATE_PRODUCTO),
                    "", string.Format("../Back/img/{0}", item.IMAGEN), new List<Back.Estilos>()
                    {new Back.Estilos("Height","50px"), new Back.Estilos("width","50px") });
                lblTitulo.Controls.Add(imagenCategoria);
                HtmlGenericControl nombreCate = Back.GeneraorHTML.generico("", "", "strong");
                nombreCate.Style.Add("color", "#3c8dbc");
                nombreCate.InnerHtml = string.Format("&nbsp;&nbsp;{0}", item.DESCRIPCION);
                lblTitulo.Controls.Add(nombreCate);
                divCabecera.Controls.Add(lblTitulo);

                return divCabecera;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private Panel fillCuerpo(DAL.CATEGORIA_PRODUCTOS item)
        {
            Panel divCuerpo = Back.GeneraorHTML.div(string.Format("collapse_{0}", item.ID_CATE_PRODUCTO), "panel-collapse collapse");
            divCuerpo.Attributes.Add("role", "tabpanel");
            divCuerpo.Attributes.Add("aria-labelledby", string.Format("collapse_{0}", item.ID_CATE_PRODUCTO));

            Panel divPanelBody = Back.GeneraorHTML.div("", "panel-body");


            List<DAL.CATEGORIA_PRODUCTOS> lstSubCate = BLL.CATEGORIA_PRODUCTOS.getByPadre(item.ID_CATE_PRODUCTO);

            divPanelBody.Controls.Add(fillFiltroCategoria(lstSubCate, item.ID_CATE_PRODUCTO));

            foreach (var subCate in lstSubCate)
            {
                List<DAL.PRODUCTOS> lstProd = BLL.PRODUCTOS.getByCate(subCate.ID_CATE_PRODUCTO);
                foreach (var prod in lstProd)
                {
                    divPanelBody.Controls.Add(fillProductosCategoria(prod, subCate.ID_CATE_PADRE));
                }
            }

            divCuerpo.Controls.Add(divPanelBody);

            return divCuerpo;
        }

        private Panel fillProductosCategoria(DAL.PRODUCTOS prod, int catePadre)
        {
            List<Back.Estilos> lstEstilo = new List<Back.Estilos>();

            lstEstilo.Add(new Back.Estilos("background-color", "#ffffff !important"));
            lstEstilo.Add(new Back.Estilos("border-color", "#bbbbbb"));
            lstEstilo.Add(new Back.Estilos("border-width", "1px"));
            lstEstilo.Add(new Back.Estilos("border-style", "solid"));

            //CONTENEDOR PRODUCTO
            Panel divCuerpoProductos = Back.GeneraorHTML.div("", string.Format("info-box bg-yellow padre_{0} categoria_{1}",
                catePadre, prod.ID_CATE_PRODUCTO), lstEstilo);
            //DIV FILA BOOTSTRAP

            //IMGEN PRODUCTO
            HtmlGenericControl spanImagenProducto = Back.GeneraorHTML.generico("", "info-box-icon", "span",
                new List<Back.Estilos>()
                    {new Back.Estilos("line-height","0") });
            spanImagenProducto.Controls.Add(Back.GeneraorHTML.imagen("", "", string.Format("../Back/img/{0}", prod.IMAGEN),
                new List<Back.Estilos>()
                        {new Back.Estilos("height","100%") }));
            divCuerpoProductos.Controls.Add(spanImagenProducto);
            //DIV CONTENIDO PRODUCTO
            Panel divInfoBox = Back.GeneraorHTML.div("", "info-box-content", new List<Back.Estilos>()
                        {new Back.Estilos("color","#353535") });

            //DIV COLUMNA DESCRIPCION PRODUCTO
            Panel divColDescripcion = Back.GeneraorHTML.div("", "col-xs-10");
            //NOMBRE PRODUCTO
            HtmlGenericControl spanNombre = Back.GeneraorHTML.generico("", "info", "span",
                new List<Back.Estilos>()
                    {new Back.Estilos("color","#dd4b39"), new Back.Estilos("font-weight","800") });
            spanNombre.InnerHtml = prod.NOMBRE;
            divColDescripcion.Controls.Add(spanNombre);
            //PRECIO PRODUCTO
            HtmlGenericControl spanPrecio = Back.GeneraorHTML.generico("", "info-box-number", "span");
            spanPrecio.InnerHtml = string.Format("{0:c}", prod.PRECIO);
            divColDescripcion.Controls.Add(spanPrecio);
            //BARRA SEPARADORA
            Panel divProgress = Back.GeneraorHTML.div("", "progress");
            divProgress.Controls.Add(Back.GeneraorHTML.div("", "progress-bar", new List<Back.Estilos>()
                        {new Back.Estilos("color","#353535"), new Back.Estilos("background","#9e9e9e") }));
            divColDescripcion.Controls.Add(divProgress);
            //CARACTERISTICAS PRODUCTOS
            HtmlGenericControl spanDescripcion = Back.GeneraorHTML.generico("", "progress-description", "span")
                ;
            spanDescripcion.InnerHtml = prod.CARACTERISTICAS;
            divColDescripcion.Controls.Add(spanDescripcion);
            divInfoBox.Controls.Add(divColDescripcion);

            divCuerpoProductos.Controls.Add(divInfoBox);
            divCuerpoProductos.Controls.Add(fillAcciones(prod, catePadre));
            return divCuerpoProductos;

        }
        private Panel fillAcciones(DAL.PRODUCTOS prod, int catePadre)
        {
            Panel acciones = Back.GeneraorHTML.div("", "col-xs-1",
                new List<Back.Estilos>()
                        {new Back.Estilos("display","flex"), new Back.Estilos("justify-content","center"),
                new Back.Estilos("align-items","center"), new Back.Estilos("min-height","80px"),
                new Back.Estilos("text-align","right")});

            HtmlGenericControl ul = Back.GeneraorHTML.generico("", "", "ul");

            HtmlGenericControl addLi = Back.GeneraorHTML.generico("", "", "li");
            HtmlAnchor a = Back.GeneraorHTML.anchor(prod.ID.ToString(), "", "javascript:");
            a.Attributes.Add("onclick", string.Format("addSinTag('{0}')", prod.ID));
            HtmlGenericControl addSpan = Back.GeneraorHTML.generico("", "fa fa-plus-circle", "span",
                new List<Back.Estilos>()
                        {new Back.Estilos("font-size","34px"), new Back.Estilos("color","#3c8dbc")});
            a.Controls.Add(addSpan);
            addLi.Controls.Add(a);
            acciones.Controls.Add(addLi);
            HtmlGenericControl addTags = Back.GeneraorHTML.generico("", "", "li");
            HtmlGenericControl addSpanTags = Back.GeneraorHTML.generico("", "fa fa-plus-circle", "span",
                new List<Back.Estilos>()
                        {new Back.Estilos("font-size","34px"), new Back.Estilos("color","#FF9800")});
            addSpanTags.Attributes.Add("onclick", "add_li(this)");
            addTags.Controls.Add(addSpanTags);
            acciones.Controls.Add(new LiteralControl("&nbsp;&nbsp;"));
            acciones.Controls.Add(addTags);
            return acciones;

        }
        private Panel fillFiltroCategoria(List<DAL.CATEGORIA_PRODUCTOS> lstSubCate, int catePadre)
        {
            Panel divFiltroCategorias = Back.GeneraorHTML.div("", "", new List<Back.Estilos>()
                        {new Back.Estilos("padding","10px"), new Back.Estilos("padding-left","0px") });
            HtmlAnchor aTodas = Back.GeneraorHTML.anchor("todas", "btn btn-info", "#");
            aTodas.Attributes.Add("onclick", "filtros('todas', 'padre_" + catePadre + "', '')");
            aTodas.InnerHtml = "TODO";
            aTodas.Style.Add("margin", "3px");
            divFiltroCategorias.Controls.Add(aTodas);
            foreach (var subcate in lstSubCate)
            {
                aTodas = Back.GeneraorHTML.anchor("", "btn btn-info", "#");
                aTodas.Attributes.Add(
                    "onclick", "filtros('', 'padre_" + catePadre + "', 'categoria_" + subcate.ID_CATE_PRODUCTO + "')");
                aTodas.InnerHtml = subcate.DESCRIPCION.ToUpper();
                aTodas.Style.Add("margin", "3px");
                divFiltroCategorias.Controls.Add(aTodas);
            }
            return divFiltroCategorias;
        }
    }
}