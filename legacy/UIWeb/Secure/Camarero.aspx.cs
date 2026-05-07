using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb.Secure
{
    public partial class Camarero : System.Web.UI.Page, System.Web.UI.ICallbackEventHandler
    {
        [WebMethod]
        public static string addItemComanda(int idProd, int idVenta, int idUsuario, int id_empresa, int id_sucursal)
        {
            DAL.DETALLE_COMANDA obj = new DAL.DETALLE_COMANDA();
            obj.FECHA_AGREGA = DateTime.Now;
            obj.ID_COMANDA = idVenta;
            obj.ID_PRODUCTO = idProd;
            obj.USUARIO_AGREGA = idUsuario;
            obj.ID_EMPRESA = id_empresa;
            obj.ID_SUCURSAL = id_sucursal;
            DAL.PRODUCTOS objProd = DAL.PRODUCTOS.getByPk(idProd, id_empresa, id_sucursal);
            obj.PRECIO = objProd.PRECIO;
            DAL.DETALLE_COMANDA.insert(obj);
            int cant = BLL.DETALLE_COMANDA.getByVta(idVenta, id_empresa, id_sucursal).Count;
            return cant.ToString();

        }
        [WebMethod]
        public static string addItemTagComanda(int idProd, int idVenta, int cantidad, int idUsuario,
            List<Tags> tags, string obs, int id_empresa, int id_sucursal)
        {
            //List<Tags> lstTag = JsonConvert.DeserializeObject<List<Tags>>(tags);
            DAL.DETALLE_COMANDA obj = new DAL.DETALLE_COMANDA();
            obj.FECHA_AGREGA = DateTime.Now;
            obj.ID_COMANDA = idVenta;
            obj.ID_PRODUCTO = idProd;
            obj.USUARIO_AGREGA = idUsuario;
            obj.OBS = obs;
            obj.ID_EMPRESA = id_empresa;
            obj.ID_SUCURSAL = id_sucursal;
            DAL.PRODUCTOS objProd = DAL.PRODUCTOS.getByPk(idProd, id_empresa, id_sucursal);
            obj.PRECIO = objProd.PRECIO;
            List<DAL.TAGS_X_COMANDA> lst = new List<DAL.TAGS_X_COMANDA>();
            DAL.TAGS_X_COMANDA objT = new DAL.TAGS_X_COMANDA();
            foreach (var item in tags)
            {
                objT = new DAL.TAGS_X_COMANDA();
                objT.ID_TAG = int.Parse(item.id);
                lst.Add(objT);
            }
            for (int i = 0; i < cantidad; i++)
            {
                BLL.DETALLE_COMANDA.insert(obj, lst);
            }

            int cant = BLL.DETALLE_COMANDA.getByVta(idVenta, id_empresa, id_sucursal).Count;
            return cant.ToString();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            HtmlGenericControl mnuCamarero = this.Master.FindControl("mnuCamarero") as HtmlGenericControl;
            mnuCamarero.Visible = true;
            HtmlGenericControl mnuCompra = this.Master.FindControl("mnuCompra") as HtmlGenericControl;
            mnuCompra.Visible = true;

            HtmlGenericControl mnuNroMesa = this.Master.FindControl("mnuNroMesa") as HtmlGenericControl;
            HtmlGenericControl a = Back.GeneraorHTML.generico("", "", "p");
            a.Style.Add("font-size", "24px");
            a.Style.Add("font-size", "24px");
            a.Style.Add("padding-top", "15px");
            a.Style.Add("color", "white");

            a.InnerHtml = string.Format("<i class=\"fa fa-coffee\"></i>&nbsp;<strong>Mesa: <span id>{0}</span></strong>",
                Request.QueryString["Mesa"].ToString());
            mnuNroMesa.Controls.Add(a);

            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            List<DAL.DETALLE_COMANDA> lst = BLL.DETALLE_COMANDA.getByVta(Convert.ToInt32(Request.QueryString["idVenta"].ToString()), 
                id_empresa, id_sucursal);
            HtmlGenericControl lblCantVta = this.Master.FindControl("lblCantVta") as HtmlGenericControl;
            lblCantVta.Visible = true;
            lblCantVta.InnerText = lst.Count.ToString();

            //
            if (Request.QueryString["idMesa"] == null)
                Response.Redirect("Mesas.aspx");
            else
                hIdVenta.Value = Request.QueryString["idVenta"].ToString();
            hIdUsuario.Value = Request.Cookies["UserSimpleResto"]["Id"];
            if (!IsPostBack)
            {
                fillMenu();
            }


            //Obtenemos el nombre del control Dropdown en el cliente
            //string nomLista = this.ddlCategorias.ClientID;
            //Código JavaScript que averigua el elemento seleccionado en la lista
            //string jsItem = string.Format("document.getElementById('{0}').value", 20);
            //Este es el nombre de la función de cliente que lanza el "CallBack"

            //Ahora se asigna esto al evento clic del botón
            //List<DAL.PRODUCTOS> lstProd = BLL.PRODUCTOS.read();
            //foreach (var item in lstProd)
            //{
            //    string jsCBFunc = Page.ClientScript.GetCallbackEventReference(this, item.ID.ToString(),
            //    "ActualizaVista", "null", "MuestraError", true);
            //    HtmlAnchor a1 = Back.GeneraorHTML.anchor("", "btn btn-default", "#");
            //    //a.Attributes.Add("role", "button");
            //    //a.Attributes.Add("data-toggle", "modal");
            //    a1.InnerHtml = item.NOMBRE;
            //    a1.Attributes.Add("onClick", string.Format("javascript:{0}", jsCBFunc));
            //    divProd.Controls.Add(a1);
            //}

            //this.modal.Attributes["onClick"] = string.Format("javascript:{0}", jsCBFunc);
        }

        #region Miembros de ICallbackEventHandler

        private string resCallBack = "";

        string ICallbackEventHandler.GetCallbackResult()
        {
            return resCallBack;
        }

        void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
        {
            int idProd = int.Parse(eventArgument);
            List<DAL.TAGS_PRODUCTOS> lst = BLL.TAGS_PRODUCTOS.getByProducto(idProd);
            StringBuilder html = new StringBuilder();
            html.AppendLine(string.Format("<span id=spanProducto style=\"display:none;\">{0}</span><br/>", idProd));
            html.AppendLine("<ul class=\"list-inline\" id=\"disponibles\">");
            foreach (var item in lst)
            {
                html.AppendLine(string.Format(
                    "<li ID={0}> <span id={0} style=\"padding: 10px;cursor: pointer;\" onclick ='add_li(this)' class=\"label bg-primary\">{1}</span></li>",
                    item.ID, item.TAG));
            }
            html.AppendLine("</ul>");

            html.AppendLine("<div class=\"row\" style=\"margin-top: 10px;\">");
            html.AppendLine("<div class=\"col-md-12\">");
            html.AppendLine("<div class=\"form-group\">");
            html.AppendLine("<label>Otros</label>");
            html.AppendLine("<textarea class=\"form-control\" id=\"txtObs\"></textarea>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");

            html.AppendLine("<ul id=\"lista\" class=\"list-inline nameList\"></ul>");
            hIdProd.Value = idProd.ToString();

            resCallBack = html.ToString();
        }

        #endregion

        private void fillMenu()
        {
            try
            {
                int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
                int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);
                int i = 0;
                List<DAL.CATEGORIA_PRODUCTOS> lstCate = BLL.CATEGORIA_PRODUCTOS.getRaiz(id_empresa, id_sucursal);
                //lstCate.AddRange(DAL.CATEGORIA_PRODUCTOS.getRaizConProductos());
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
                lblTitulo.Attributes.Add("href", string.Format("#ContentPlaceHolder1_collapse_{0}", item.ID_CATE_PRODUCTO));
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
            if (item.SUBCATEGORIA)
            {
                divPanelBody.Controls.Add(fillFiltroCategoria(lstSubCate, item.ID_CATE_PRODUCTO));

                foreach (var subCate in lstSubCate)
                {
                    List<DAL.PRODUCTOS> lstProd = BLL.PRODUCTOS.getByCate(subCate.ID_CATE_PRODUCTO);
                    foreach (var prod in lstProd)
                    {
                        divPanelBody.Controls.Add(fillProductosCategoria(prod, subCate.ID_CATE_PADRE));
                    }
                }
            }
            else
            {
                List<DAL.PRODUCTOS> lstProd = BLL.PRODUCTOS.getByCate(item.ID_CATE_PRODUCTO);
                foreach (var prod in lstProd)
                {
                    divPanelBody.Controls.Add(fillProductosCategoria(prod, item.ID_CATE_PADRE));
                }
            }

            //lstSubCate = DAL.CATEGORIA_PRODUCTOS.getRaizConProductos();
            //foreach (var subCate in lstSubCate)
            //{
            //    List<DAL.PRODUCTOS> lstProd = BLL.PRODUCTOS.getByCate(subCate.ID_CATE_PRODUCTO);
            //    foreach (var prod in lstProd)
            //    {
            //        divPanelBody.Controls.Add(fillProductosCategoria(prod, subCate.ID_CATE_PADRE));
            //    }
            //}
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
            //HtmlGenericControl spanImagenProducto = Back.GeneraorHTML.generico("", "info-box-icon", "span",
            //    new List<Back.Estilos>()
            //        {new Back.Estilos("line-height","0") ,  new Back.Estilos("background", "rgba(0, 0, 0, 0)"),
            //    new Back.Estilos("padding","5px;")});
            //spanImagenProducto.Controls.Add(Back.GeneraorHTML.imagen("", "", string.Format("../Back/img/{0}", prod.IMAGEN),
            //    new List<Back.Estilos>()
            //            {new Back.Estilos("height","100%") }));
            //divCuerpoProductos.Controls.Add(spanImagenProducto);
            //DIV CONTENIDO PRODUCTO
            Panel divInfoBox = Back.GeneraorHTML.div("", "info-box-content", new List<Back.Estilos>()
                        {new Back.Estilos("color","#353535"),
                        new Back.Estilos("margin-left", "0px") });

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

            //HtmlGenericControl ul = Back.GeneraorHTML.generico("", "", "ul");

            //HtmlGenericControl addLi = Back.GeneraorHTML.generico("", "", "li");

            //HtmlAnchor a = Back.GeneraorHTML.anchor(prod.ID.ToString(), "", "javascript:");
            //a.Attributes.Add("onclick", string.Format("addSinTag('{0}')", prod.ID));
            //HtmlGenericControl addSpan = Back.GeneraorHTML.generico("", "fa fa-plus-circle", "span",
            //    new List<Back.Estilos>()
            //            {new Back.Estilos("font-size","34px"), new Back.Estilos("color","#3c8dbc")});
            //a.Controls.Add(addSpan);
            //addLi.Controls.Add(a);
            //acciones.Controls.Add(addLi);


            string jsCBFunc = Page.ClientScript.GetCallbackEventReference(this, prod.ID.ToString(),
            "ActualizaVista", "null", "MuestraError", true);

            HtmlGenericControl addTags = Back.GeneraorHTML.generico("btnAddPedido", "", "li");
            HtmlGenericControl addSpanTags = Back.GeneraorHTML.generico("", "fa fa-plus-square hov", "span",
                new List<Back.Estilos>()
                        {new Back.Estilos("font-size","34px"), new Back.Estilos("color","#3c8dbc"), new Back.Estilos("cursor","pointer")});

            addSpanTags.Attributes.Add("onclick", string.Format("javascript:{0}", jsCBFunc));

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
                aTodas = Back.GeneraorHTML.anchor("todas", "btn btn-info", "#");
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