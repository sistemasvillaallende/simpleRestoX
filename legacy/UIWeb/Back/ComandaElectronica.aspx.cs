using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class ComandaElectronica : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Cookies["UserSimpleResto"] == null)
                    Response.Redirect("index.aspx");
                string categorias = Request.QueryString["idCocina"];

                DAL.COCINAS objCocina = DAL.COCINAS.getByPk(
                    int.Parse(categorias));
                lblCocina.InnerHtml = string.Format("Cocina: {0}",
                    objCocina.DESCRIPCION);

                hCates.Value = categorias;
                string javaScript = "mueveReloj(" + categorias + ");";
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "script",
                    javaScript, true);

                hIdUsuario.Value = Request.Cookies["UserSimpleResto"]["Id"];



                //List<DAL.TURNOS> lstHuerfanos = DAL.TURNOS.getHuerfanos(idUsuario);
                //if (lstHuerfanos.Count != 0)
                //    Response.Redirect(string.Format("Llamada.aspx?id={0}", lstHuerfanos[0].ID));
            }
        }

        [WebMethod]
        public static string actualizaTurnos(string cates, string estado, int id_empresa, int id_sucursal)
        {
            if (cates.All(char.IsDigit))
            {
                StringBuilder ret = new StringBuilder();

                List<DAL.COMANDA_ELECTRONICA> lst = DAL.COMANDA_ELECTRONICA.read(
                    int.Parse(cates), int.Parse(estado));
                TimeSpan tiempoDiferencia;
                JSonReturn obj = new JSonReturn();
                var result = lst.GroupBy(test => test.LOTE)
                       .Select(grp => grp.First().LOTE)
                       .ToList().OrderBy(l => l);
                StringBuilder html = new StringBuilder();
                int i = 0;
                if (estado == "0")
                    html.AppendLine("<h3>Comandas en Espera</h3>");
                else
                    html.AppendLine("<h3>Comandas en Proceso</h3>");

                foreach (var item2 in result)
                {
                    List<DAL.COMANDA_ELECTRONICA> lst2 = lst.FindAll(l => l.LOTE == item2);
                    DAL.LOTE objLote = DAL.LOTE.getByPk(item2, id_empresa, id_sucursal);
                    if (objLote.ESTADO == 0)
                        html.AppendLine("<div class=\"box\" style=\"border-top: 3px solid red;\">");
                    else
                        html.AppendLine("<div class=\"box\" style=\"border-top: 3px solid green;\">");
                    html.AppendLine("<div class=\"box-header\">");
                    html.AppendLine("<div class=\"col-md-5\">");
                    html.AppendLine(string.Format(
                        "<h3 class=\"box-title\">Comanda: {0} / {1}</h3>",
                        objLote.ID_COMANDA, objLote.ID));
                    html.AppendLine(string.Format("<h4>{0} - Mesa: {1}</h4>",
                        objLote.NOMBRE_SALON, objLote.NRO_MESA));
                    html.AppendLine("</div>");
                    html.AppendLine("<div class=\"col-md-4\">");
                    html.AppendLine(string.Format(
                        "<h3 class=\"box-title\">Hora: <strong>{0}</strong></h3>",
                        objLote.FECHA_ENVIA.ToShortTimeString()));
                    tiempoDiferencia = DateTime.Now - objLote.FECHA_ENVIA;
                    html.AppendLine(string.Format("<h4>Espera: <strong>{0:%h} hs. {0:%m} minútos</strong></h4>",
                        tiempoDiferencia));
                    html.AppendLine("</div>");


                    html.AppendLine("<div class=\"col-md-3\">");
                    if (objLote.ESTADO == 0)
                    {
                        html.AppendLine(string.Format(
                        "<a class=\"btn btn-success pull-right\" onclick=\"tomarComanda({0},{1})\">",
                        item2, cates));
                        html.AppendLine("<i class=\"fa fa-check\"></i>");
                        html.AppendLine("</a>");
                        html.AppendLine(string.Format(
                            "<a class=\"btn btn-danger pull-right\"\">",
                            item2, cates));
                        html.AppendLine("<i class=\"fa fa-remove\"></i>");
                        html.AppendLine("</a>");
                    }
                    else
                    {
                        html.AppendLine(string.Format("<a class=\"btn btn-success pull-right\" onclick=\"cerrarComanda({0},{1})\">",
                            item2, cates));
                        html.AppendLine("<i class=\"fa fa-check\"></i>");
                        html.AppendLine("</a>");
                        html.AppendLine(string.Format(
                            "<a class=\"btn btn-warning pull-right\" onclick=\"volverComanda({0},{1})\">",
                            item2, cates));
                        html.AppendLine("<i class=\"fa fa-sign-out\"></i>");
                        html.AppendLine("</a>");
                    }
                    html.AppendLine("</div>");
                    html.AppendLine("</div>");
                    foreach (var item3 in lst2)
                    {
                        html.AppendLine("<div class=\"box-body no-padding\">");
                        html.AppendLine("<table class=\"table table-condensed\">");
                        html.AppendLine("<tbody>");
                        html.AppendLine("<tr>");
                        html.AppendLine(string.Format(
                            "<td style=\"width:15%; vertical-align: middle; padding-left:25px;\"><img alt=\"imagen\" src=\"img/{0}\"</td>",
                            item3.IMAGEN));
                        html.AppendLine(string.Format("<td style=\"width:40%; vertical-align: middle;\">{0}</td>", item3.PRODUCTO));
                        html.AppendLine(string.Format("<td style=\"width:40%; vertical-align: middle;\">{0}</td>", item3.OBS));
                        html.AppendLine("<td style=\"width:5%; vertical-align: middle;\"><a href\"#\"><span style=\"color:red;\" class=\"fa fa-remove\"></span></a></td>");
                        html.AppendLine("</tr>");
                        html.AppendLine("</tbody>");
                        html.AppendLine("</table>");
                        html.AppendLine("</div>");
                    }
                    i++;
                    html.AppendLine("</div>");
                }

                //if (lst.Count > 0)
                //{
                //    foreach (var item in lst)
                //    {
                //        ret.AppendLine("<tr role=\"row\" class=\"odd\">");
                //        ret.AppendLine(string.Format("<td class=\"sorting_1\">{0}</td>", item.FECHA_AGREGA.ToShortTimeString()));
                //        ret.AppendLine(string.Format("<td><img alt=\"imagen\" src=\"img/{0}\"</td>", item.IMAGEN));
                //        ret.AppendLine(string.Format("<td>{0}</td>", item.SALON));
                //        ret.AppendLine(string.Format("<td>{0}</td>", item.NUMERO_MESA));
                //        ret.AppendLine(string.Format("<td>{0}</td>", item.PRODUCTO));
                //        ret.AppendLine(string.Format("<td>{0}</td>", item.OBS));
                //        tiempoDiferencia = DateTime.Now - item.FECHA_AGREGA;
                //        ret.AppendLine(string.Format("<td>{0}</td>", string.Format("{0:%h} horas {0:%m} minútos", tiempoDiferencia)));
                //        ret.AppendLine("</tr>");
                //    }

                //    obj.html = ret.ToString();
                //    obj.codigo = lst[0].ID_DETALLE_COMANDA.ToString();
                //    obj.idTurno = lst[0].ID_COMANDA;
                //    tiempoDiferencia = DateTime.Now - lst[0].FECHA_AGREGA;
                //    obj.tiempoEspera = string.Format("{0:%h} horas {0:%m} minútos", tiempoDiferencia);
                //}
                //else
                //    ret.AppendLine("No hay comandas en espera de atención");
                //return JsonConvert.SerializeObject(obj);
                return html.ToString();
            }
            else
                return string.Empty;
        }

        [WebMethod]
        public static string tomarComanda(string lote, int id_empresa, int id_sucursal)
        {

            List<DAL.DETALLE_COMANDA> lst = DAL.DETALLE_COMANDA.getByLote(int.Parse(lote), id_empresa, id_sucursal);
            foreach (var item in lst)
            {
                DAL.DETALLE_COMANDA.updateEstado(item.ID, 3, id_empresa, id_sucursal);
            }
            DAL.LOTE obj = DAL.LOTE.getByPk(int.Parse(lote), id_empresa, id_sucursal);
            obj.ESTADO = 2;
            DAL.LOTE.updateEstado(obj);

            return lst[0].ID_COCINA.ToString();

        }
        [WebMethod]
        public static string volverComanda(string lote, int id_empresa, int id_sucursal)
        {
            List<DAL.DETALLE_COMANDA> lst = DAL.DETALLE_COMANDA.getByLote(int.Parse(lote), id_empresa, id_sucursal);
            foreach (var item in lst)
            {
                DAL.DETALLE_COMANDA.updateEstado(item.ID, 1, id_empresa, id_sucursal);
            }
            DAL.LOTE obj = DAL.LOTE.getByPk(int.Parse(lote), id_empresa, id_sucursal);
            obj.ESTADO = 0;
            DAL.LOTE.updateEstado(obj);
            return lst[0].ID_COCINA.ToString();

        }
        [WebMethod]
        public static string cerrarComanda(string lote, int id_empresa, int id_sucursal)
        {
            List<DAL.DETALLE_COMANDA> lst = DAL.DETALLE_COMANDA.getByLote(int.Parse(lote), id_empresa, id_sucursal);
            foreach (var item in lst)
            {
                DAL.DETALLE_COMANDA.updateEstado(item.ID, 2, id_empresa, id_sucursal);
            }
            DAL.LOTE obj = DAL.LOTE.getByPk(int.Parse(lote), id_empresa, id_sucursal);
            obj.ESTADO = 1;
            DAL.LOTE.updateEstado(obj);
            return lst[0].ID_COCINA.ToString();

        }
    }
}