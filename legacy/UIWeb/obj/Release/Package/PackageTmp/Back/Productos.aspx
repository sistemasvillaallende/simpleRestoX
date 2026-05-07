<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true"
    ValidateRequest="false" EnableEventValidation="false"
    CodeBehind="Productos.aspx.cs" Inherits="UIWeb.Back.Productos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        td {
            display: table-cell;
            vertical-align: middle !important;
        }
    </style>
    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>


    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link rel="stylesheet" href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.24/themes/smoothness/jquery-ui.css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.8.24/jquery-ui.min.js"></script>
    <script type="text/javascript">
        $(function () {
            $("[id*=gvCategorias]").sortable({
                items: 'tr:not(tr:first-child)',
                cursor: 'pointer',
                axis: 'y',
                dropOnEmpty: false,
                start: function (e, ui) {
                    ui.item.addClass("selected");
                },
                stop: function (e, ui) {
                    ui.item.removeClass("selected");
                },
                receive: function (e, ui) {
                    $(this).find("tbody").append(ui.item);
                }
            });
        });
        $(document).ready(function () {
            $('#btnQuitarImagen').click(function () {
                $('#ContentPlaceHolder1_hQuitarImagen').val('SI');
                $('#ContentPlaceHolder1_imgMuestra').attr("src", "img/nodisponible.png");
            });
        });
    </script>

    <script src="../App_Themes/tiny_mce/tiny_mce_src.js"></script>
    <%--    <script src="App_Themes/tinymce/js/tinymce/tinymce.min.js"></script>--%>
    <script type="text/javascript">
        var language = navigator.userLanguage;
        tinyMCE.init({
            // General options
            mode: "textareas",
            theme: "advanced",
            height: "400",
            plugins: "safari,pagebreak,style,layer,table,save,advhr,advimage,advlink,emotions,iespell,inlinepopups,insertdatetime,preview,media,searchreplace,print,contextmenu,paste,directionality,fullscreen,noneditable,visualchars,nonbreaking,xhtmlxtras,template",

            // Theme options
            theme_advanced_buttons1: "bold,italic,underline,strikethrough,|,justifyleft,justifycenter,justifyright,justifyfull,styleselect,formatselect,fontselect,fontsizeselect",
            theme_advanced_buttons2: "cut,copy,paste,pastetext,pasteword,|,search,replace,|,bullist,numlist,|,outdent,indent,blockquote,|,undo,redo,|,link,unlink,anchor,image,cleanup,help,code,|,insertdate,inserttime,preview,|,forecolor,backcolor",
            theme_advanced_buttons3: "tablecontrols,|,hr,removeformat,visualaid,|,sub,sup,|,charmap,emotions,iespell,media,advhr,|,print,|,ltr,rtl,|,fullscreen",
            //           theme_advanced_buttons4: "insertlayer,moveforward,movebackward,absolute,|,styleprops,|,cite,abbr,acronym,del,ins,attribs,|,visualchars,nonbreaking,template,pagebreak,netImageBrowser",
            theme_advanced_toolbar_location: "top",
            theme_advanced_toolbar_align: "left",
            theme_advanced_statusbar_location: "bottom",
            theme_advanced_resizing: true,

            // Drop lists for link/image/media/template dialogs
            template_external_list_url: "lists/template_list.js",
            external_link_list_url: "lists/link_list.js",
            external_image_list_url: "lists/image_list.js",
            media_external_list_url: "lists/media_list.js"
        });

    </script>


    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <script src="../App_Themes/jquery-1.11.2.js"></script>
    <style>
        .tag {
            font-size: 16px;
            color: white;
            opacity: 1;
            font-weight: normal;
            padding: 5px !important;
        }

        .close:hover {
            color: white;
            opacity: 1;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hId" runat="server" />
    <asp:HiddenField ID="hQuitarImagen" runat="server" />
    <asp:HiddenField ID="hIdPadre" runat="server" />
    <div class="row">
        <div class="col-md-10 col-md-offset-1">
            <h2 style="color: #3c8dbc;" id="lblSubCate" runat="server"></h2>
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
                <a id="btnAddProd"
                    href="#" role="button"
                    runat="server"
                    onserverclick="btnAddProd_ServerClick"
                    class="btn btn-primary">
                    <span style="font-weight: 800;" class="fa fa-plus-square">&nbsp;Agregar
                    </span></a>
                <asp:LinkButton ID="btnActualizaPrecio" CssClass="btn btn-info"
                    OnClick="btnActualizaPrecios_Click" runat="server">
                    <span style="font-weight: 800;" class="fa fa-money"></span>&nbsp;Actualizar Precios</asp:LinkButton>
                <a id="btnSalir"
                    runat="server"
                    href="Index.aspx"
                    class="btn btn-success ">
                    <span style="font-weight: 800;" class="fa fa-reply">&nbsp;Salir
                    </span></a>
            </div>
            <div style="text-align: right" id="divAcepta" visible="false" runat="server">
                <asp:Button ID="btnCancelarPrecio" CssClass="btn btn-warning"
                    runat="server" Text="Cancelar" OnClick="btnCancelarPrecio_Click" />
                <asp:Button ID="btnAceptarPrecio" runat="server" CssClass="btn btn-primary"
                    Text="Aceptar" OnClick="btnAceptarPrecio_Click" />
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
                    <asp:TemplateField HeaderText="DESCRIPCION">
                        <ItemTemplate>
                            <div>
                                <p><strong><%#Eval("NOMBRE")%></strong></p>
                                <p><small><%#Eval("CARACTERISTICAS")%></small></p>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="CATEGORIA" HeaderText="CATEGORIA" />
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:TextBox ID="txtPrecio"
                                CssClass="form-control"
                                Text='<%#Eval("PRECIO")%>'
                                Enabled="false"
                                runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                        <ItemTemplate>
                            <div class="btn-group pull-right">
                                <button type="button" class="btn btn-info dropdown-toggle"
                                    data-toggle="dropdown" aria-expanded="false">
                                    <span class="fa fa-bars"></span>
                                </button>
                                <ul class="dropdown-menu" style="background-color: #e6e6e6;">
                                    <li>
                                        <asp:LinkButton ID="btnEdita"
                                            CommandArgument='<%#Eval("ID")%>'
                                            CommandName="editar"
                                            ToolTip="Editar"
                                            runat="server"><span class="fa fa-edit" style="font-size:20px;"></span> Editar
                                        </asp:LinkButton>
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
                                        <a href="Productos_x_tags.aspx?idProd=<%#Eval("ID")%>">
                                            <span class="fa fa-tags" style="font-size: 20px;"></span>Tags
                                        </a>
                                    </li>
                                    <li>
                                        <asp:LinkButton ID="btnEliminar"
                                            CommandArgument='<%#Eval("ID")%>'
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
        <div class="col-md-10 col-md-offset-1">
            <div id="modalAdd" runat="server"
                visible="false" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: #3c8dbc;">
                        <h4 class="modal-title" id="myModalLabel" style="color: white;">AGREGAR PRODUCTO
                        </h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-md-8">
                                <div class="form-group">
                                    <label>Nombre Producto</label>
                                    <asp:TextBox ID="txtNombreProducto"
                                        placeholder="Ingrese el nombre del producto"
                                        CssClass="form-control" runat="server"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <label>Precio</label>
                                <div class="input-group">
                                    <span class="input-group-addon"><i class="fa fa-dollar"></i></span>
                                    <asp:TextBox CssClass="form-control" ID="txtPrecio"
                                        placeholder="Ingrese el precio del producto" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-group">
                                    <label>Caracteristicas</label>
                                    <asp:TextBox ID="editor1"
                                        TextMode="MultiLine"
                                        Width="100%"
                                        CssClass="form-control" runat="server"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-4">
                                <label>Imagen</label>
                                <asp:FileUpload ID="fUpImagen" CssClass="form-control" runat="server" />
                            </div>
                            <div class="col-md-4">
                                <label>Categoria</label>
                                <asp:DropDownList ID="DDLCategoria" CssClass="form-control" runat="server">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label>Cocina</label>
                                <asp:DropDownList ID="DDLCocina" CssClass="form-control" runat="server">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-4" style="padding-top: 15px;">
                                <img id="imgMuestra" style="width: 100px;" runat="server"
                                    src="img/nodisponible.png" alt="no disponible" />
                                <button type="button" class="close" id="btnQuitarImagen"
                                    style="vertical-align: top; color: red; font-weight: 800; font-size: 24px; opacity: 1; float: none;">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" id="btnCancelAdd"
                            runat="server" onserverclick="btnCancelAdd_ServerClick" class="btn btn-secondary" data-dismiss="modal">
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
    </div>


    <script src="../App_Themes/plugins/jQuery/jQuery-2.1.4.min.js"></script>
    <script src="../App_Themes/bower_components/bootstrap/js/modal.js"></script>
    <script src="../App_Themes/jquery.dataTables.js"></script>
    <script>
        $.noConflict();
        jQuery(document).ready(function ($) {
            $('#' + '<%=gvCategorias.ClientID %>').DataTable(
                //{
                //    "language": {
                //        "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
                //    },
                //    dom: 'Bfrtip',
                //    buttons: [
                //        'copy', 'csv', 'excel', 'pdf', 'print'
                //    ]
                //}
                );
        });
        // Code that uses other library's $ can follow here.
    </script>
</asp:Content>
