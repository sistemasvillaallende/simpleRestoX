<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Productos_x_tags.aspx.cs" Inherits="UIWeb.Back.Productos_x_tags" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hIdTag" runat="server" />
    <div class="container">
        <div class="row">
            <div class="col-md-10 col-md-offset-1">
                <h2 style="color: #3c8dbc;" id="lblProducto" runat="server"></h2>
            </div>
        </div>
        <div class="row">
            <div class="col-md-10 col-md-offset-1">
                <hr style="border-top: 2px solid #9c9c9c;" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-10 col-md-offset-1">
                <div style="text-align: right" id="divActualiza" runat="server">
                    <a href="#" class="btn btn-primary" onclick="abreModal('', '');">
                        <span style="font-weight: 800;" class="fa fa-plus-square">&nbsp;Agregar
                        </span></a>
                    <a id="btnSalir"
                        href="Productos.aspx" role="button"
                        class="btn btn-success">
                        <span style="font-weight: 800;" class="fa fa-sign-out">&nbsp;Salir
                        </span></a>
                </div>
            </div>
        </div>
        <div class="row" style="margin-top: 20px;">
            <div class="col-md-10 col-md-offset-1" id="divLista" runat="server">
                <asp:GridView ID="gvCategorias"
                    runat="server"
                    CellPadding="4"
                    ForeColor="#333333"
                    DataKeyNames="ID"
                    EmptyDataText="No se han agregado tags a este producto"
                    OnRowCommand="gvCategorias_RowCommand"
                    OnRowDataBound="gvCategorias_RowDataBound"
                    GridLines="None"
                    CssClass="table"
                    AutoGenerateColumns="False">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="TAG" HeaderText="DESCRIPCION" />
                        <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <div class="btn-group pull-right">
                                    <button type="button" class="btn btn-info dropdown-toggle"
                                        data-toggle="dropdown" aria-expanded="false">
                                        <span class="fa fa-bars"></span>
                                    </button>
                                    <ul class="dropdown-menu" style="background-color: #e6e6e6;">
                                        <li>
                                            <a href="#" onclick="abreModal('<%#Eval("ID")%>', '<%#Eval("TAG")%>');">
                                                <span class="fa fa-edit" style="font-size: 20px;"></span>Editar
                                            </a>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnActivar"
                                                CommandArgument='<%#Eval("ID")%>'
                                                CommandName="activar"
                                                ToolTip="Activar"
                                                runat="server"><span class="fa fa-eye-slash" style="font-size:20px;"></span> Activar
                                            </asp:LinkButton>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnDesactivar"
                                                CommandArgument='<%#Eval("ID")%>'
                                                CommandName="desactivar"
                                                ToolTip="Desactivar"
                                                runat="server"><span class="fa fa-eye" style="font-size:20px;"></span> Desactivar
                                            </asp:LinkButton>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnEliminar"
                                                CommandArgument='<%#Eval("ID")%>'
                                                CommandName="eliminar"
                                                ToolTip="Eliminar"
                                                OnClientClick="return confirm('Esta seguri de eliminar el tag');"
                                                runat="server"><span class="fa fa-remove" style="font-size:20px;"></span> Eliminar
                                            </asp:LinkButton>
                                        </li>
                                    </ul>
                                </div>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EditRowStyle BackColor="#999999"></EditRowStyle>
                    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
                    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></HeaderStyle>
                    <PagerStyle HorizontalAlign="Center" BackColor="#284775" ForeColor="White"></PagerStyle>
                    <RowStyle BackColor="#F7F6F3" ForeColor="#333333"></RowStyle>
                    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
                    <SortedAscendingCellStyle BackColor="#E9E7E2"></SortedAscendingCellStyle>
                    <SortedAscendingHeaderStyle BackColor="#506C8C"></SortedAscendingHeaderStyle>
                    <SortedDescendingCellStyle BackColor="#FFFDF8"></SortedDescendingCellStyle>
                    <SortedDescendingHeaderStyle BackColor="#6F8DAE"></SortedDescendingHeaderStyle>
                </asp:GridView>
            </div>
        </div>
    </div>


    <div class="modal modal-info fade in" id="modal-tags" style="padding-right: 17px;">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span></button>
                    <h4 class="modal-title">Agregar Tag</h4>
                </div>
                <div class="modal-body" style="background-color: white !important;">
                    <div class="form-group">
                        <label>Tags</label>
                        <asp:TextBox ID="txtTags" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <asp:RequiredFieldValidator ID="rv1" ValidationGroup="ADDTAG" runat="server"
                        ErrorMessage="Ingrese el Tags a agregar" ForeColor="Red"
                        ControlToValidate="txtTags"></asp:RequiredFieldValidator>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline pull-left" data-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnAddtag" runat="server" ValidationGroup="ADDTAG" Text="Aceptar" CssClass="btn btn-primary"
                        OnClick="btnAddtag_Click" />
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>


    <script>
        function abreModal(id, nombre) {
            $("#ContentPlaceHolder1_hIdTag").val(id);
            $("#ContentPlaceHolder1_txtTags").val(nombre);
            $("#modal-tags").modal();
        }

    </script>
</asp:Content>
