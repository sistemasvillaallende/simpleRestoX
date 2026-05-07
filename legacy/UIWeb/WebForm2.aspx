<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="UIWeb.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Button ID="Button1" OnClick="Button1_Click" runat="server" Text="Button" />
    <asp:Label ID="lblError" runat="server" Text="Label"></asp:Label>
</asp:Content>
