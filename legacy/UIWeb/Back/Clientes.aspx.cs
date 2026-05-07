using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Back
{
    public partial class Clientes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            divError.Visible = false;
            if (!IsPostBack)
            {
                fillClientes();
                fillPais();
                fillProvincia(13);
                fillCondicionIVA();
            }
        }
        private void fillCondicionIVA()
        {
            try
            {
                DDLIva.DataTextField = "DESCRIPCION";
                DDLIva.DataValueField = "ID";
                DDLIva.DataSource = BLL.CONDICION_IVA.read();
                DDLIva.DataBind();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
        private void fillProvincia(int idPais)
        {
            try
            {
                List<DAL.PROVINCIAS> lst = BLL.PROVINCIAS.read(idPais);
                if (lst.Count != 0)
                {
                    DDLProvincia.Visible = true;
                    DDLProvincia.DataSource = lst;
                    DDLProvincia.DataTextField = "provincia";
                    DDLProvincia.DataValueField = "id_provincia";
                    DDLProvincia.DataBind();
                    uPanelModal.Update();
                }
                else { DDLProvincia.Visible = false; }
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
        private void fillPais()
        {
            try
            {
                DDLPais.DataTextField = "nombre";
                DDLPais.DataValueField = "id";
                DDLPais.DataSource = BLL.PAIS.read();
                DDLPais.DataBind();
                DDLPais.SelectedValue = "13";
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
        private void fillClientes()
        {
            try
            {
                List<DAL.CLIENTES> lst = BLL.CLIENTES.read(
                    Convert.ToInt32(
                        Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]));
                gvClientes.DataSource = lst;
                gvClientes.DataBind();

                if (lst.Count > 0)
                {
                    gvClientes.UseAccessibleHeader = true;
                    gvClientes.HeaderRow.TableSection = TableRowSection.TableHeader;
                }
                //uPanelCliente.Update();
                uPanelModal.Update();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
        private void clean()
        {
            try
            {
                txtApellido.Text = string.Empty;
                txtBarrio.Text = string.Empty;
                txtCalle.Text = string.Empty;
                txtCel.Text = string.Empty;
                txtCP.Text = string.Empty;
                txtCUIT.Text = string.Empty;
                txtFecNac.Text = string.Empty;
                txtLocalidad.Text = string.Empty;
                txtMail.Text = string.Empty;
                txtNombre.Text = string.Empty;
                txtNro.Text = string.Empty;
                txtTelefono.Text = string.Empty;
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
        protected void lbtnNuevo_Click(object sender, EventArgs e)
        {
            clean();
            hID.Value = string.Empty;
            lbtnNuevo_ModalPopupExtender.Show();
        }

        protected void btnCloseModal_ServerClick(object sender, EventArgs e)
        {
            clean();
            lbtnNuevo_ModalPopupExtender.Hide();
        }

        protected void btnCrearCliente_Click(object sender, EventArgs e)
        {
            try
            {
                DAL.CLIENTES obj;
                //if (hID.Value == string.Empty)
                obj = new DAL.CLIENTES();
                //else
                //    obj = BLL.Personas.getByPk(Convert.ToInt32(hID.Value));
                obj.ACTIVO = true;
                obj.APELLIDO = txtApellido.Text.Trim().ToUpper();
                obj.BARRIO = txtBarrio.Text.Trim().ToUpper();
                if (txtCalle.Text.Length != 0)
                    obj.CALLE = txtCalle.Text.Trim().ToUpper();
                else
                    obj.CALLE = string.Empty;
                obj.CELULAR = txtCel.Text.Trim().ToUpper();

                if (txtCP.Text.Length != 0)
                    obj.CP = txtCP.Text.Trim().ToUpper();
                else
                    obj.CP = string.Empty;
                obj.CUIT = txtCUIT.Text.Trim().ToUpper();
                obj.FEC_NAC = Convert.ToDateTime(txtFecNac.Text);
                if (txtLocalidad.Text.Length != 0)
                    obj.LOCALIDAD = txtLocalidad.Text.Trim().ToUpper();
                else
                    obj.LOCALIDAD = string.Empty;
                obj.MAIL = txtMail.Text;
                obj.NOMBRE = txtNombre.Text.Trim().ToUpper();
                if (txtNro.Text.Length != 0)
                    obj.NRO = txtNro.Text.Trim().ToUpper();
                else
                    obj.NRO = string.Empty;
                obj.PAIS = Convert.ToInt32(DDLPais.SelectedItem.Value);

                obj.PROVINCIA = Convert.ToInt32(DDLProvincia.SelectedItem.Value);
                obj.SEXO = DDLSexo.SelectedItem.Value.ToString();
                int condicionIva = Convert.ToInt32(DDLIva.SelectedItem.Value.ToString());
                obj.ID_CONDICION_IVA = condicionIva;
                obj.FECHA_ALTA = DateTime.Now;
                obj.USUARIO_ALTA = Convert.ToInt32(Request.Cookies["UserSimpleResto"]["Id"]);
                if (txtTelefono.Text.Length != 0)
                    obj.TELEFONO = txtTelefono.Text;
                else
                    obj.TELEFONO = string.Empty;

                obj.ID_SUCURSAL = Convert.ToInt32(
                    Request.Cookies["UserSimpleResto"]["ID_SUCURSAL"]);
                if (hID.Value == string.Empty)
                    BLL.CLIENTES.insert(obj);
                else
                {
                    obj.ID = int.Parse(hID.Value);
                    BLL.CLIENTES.update(obj);
                }

                fillClientes();
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void DDLPais_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fillProvincia(Convert.ToInt32(DDLPais.SelectedItem.Value));
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void gvClientes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Literal txtCondIva = (Literal)e.Row.FindControl("txtCondIva");
                    Literal txtProvincia = (Literal)e.Row.FindControl("txtProvincia");
                    LinkButton lbtnDesactivar = (LinkButton)e.Row.FindControl("lbtnDesactivar");
                    LinkButton lbtnActivar = (LinkButton)e.Row.FindControl("lbtnActivar");

                    DAL.CLIENTES obj = (DAL.CLIENTES)e.Row.DataItem;
                    if (obj.ACTIVO)
                    {
                        lbtnActivar.Visible = false;
                        lbtnDesactivar.Visible = true;
                    }
                    else
                    {
                        lbtnActivar.Visible = true;
                        lbtnDesactivar.Visible = false;
                    }
                    txtCondIva.Text = string.Format("{0} - CUIT: {1}", obj.CONDICION_IVA_NOMBRE, obj.CUIT);
                    txtProvincia.Text = obj.PROVINCIA_NOMBRE;
                }
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }

        protected void gvClientes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int ID = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "editar")
                {
                    hID.Value = ID.ToString();
                    DAL.CLIENTES obj = BLL.CLIENTES.getByPk(ID);

                    txtApellido.Text = obj.APELLIDO;
                    txtBarrio.Text = obj.BARRIO;
                    txtCalle.Text = obj.CALLE;
                    txtCel.Text = obj.CELULAR;
                    txtCP.Text = obj.CP;
                    txtCUIT.Text = obj.CUIT;
                    txtFecNac.Text = obj.FEC_NAC.ToShortDateString();
                    txtLocalidad.Text = obj.LOCALIDAD;
                    txtMail.Text = obj.MAIL;
                    txtNombre.Text = obj.NOMBRE;
                    txtNro.Text = obj.NRO;
                    txtTelefono.Text = obj.TELEFONO;
                    DDLIva.SelectedValue = obj.ID_CONDICION_IVA.ToString();
                    DDLPais.SelectedValue = obj.PAIS.ToString();
                    DDLProvincia.SelectedValue = obj.PROVINCIA.ToString();
                    DDLSexo.SelectedValue = obj.SEXO.ToString();
                    //uPanelCliente.Update();
                    uPanelModal.Update();
                    lbtnNuevo_ModalPopupExtender.Show();
                }
                if (e.CommandName == "desactivar")
                {
                    BLL.CLIENTES.activaDesactiva(ID, false, Convert.ToInt32(Request.Cookies["UserSimpleERP"]["Id"]));
                    fillClientes();
                }
                if (e.CommandName == "activar")
                {
                    BLL.CLIENTES.activaDesactiva(ID, true, Convert.ToInt32(Request.Cookies["UserSimpleERP"]["Id"]));
                    fillClientes();
                }
            }
            catch (Exception ex)
            {
                txtError.InnerText = ex.Message;
                divError.Visible = true;
            }
        }
    }
}