<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Empresa.aspx.cs" Inherits="UIWeb.Back.Empresa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-primary">
                    <div class="box-header">
                        <div class="row">
                            <div class="col-md-12">
                                    <h3>Configuracion Datos de Empresa</h3>
                                    <hr />
                            </div>
                        </div>
                    </div>
                    <div class="box-body">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Razon Social</label>
                                        <asp:TextBox ID="txtRazonSocial"
                                            placeholder="Ingrese razon social de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Nombre fantasia</label>
                                        <asp:TextBox ID="txtNomFantasia"
                                            placeholder="Ingrese nombre de fantasia de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>C.U.I.T.</label>
                                        <asp:TextBox ID="txtCuit" TextMode="Number"
                                            placeholder="Ingrese el C.U.I.T. de la empresa (Sin guiones)"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Ingresos Brutos</label>
                                        <asp:TextBox ID="txtIngBrutos"
                                            placeholder="Ingrese el nro. de Ing. Brutos de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Condicion IVA</label>
                                        <asp:DropDownList ID="DDLCondIva"
                                            CssClass="form-control" runat="server">
                                            <asp:ListItem Value="RESPONSABLE INSCRIPTO" Text="RESPONSABLE INSCRIPTO"></asp:ListItem>
                                            <asp:ListItem Value="11" Text="MONOTRIBUTO"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Inicio de actividades</label>
                                        <asp:TextBox ID="txtInicioAct" TextMode="Date"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Direccion (Calle y Nro.)</label>
                                        <asp:TextBox ID="txtDireccion" autocomplete="off"
                                            placeholder="Ingrese la dirección de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Localidad</label>
                                        <asp:TextBox ID="txtLocalidad" autocomplete="off"
                                            placeholder="Ingrese la localidad de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Provincia</label>
                                        <asp:TextBox ID="txtProvincia" autocomplete="off"
                                            placeholder="Ingrese la localidad de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Impresora</label>
                                        <asp:TextBox ID="txtImpresora" autocomplete="false"
                                            placeholder="Ingrese el nombre de la empresa de facturación"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>
                    <div class="box box-footer" style="text-align:right;">
                        <a href="Index.aspx" class="btn btn-warning">Cancelar</a>
                        <asp:Button ID="btnAceptar" OnClick="btnAceptar_Click"
                            CssClass="btn btn-primary" runat="server" Text="Aceptar" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
