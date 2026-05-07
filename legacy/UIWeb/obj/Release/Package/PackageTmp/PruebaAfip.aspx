<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PruebaAfip.aspx.cs" Inherits="UIWeb.PruebaAfip" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <label>Tipo Comprobante</label>
            <asp:TextBox ID="txtTipoComp" runat="server"></asp:TextBox>
            <label>Punto de Venta</label>
            <asp:TextBox ID="txtPtoVta" runat="server"></asp:TextBox>
            <asp:TextBox ID="txtNroComp" runat="server"></asp:TextBox>
            <asp:Button ID="Button1" OnClick="Button1_Click" runat="server" Text="Button" />
            <asp:TextBox ID="txtResult" runat="server"></asp:TextBox>
        </div>
    </form>
</body>
</html>
