using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public class GeneraorHTML
    {
        public static Panel div(string id, string clase, List<Back.Estilos> lstEstilos)
        {
            Panel div = new Panel();
            if (id != string.Empty)
                div.ID = id;
            if (clase != string.Empty)
                div.CssClass = clase;
            foreach (var item in lstEstilos)
            {
                div.Style.Add(item.nombre, item.valor);
            }
            return div;
        }
        public static Panel div(string id, string clase)
        {
            Panel div = new Panel();
            if (id != string.Empty)
                div.ID = id;
            if (clase != string.Empty)
                div.CssClass = clase;
            return div;
        }
        public static HtmlAnchor anchor(string id, string clase, string hRef, List<Back.Estilos> lstEstilos)
        {
            HtmlAnchor a = new HtmlAnchor();
            if (id != string.Empty)
                a.ID = id;
            if (clase != string.Empty)
                a.Attributes.Add("class",clase);
            if (hRef != string.Empty)
                a.HRef = hRef;
            foreach (var item in lstEstilos)
            {
                a.Style.Add(item.nombre, item.valor);
            }
            return a;
        }
        public static HtmlAnchor anchor(string id, string clase, string hRef)
        {
            HtmlAnchor a = new HtmlAnchor();
            if (id != string.Empty)
                a.ID = id;
            if (clase != string.Empty)
                a.Attributes.Add("class", clase);
            if (hRef != string.Empty)
                a.HRef = hRef;
            return a;
        }
        public static HtmlImage imagen(string id, string clase, string src, List<Back.Estilos> lstEstilos)
        {
            HtmlImage a = new HtmlImage();
            if (id != string.Empty)
                a.ID = id;
            if (clase != string.Empty)
                a.Attributes.Add("class", clase);
            if (src != string.Empty)
                a.Src = src;
            foreach (var item in lstEstilos)
            {
                a.Style.Add(item.nombre, item.valor);
            }
            return a;
        }
        public static HtmlImage imagen(string id, string clase, string src)
        {
            HtmlImage a = new HtmlImage();
            if (id != string.Empty)
                a.ID = id;
            if (clase != string.Empty)
                a.Attributes.Add("class", clase);
            if (src != string.Empty)
                a.Src = src;
            return a;
        }
        public static HtmlGenericControl generico(string id, string clase, string tagName, List<Back.Estilos> lstEstilos)
        {
            HtmlGenericControl a = new HtmlGenericControl();
            if (id != string.Empty)
                a.ID = id;
            if (clase != string.Empty)
                a.Attributes.Add("class", clase);
            foreach (var item in lstEstilos)
            {
                a.Style.Add(item.nombre, item.valor);
            }
            return a;
        }
        public static HtmlGenericControl generico(string id, string clase, string tagName)
        {
            HtmlGenericControl a = new HtmlGenericControl();
            if (id != string.Empty)
                a.ID = id;
            if (tagName != string.Empty)
                a.TagName = tagName;
            if (clase != string.Empty)
                a.Attributes.Add("class", clase);
            return a;
        }
      
    }
}