using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb
{
    public partial class PruebaAfip : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            FE.FECompConsultaResponse request = 
                FE_AFIP.ConsultaComprobante(int.Parse(txtTipoComp.Text),
                int.Parse(txtPtoVta.Text),
                int.Parse(txtNroComp.Text), Server.MapPath("certificado.pfx"));
            txtResult.Text = request.ResultGet.ImpTotal.ToString();
        }
    }
}