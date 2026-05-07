using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Tipos_Movimientos : System.Web.UI.Page
    {

        #region Declaracion de Variables y Objetos
        //bool ok = false;
        //int intPageSize = 6;
        int intPage = 0;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                //CargarCombos();
            }
            BindList();
        }


        protected void BindList()
        {
            gvTiposmovimiento.DataSource = BLL.TIPOS_MOVIMIENTOS_CUENTAS.read();
            gvTiposmovimiento.DataBind();
        }

        protected void gvTiposmovimiento_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#FFCC80'");
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF'");

                DAL.TIPOS_MOVIMIENTOS_CUENTAS oTM = (DAL.TIPOS_MOVIMIENTOS_CUENTAS)e.Row.DataItem;
                Label lblDes_tipo_movimiento = (Label)e.Row.FindControl("lblDes_tipo_movimiento");


                //switch (oTM.INGRESO)
                //{
                //  case true:
                //    {
                //      lblDes_tipo_movimiento.CssClass = "btn btn-success";
                //      break;
                //    }
                //  case false:
                //    {
                //      lblDes_tipo_movimiento.CssClass = "btn btn-danger";
                //      break;
                //    }
                //}

                lblDes_tipo_movimiento.Text = oTM.DES_TIPO_MOVIMIENTO;


                CheckBox chkBancario = (CheckBox)e.Row.FindControl("chkBancario");
                chkBancario.Checked = oTM.BANCARIO;

                CheckBox chkIngreso = (CheckBox)e.Row.FindControl("chkIngreso");
                chkIngreso.Checked = oTM.INGRESO;
            }
        }

        protected void gvTiposmovimiento_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int index = Convert.ToInt32(e.CommandArgument);
            int indicePaginado = index - (gvTiposmovimiento.PageSize * gvTiposmovimiento.PageIndex);
            int id_tipo_movimiento = 0;
            try
            {
                if (e.CommandName == "Page")
                    return;

                id_tipo_movimiento = Convert.ToInt32(gvTiposmovimiento.DataKeys[indicePaginado].Values["id_tipo_movimiento"]);
                hId_movimiento.Value = id_tipo_movimiento.ToString();

                if (e.CommandName == "editar")
                {
                    DAL.TIPOS_MOVIMIENTOS_CUENTAS obj = BLL.TIPOS_MOVIMIENTOS_CUENTAS.getByPk(id_tipo_movimiento);
                    txtDescripcion_mov.Text = obj.DES_TIPO_MOVIMIENTO;
                    chkBancario.Checked = obj.BANCARIO;
                    chkIngreso.Checked = obj.INGRESO;
                    txtDescripcion_mov.Focus();
                    //uPanelCliente.Update();
                    lbtnNuevo_ModalPopupExtender.Show();
                }
                if (e.CommandName == "eliminar")
                {
                    BLL.TIPOS_MOVIMIENTOS_CUENTAS.delete(id_tipo_movimiento);
                    BindList();
                }
                //if (e.CommandName == "contactos")
                //{
                //  Response.Redirect(string.Format("Proveedores_contactos.aspx?idEmpresa={0}", e.CommandArgument));
                //}

                //uPanelCliente.Update();
                lbtnNuevo_ModalPopupExtender.Show();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }


        protected void btnCancelarModal_Click(object sender, EventArgs e)
        {

        }

        protected void lbtnNuevo_Click(object sender, EventArgs e)
        {
            //
            clean();
            hID.Value = string.Empty;
            hId_movimiento.Value = "0";
            txtDescripcion_mov.Focus();
            lbtnNuevo_ModalPopupExtender.Show();
        }

        protected void clean()
        {
            try
            {
                txtDescripcion_mov.Text = string.Empty;
                chkBancario.Checked = false;
                chkIngreso.Checked = false;
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {

        }

        protected void btnCrearMovimiento_Click(object sender, EventArgs e)
        {
            DAL.TIPOS_MOVIMIENTOS_CUENTAS oTM = new DAL.TIPOS_MOVIMIENTOS_CUENTAS();
            string message = string.Empty;
            try
            {
                oTM.ID_TIPO_MOVIMIENTO = int.Parse(hId_movimiento.Value);
                oTM.DES_TIPO_MOVIMIENTO = txtDescripcion_mov.Text;
                oTM.BANCARIO = chkBancario.Checked;
                oTM.INGRESO = chkIngreso.Checked;
                //oTM.FECHA_ALTA = DateTime.Now;
                if (hId_movimiento.Value == "0")
                {
                    if (BLL.TIPOS_MOVIMIENTOS_CUENTAS.ValidaDescripcion(oTM) == 0)
                        BLL.TIPOS_MOVIMIENTOS_CUENTAS.insert(oTM);
                    else
                        message = "Ya Existe una Descripcion con el mismo nombre...";

                }
                else
                    BLL.TIPOS_MOVIMIENTOS_CUENTAS.update(oTM);
                BindList();
            }
            catch (Exception ex)
            {
                if (string.IsNullOrEmpty(message))
                    txtError.InnerText = ex.Message;
                else
                    txtError.InnerText = message;
                divError.Visible = true;
                throw;
            }

        }

        protected void gvTiposmovimiento_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTiposmovimiento.PageIndex = e.NewPageIndex;
            intPage = gvTiposmovimiento.PageIndex;
            BindList();
        }

        protected void lbtnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("../back/index.aspx");
        }
    }
}