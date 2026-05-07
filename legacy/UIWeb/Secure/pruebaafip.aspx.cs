using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UIWeb.Secure
{
    public partial class pruebaafip : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string ruta = Server.MapPath("\\certificado.pfx");
            TextBox2.Text = ruta;


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            FE.FEAuthRequest request =
                LoginAfip.ObtenerLoginTicketResponse(TextBox2.Text);
            TextBox1.Text = request.Sign;
        }
    }
}