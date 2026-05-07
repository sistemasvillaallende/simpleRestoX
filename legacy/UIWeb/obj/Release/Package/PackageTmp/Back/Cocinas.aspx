<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Cocinas.aspx.cs" Inherits="UIWeb.Back.Cocinas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hIdCocina" runat="server" />
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <h1 style="color: #3c8dbc;">Gestion Cocinas</h1>
                <hr style="border-top: 1px solid #5d7b9d;" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <div style="text-align: right" id="divActualiza" runat="server">
                    <a href="#" class="btn btn-primary" onclick="abreModal('','','');">
                        <span class="fa fa-plus-square" style="font-size: 20px;"></span>&nbsp;Agregar Cocina
                    </a>
                    <a id="btnSalir"
                        runat="server"
                        href="CategoriaProductos.aspx"
                        class="btn btn-success ">
                        <span style="font-weight: 800;" class="fa fa-reply">&nbsp;Salir
                        </span></a>
                </div>
            </div>
        </div>
        <div class="row" style="margin-top: 20px;">
            <div class="col-md-12" id="divLista" runat="server">
                <asp:GridView ID="gvCocinas"
                    runat="server"
                    CellPadding="4"
                    ForeColor="#333333"
                    DataKeyNames="ID_COCINA"
                    OnRowDataBound="gvCocinas_RowDataBound"
                    OnRowCommand="gvCocinas_RowCommand"
                    GridLines="None"
                    CssClass="table"
                    AutoGenerateColumns="False">
                    <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                    <Columns>
                        <asp:BoundField DataField="ID_COCINA" HeaderText="ID" />
                        <asp:BoundField DataField="DESCRIPCION" HeaderText="DESCRIPCION" />
                        <asp:BoundField DataField="COMANDERA" HeaderText="COMANDERA" />
                        <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <div class="btn-group pull-right">
                                    <button type="button" class="btn btn-info dropdown-toggle"
                                        data-toggle="dropdown" aria-expanded="false">
                                        <span class="fa fa-bars"></span>
                                    </button>
                                    <ul class="dropdown-menu" style="background-color: #e6e6e6;">
                                        <li>
                                            <%--<asp:LinkButton ID="btnEdita"
                                                CommandArgument='<%#Eval("ID_COCINA")%>'
                                                CommandName="editar"
                                                ToolTip="Editar"
                                                runat="server"><span class="fa fa-edit" style="font-size:20px;"></span> Editar
                                            </asp:LinkButton>--%>
                                            <a href="#" onclick="abreModal('<%#Eval("DESCRIPCION")%>','<%#Eval("COMANDERA")%>','<%#Eval("ID_COCINA")%>');">
                                                <span class="fa fa-edit" style="font-size: 20px;"></span> Editar
                                            </a>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnActivar"
                                                CommandArgument='<%#Eval("ID_COCINA")%>'
                                                CommandName="activar"
                                                ToolTip="Activar"
                                                runat="server"><span class="fa fa-eye-slash" style="font-size:20px;"></span> Activar
                                            </asp:LinkButton>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnDesactivar"
                                                CommandArgument='<%#Eval("ID_COCINA")%>'
                                                CommandName="desactivar"
                                                ToolTip="Desactivar"
                                                runat="server"><span class="fa fa-eye" style="font-size:20px;"></span> Desactivar
                                            </asp:LinkButton>
                                        </li>
                                        <li>
                                            <asp:LinkButton ID="btnEliminar"
                                                CommandArgument='<%#Eval("ID_COCINA")%>'
                                                CommandName="eliminar"
                                                ToolTip="Eliminar"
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
        <div class="row" style="margin-top: 20px;">
            <div class="col-md-12">
                <div class="modal fade in" id="modal-tags">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h4 class="modal-title" id="myModalLabel" style="color: white;">AGREGAR COCINA
                                </h4>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label>Nombre Cocina</label>
                                            <asp:TextBox ID="txtNombreProducto"
                                                placeholder="Ingrese el nombre del producto"
                                                CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <asp:Label ID="Label1" runat="server" Text="Impresora"></asp:Label>
                                            <asp:TextBox ID="txtImpresora" CssClass="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default pull-left" data-dismiss="modal">Cancelar</button>
                                <button type="button" runat="server" id="btnAceptar" data-dismiss="modal"
                                    onserverclick="btnAceptar_ServerClick" class="btn btn-primary">
                                    Aceptar
                                </button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <script>
        function abreModal(nombre, comanda, id) {
            $("#ContentPlaceHolder1_txtNombreProducto").val(nombre);
            $("#ContentPlaceHolder1_txtImpresora").val(comanda);
            $("#ContentPlaceHolder1_hIdCocina").val(id);
            $("#modal-tags").modal();
        }

    </script>
</asp:Content>
