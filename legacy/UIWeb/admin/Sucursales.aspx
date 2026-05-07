<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Admin.Master" AutoEventWireup="true" 
    CodeBehind="Sucursales.aspx.cs" Inherits="UIWeb.admin.Sucursales" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.6.1/css/buttons.dataTables.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12" id="divError" runat="server" visible="false">
                <div class="alert alert-warning alert-dismissable">
                    <button type="button" class="close" data-dismiss="alert">&times;</button>
                    <strong>¡Error!</strong> <span id="txtError" runat="server"></span>
                </div>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-md-12">
                <!-- DIRECT CHAT PRIMARY -->
                <div class="box box-primary direct-chat direct-chat-primary"
                    style="overflow-x: inherit;">
                    <div class="box-header with-border">
                        <h3 class="box-title">LISTADO DE SUCURSALES</h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body" style="min-height: 500px; overflow: inherit">
                        <div class="row" style="padding: 30px;">
                            <div class="col-md-12">
                                <a class="btn btn-primary" href="#"
                                    id="btnAddSucursal" runat="server"
                                    onserverclick="btnAddSucursal_ServerClick">
                                    <span class="fa fa-plus-circle">&nbsp; Crear Nueva Sucursal</span>
                                </a>
                                <a class="btn btn-success" href="#"
                                    id="btnVolver" runat="server"
                                    onserverclick="btnVolver_ServerClick">
                                    <span class="fa fa-sign-out">&nbsp; Salir</span>
                                </a>
                            </div>
                        </div>
                        <div class="row" id="divListaCcursos" runat="server" style="padding-left: 30px; padding-right: 30px;">
                            <div class="col-md-12">
                                <asp:GridView ID="gvSucursales"
                                    CssClass="table"
                                    OnRowCommand="gvSucursales_RowCommand"
                                    OnRowDataBound="gvSucursales_RowDataBound"
                                    EmptyDataText="No se encontraron sucursales"
                                    runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" AutoGenerateColumns="False">
                                    <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                    <Columns>
                                        <asp:TemplateField HeaderStyle-Width="80%"
                                            ItemStyle-Width="80%">
                                            <ItemTemplate>
                                                <div class="info-box" id="divEmpresa" runat="server">
                                                    
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>                                        
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <div class="btn-group">
                                                    <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown" aria-expanded="false">
                                                        <span class="fa fa-bars"></span>
                                                    </button>
                                                    <ul class="dropdown-menu">
                                                        <li>
                                                            <a href="Sucursal.aspx?id=<%#Eval("id")%>&idEmpresa=<%#Eval("id_Empresa")%>">
                                                                <span class="fa fa-edit">&nbsp;Editar</span>
                                                            </a>
                                                        </li>
                                                        <li>
                                                            <a href="Usuarios.aspx?idSucursal=<%#Eval("id")%>">
                                                                <span class="fa fa-users">&nbsp;Usuarios</span>
                                                            </a>
                                                        </li>
                                                    </ul>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                    <!-- /.box-body -->
                    <div class="box-footer">
                        <div class="col-md-12" style="padding-bottom: 10px; padding-top: 10px; text-align: right;">
                        </div>
                    </div>
                    <!-- /.box-footer-->
                </div>
                <!--/.direct-chat -->
            </div>
            <!-- /.col -->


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
            $('#' + '<%=gvSucursales.ClientID %>').DataTable(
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
