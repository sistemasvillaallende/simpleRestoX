<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Admin.Master" AutoEventWireup="True"
    CodeBehind="Empresa.aspx.cs" Inherits="UIWeb.admin.Empresa" %>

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
                                        <label>Logo</label>
                                        <asp:FileUpload ID="fUpload" CssClass="form-control" runat="server" />
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="alert alert-dismissable" style="border: solid 1px lightgrey;">
                                        <button type="button" class="close" 
                                            data-dismiss="alert" 
                                            runat="server"
                                            id="btnQuitarImagen"
                                            style="color:red; opacity:1; "
                                            onserverclick="btnQuitarImagen_ServerClick"
                                            aria-hidden="true">×</button>
                                        <asp:Image ImageUrl="~/Back/img/nodisponible.png" ID="imgLogo" Width="50" CssClass="img-bordered" runat="server" />
                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>
                    <div class="box box-footer" style="text-align: right;">
                        <a href="Empresas.aspx" class="btn btn-warning">Cancelar</a>
                        <asp:Button ID="btnAceptar" OnClick="btnAceptar_Click"
                            CssClass="btn btn-primary" runat="server" Text="Aceptar" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
