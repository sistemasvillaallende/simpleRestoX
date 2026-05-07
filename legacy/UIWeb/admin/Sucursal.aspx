<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Admin.Master" AutoEventWireup="true" 
    CodeBehind="Sucursal.aspx.cs" Inherits="UIWeb.admin.Sucursal" %>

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
                                <h3>Configuracion Datos de Sucursal</h3>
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
                                        <label>Nombre Certificado</label>
                                        <asp:TextBox ID="txtertificado" 
                                            placeholder="Ingrese el nombre de certificado"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Punto de Venta</label>
                                        <asp:TextBox ID="txtPuntoVenta" TextMode="Number"
                                            placeholder="Ingrese el punto de venta"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>CUIT</label>
                                        <asp:TextBox ID="txtCuit"
                                            placeholder="Ingrese el nro. de CUIT de la empresa"
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Forma de Impresion Comanda</label>
                                        <asp:DropDownList ID="DDLImpresionComanda"
                                            CssClass="form-control"
                                            runat="server">
                                            <asp:ListItem Text="LOCAL" Value="LOCAL"></asp:ListItem>
                                            <asp:ListItem Text="WS" Value="WS"></asp:ListItem>
                                            <asp:ListItem Text="ELECTRONICA" Value="ELECTRONICA"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Forma de Impresion Factura</label>
                                        <asp:DropDownList ID="DDLImpresionFactura"
                                            CssClass="form-control"
                                            runat="server">
                                            <asp:ListItem Text="LOCAL" Value="LOCAL"></asp:ListItem>
                                            <asp:ListItem Text="WS" Value="WS"></asp:ListItem>
                                            <asp:ListItem Text="ELECTRONICA" Value="ELECTRONICA"></asp:ListItem>
                                        </asp:DropDownList>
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
                                            style="color: red; opacity: 1;"
                                            onserverclick="btnQuitarImagen_ServerClick"
                                            aria-hidden="true">
                                            ×</button>
                                        <asp:Image ImageUrl="~/Back/img/nodisponible.png" ID="imgLogo" Width="50" CssClass="img-bordered" runat="server" />
                                    </div>
                                </div>
                            </div>

                        </div>

                    </div>
                    <div class="box box-footer" style="text-align: right;">
                        <a href="#" id="brnCancelar"
                            runat="server"
                            onserverclick="brnCancelar_ServerClick"
                            class="btn btn-warning">Cancelar</a>
                        <asp:Button ID="btnAceptar" OnClick="btnAceptar_Click"
                            CssClass="btn btn-primary" runat="server" Text="Aceptar" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
