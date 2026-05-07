using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb
{
    public partial class WebForm1 : System.Web.UI.Page, System.Web.UI.ICallbackEventHandler
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Obtenemos el nombre del control Dropdown en el cliente
            //string nomLista = this.ddlCategorias.ClientID;
            //Código JavaScript que averigua el elemento seleccionado en la lista
            string jsItem = string.Format("document.getElementById('{0}').value", 20);
            //Este es el nombre de la función de cliente que lanza el "CallBack"
            int id_empresa = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_empresa"]);
            int id_sucursal = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["id_sucursal"]);

            //Ahora se asigna esto al evento clic del botón
            List<DAL.PRODUCTOS> lstProd = BLL.PRODUCTOS.read(id_empresa, id_sucursal);
            foreach (var item in lstProd)
            {
                string jsCBFunc = Page.ClientScript.GetCallbackEventReference(this, item.ID.ToString(),
                "ActualizaVista", "null", "MuestraError", true);
                HtmlAnchor a = Back.GeneraorHTML.anchor("", "btn btn-default", "#");
                //a.Attributes.Add("role", "button");
                //a.Attributes.Add("data-toggle", "modal");
                a.InnerHtml = item.NOMBRE;
                a.Attributes.Add("onClick", string.Format("javascript:{0}", jsCBFunc));
                divProd.Controls.Add(a);
            }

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
            List<DAL.TAGS_PRODUCTOS> lst = BLL.TAGS_PRODUCTOS.getByProducto(int.Parse(eventArgument));
            StringBuilder html = new StringBuilder();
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
            html.AppendLine("<textarea class=\"form-control\"></textarea>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");

            html.AppendLine("<ul id=\"lista\" class=\"list-inline nameList\"></ul>");

            resCallBack = html.ToString();
        }

        #endregion
    }
}