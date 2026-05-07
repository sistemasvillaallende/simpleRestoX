<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true"
    CodeBehind="CategoriaProductos.aspx.cs" Inherits="UIWeb.Back.CategoriaProductos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.6.1/css/buttons.dataTables.min.css" />
    <style>
        td {
            display: table-cell;
            vertical-align: middle !important;
        }
    </style>
    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#modal-685404').click(function () {
                $('#ContentPlaceHolder1_txtNombreCategoria').val('');
                $('#ContentPlaceHolder1_hId').val('');
                $('#cate').show();
                $('#btnQuitarImagen').hide();
                $('#modalAdd').modal();
            });
            $('#btnQuitarImagen').click(function () {
                $('#ContentPlaceHolder1_hQuitarImagen').val('SI');
                $('#imgMuestra').attr("src", "img/nodisponible.png");
            });
        });
        function editar(id, desc, img) {
            $('#ContentPlaceHolder1_hId').val(id);
            $('#ContentPlaceHolder1_hQuitarImagen').val('');
            $('#ContentPlaceHolder1_txtNombreCategoria').val(desc);
            $('#cate').hide();
            $('#imgMuestra').attr("src", "img/" + img);
            $('#btnQuitarImagen').show();
            $('#modalAdd').modal();
            return false;
        }
    </script>

    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link rel="stylesheet" href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.24/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.24/jquery-ui.min.js"></script>
    <script type="text/javascript">

        function resultadoValida(msg) {
            
        }
        function errores(msg) {
            //msg.responseText tiene el mensaje de error enviado por el servidor
            alert('Error: ' + msg.responseText);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:HiddenField ID="hId" runat="server" />
    <asp:HiddenField ID="hQuitarImagen" runat="server" />
    <asp:HiddenField ID="hIdPadre" runat="server" />
    <div class="row">
        <div class="col-md-10 col-md-offset-1">
            <h2 style="color: #3c8dbc;">CATEGORIAS DE PRODUCTOS - <small id="lblSubCate" runat="server" style="color: #FF5722;">CATEGORIAS PRINCIPALES</small></h2>
        </div>
    </div>
    <div class="row">
        <div class="col-md-10 col-md-offset-1">
            <hr style="border-top: 2px solid #9c9c9c;" />
        </div>
    </div>
    <div class="row">
        <div class="col-md-10 col-md-offset-1">
            <a id="modal-685404"
                style="font-size: 20px;"
                href="#" role="button"
                class="btn btn-primary">
                <span style="font-weight: 800;" class="fa fa-plus-square">&nbsp;Agregar
                </span></a>
            <a id="btnVolver"
                style="font-size: 20px;"
                runat="server"
                href="CategoriaProductos.aspx"
                class="btn btn-warning pull-right">
                <span style="font-weight: 800;" class="fa fa-reply">&nbsp;Volver
                </span></a>
            <a id="btnSalir"
                style="font-size: 20px;"
                runat="server"
                href="Index.aspx"
                class="btn btn-success pull-right">
                <span style="font-weight: 800;" class="fa fa-reply">&nbsp;Salir
                </span></a>
        </div>
    </div>
    <div class="row" style="margin-top: 20px;">
        <div class="col-md-10 col-md-offset-1">
            <asp:GridView ID="gvCategorias"
                runat="server"
                CellPadding="4"
                ForeColor="#333333"
                OnRowDataBound="gvCategorias_RowDataBound"
                OnRowCommand="gvCategorias_RowCommand"
                GridLines="None"
                CssClass="table"
                AutoGenerateColumns="False">
                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                <Columns>
                    <asp:TemplateField HeaderText="IMAGEN">
                        <ItemTemplate>
                            <img style="height: 50px;" class='img/<%#Eval("IMAGEN")%>' src='img/<%#Eval("IMAGEN")%>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DESCRIPCION" HeaderText="NOMBRE"></asp:BoundField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <a id="btnEditar"
                                onclick="return editar('<%#Eval("ID_CATE_PRODUCTO")%>','<%#Eval("DESCRIPCION")%>','<%#Eval("IMAGEN")%>')"
                                title="Editar"><span class="fa fa-edit" style="font-size: 24px;"></span>
                            </a>&nbsp;
                            <asp:LinkButton ID="btnActivar"
                                CommandArgument='<%#Eval("ID_CATE_PRODUCTO")%>'
                                CommandName="activar"
                                ToolTip="Activar"
                                runat="server"><span class="fa fa-eye-slash" style="font-size:24px;"></span>
                            </asp:LinkButton>&nbsp;
                            <asp:LinkButton ID="btnDesactivar"
                                CommandArgument='<%#Eval("ID_CATE_PRODUCTO")%>'
                                CommandName="desactivar"
                                ToolTip="Desactivar"
                                runat="server"><span class="fa fa-eye" style="font-size:24px;"></span>
                            </asp:LinkButton>&nbsp;
                            <asp:LinkButton ID="btnConfig"
                                CommandArgument='<%#Eval("ID_CATE_PRODUCTO")%>'
                                CommandName="SubCategorias"
                                ToolTip="Sub Categorias"
                                runat="server"><span class="fa fa-cog" style="font-size:24px;"></span>
                            </asp:LinkButton>&nbsp;
                            <%--                            <asp:LinkButton ID="btnEliminar"
                                CommandArgument='<%#Eval("ID_CATE_PRODUCTO")%>'
                                CommandName="eliminar"
                                ToolTip="Eliminar"
                                runat="server"><span class="fa fa-remove" style="font-size:24px;"></span>
                            </asp:LinkButton>&nbsp;--%>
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

    <div class="modal fade" id="modalAdd" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3c8dbc;">
                    <h4 class="modal-title" id="myModalLabel" style="color: white;">AGREGAR CATEGORIA DE PRODUCTOS
                    </h4>
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true">×</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Nombre Categoria</label>
                                <asp:TextBox ID="txtNombreCategoria" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row" id="cate">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Tipo Categoria</label>
                                <asp:DropDownList ID="DDLTipoCategoria" CssClass="form-control" runat="server">
                                    <asp:ListItem Value="0" Text="Contiene subcategorias"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Contiene Productos"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <label>Imagen</label>
                            <asp:FileUpload ID="fUpImagen" CssClass="form-control" runat="server" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-4" style="padding-top: 15px;">
                            <img id="imgMuestra" style="width: 100px;" src="img/nodisponible.png" alt="no disponible" />
                            <button type="button" class="close" id="btnQuitarImagen"
                                style="vertical-align: top; color: red; font-weight: 800; font-size: 24px; opacity: 1; float: none;">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        Cancelar
                    </button>
                    <button type="button" runat="server" id="btnAceptar" data-dismiss="modal"
                        onserverclick="btnAceptar_ServerClick" class="btn btn-primary">
                        Aceptar
                    </button>
                </div>
            </div>

        </div>

    </div>


    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/2.1.2/jquery.min.js"></script>
    <script src="https://cdn.datatables.net/1.10.22/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/dataTables.buttons.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/buttons.flash.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/buttons.html5.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/buttons.print.min.js"></script>

    <script>
        $.noConflict();
        jQuery(document).ready(function ($) {
            $('#' + '<%=gvCategorias.ClientID %>').DataTable(
                {
                    initComplete: function () {
                        $(this.api().table().container()).find('input').parent().wrap('<form>').parent().attr('autocomplete', 'off');
                    },
                    "language": {
                        "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"

                    },
                    dom: 'Bfrtip',
                    ordering: false,
                    "lengthMenu": [[10, 25, 50], [10, 25, 50]],
                    "iDisplayLength": 10,
                    buttons: [
                        'excel', 'print'
                    ],
                    columnDefs: [{
                        targets: "_all",
                        sortable: false
                    }]
                }
            );

        });
    </script>

</asp:Content>
