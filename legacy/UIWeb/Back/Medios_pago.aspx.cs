using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Medios_pago : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    fillMedios();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       
        protected List<ListItem> Tipos()
        {
            List<ListItem> items = new List<ListItem>();
            items.Add(new ListItem("1", "EFectivo"));
            items.Add(new ListItem("2", "T.Debito"));
            items.Add(new ListItem("3", "T.Credito"));
            return items;
        }
        protected void fillMedios()
        {
            gvMedios.DataSource = DAL.TB_MEDIOS_PAGO.read();
            gvMedios.DataBind();
            if (gvMedios.Rows.Count > 0)
            {
                gvMedios.UseAccessibleHeader = true;
                gvMedios.HeaderRow.TableSection = TableRowSection.TableHeader;
            }
            //uPanelCliente.Update();
        }

        protected void gvMedios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lbtnActivar = (LinkButton)e.Row.FindControl("lbtnActivar");
                    LinkButton lbtnDesactivar = (LinkButton)e.Row.FindControl("lbtnDesactivar");
                    LinkButton lbtnPorDefecto = (LinkButton)e.Row.FindControl("lbtnPorDefecto");
                    LinkButton lbtnNoDefecto = (LinkButton)e.Row.FindControl("lbtnNoDefecto");
                    DAL.TB_MEDIOS_PAGO obj = (DAL.TB_MEDIOS_PAGO)e.Row.DataItem;
                    if (obj.ACTIVA)
                    {
                        lbtnActivar.Visible = false;
                        lbtnDesactivar.Visible = true;
                    }
                    else
                    {
                        lbtnActivar.Visible = true;
                        lbtnDesactivar.Visible = false;
                    }
                    if (obj.POR_DEFECTO)
                    {
                        lbtnPorDefecto.Visible = true;
                        lbtnNoDefecto.Visible = false;
                    }
                    else
                    {
                        lbtnPorDefecto.Visible = false;
                        lbtnNoDefecto.Visible = true;
                    }
                    DropDownList ddListTipoMov = (DropDownList)e.Row.FindControl("ddListTipoMov");
                    ddListTipoMov.SelectedIndex =
                        ddListTipoMov.Items.IndexOf(ddListTipoMov.Items.FindByValue(obj.ID_TIPO_PAGO.ToString()));

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void gvMedios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvMedios.PageSize * gvMedios.PageIndex);
            try
            {
                if (e.CommandName == "Page")
                    return;

                int ID = Convert.ToInt32(gvMedios.DataKeys[indicePaginado].Values["id"]);
                //if (e.CommandName == "editar")
                //uPanelCliente.Update();
                if (e.CommandName == "desactivar")
                {
                    DAL.TB_MEDIOS_PAGO.activaDesactiva(ID, false);
                    fillMedios();
                }
                if (e.CommandName == "activar")
                {
                    DAL.TB_MEDIOS_PAGO.activaDesactiva(ID, true);
                    fillMedios();
                }
                if (e.CommandName == "por_defecto")
                {
                    DAL.TB_MEDIOS_PAGO.activapordefecto(ID, false);
                    fillMedios();
                }
                if (e.CommandName == "no_defecto")
                {
                    DAL.TB_MEDIOS_PAGO.activapordefecto(ID, true);
                    fillMedios();
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //txtError.InnerText = ex.Message;
                //divError.Visible = true;
            }
        }

        protected void btnAceptar_ServerClick(object sender, EventArgs e)
        {
            try
            {
                DAL.TB_MEDIOS_PAGO obj;
                if (hID.Value == string.Empty)
                    obj = new DAL.TB_MEDIOS_PAGO();
                else
                    obj = DAL.TB_MEDIOS_PAGO.getByPk(int.Parse(hID.Value));
                if (!string.IsNullOrEmpty(txtTarjeta.Text))
                {
                    obj.NOMBRE = txtTarjeta.Text.ToUpper();
                    obj.ACTIVA = chkActiva.Checked;
                    //obj.FECHA_ALTA = DateTime.Now;
                    obj.POR_DEFECTO = false;
                    obj.ID_TIPO_PAGO = Convert.ToInt32(ddListTipoMov.SelectedValue);
                    if (hID.Value == string.Empty)
                        DAL.TB_MEDIOS_PAGO.insert(obj);
                    else
                        DAL.TB_MEDIOS_PAGO.update(obj);
                    fillMedios();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddListTipoMov_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}