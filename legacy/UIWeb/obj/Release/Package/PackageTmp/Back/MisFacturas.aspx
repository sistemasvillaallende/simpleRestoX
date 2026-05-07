<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="MisFacturas.aspx.cs"
    Inherits="UIWeb.Back.MisFacturas" Culture="en-US" UICulture="es" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.6.1/css/buttons.dataTables.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hIdVenta" runat="server" />
    <div style="display: none;">
        <iframe runat="server" id="framePrint"></iframe>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="box box-primary">
                <div class="box-header">
                    <h3 class="box-title">Mis Facturas</h3>
                </div>
                <div class="box-body">

                    <div class="alert alert-warning alert-dismissible" role="alert" id="divError"
                        runat="server" visible="false">
                        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                        <strong>Error!</strong> <span id="txtError" runat="server"></span>
                    </div>
                    <div class="form-group" id="divConsulta" visible="false" runat="server">
                        <div class="row">
                            <div class="col-md-12">
                                <label>Ingrese Fechas Desde y Hasta:</label>
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtFecha_desde_h" CssClass="form-control" TextMode="Date" placeholder="Fecha Desde y Hora" runat="server">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="KD" runat="server" ValidationGroup="consulta"
                                    Text="*" ForeColor="Red" Display="Dynamic"
                                    ErrorMessage="Ingrese Fecha Desde" ControlToValidate="txtFecha_desde_h">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-3">
                                <asp:TextBox ID="txtFecha_hasta_h" CssClass="form-control" TextMode="Date" placeholder="Fecha Hasta y Hora" runat="server">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="consulta"
                                    Text="*" ForeColor="Red" Display="Dynamic"
                                    ErrorMessage="Ingrese Fecha Hasta" ControlToValidate="txtFecha_hasta_h">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6" style="text-align: right;">
                                &nbsp
                            <asp:Button ID="cmdConsulta" runat="server" Text="Consultar" class="btn btn-success"
                                ValidationGroup="consulta" OnClick="cmdConsulta_Click" />
                                <%-- <asp:Button ID="cmdExportar" runat="server" CssClass="btn btn-success"
                                OnClick="cmdExportar_Click" Text="Exportar a Excel" />--%>
                                <asp:Button ID="cmdSalir" runat="server" CssClass="btn btn-success"
                                    OnClick="cmdSalir_Click" Text="Salir" />
                            </div>
                        </div>
                    </div>

                    <asp:GridView ID="gvFacturas"
                        runat="server"
                        CellPadding="4"
                        OnRowDataBound="gvFacturas_RowDataBound"
                        ForeColor="#333333"
                        CssClass="table"
                        AutoGenerateColumns="false"
                        EmptyDataText="No Items Found!!!"
                        GridLines="None">
                        <Columns>
                            <asp:BoundField DataField="ID_VENTA" HeaderText="ID" />
                            <asp:BoundField DataField="FECHA_VENTA" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                            <asp:BoundField DataField="CAMARERO" HeaderText="Camarero" />
                            <asp:BoundField DataField="CLIENTE" HeaderText="Cliente" />
                            <asp:BoundField DataField="MESA" HeaderText="Mesa" />
                            <asp:BoundField DataField="NRO_COMP" HeaderText="NºComp." />
                            <asp:BoundField DataField="IMPORTE_TOTAL" HeaderText="Importe" DataFormatString="{0:N}" />
                            <asp:BoundField DataField="CAE" HeaderText="CAE" />
                            <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <asp:Image ID="imgAfip" Style="height: 20px;" runat="server"></asp:Image>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <div class="btn-group pull-right">
                                        <button type="button" class="btn btn-info dropdown-toggle"
                                            data-toggle="dropdown" aria-expanded="false">
                                            <span class="fa fa-bars"></span>
                                        </button>
                                        <ul class="dropdown-menu" style="background-color: #e6e6e6;"
                                            runat="server" id="mnuGrilla">
                                        </ul>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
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
                <div class="box-footer"></div>
            </div>
        </div>
    </div>

    <div class="modal fade in" id="modalND">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span></button>
                    <h4 class="modal-title">Nota de Débito - Factura: 
                        <asp:Label ID="lblNroFactND" runat="server" Text=""></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese usuario supervisor</label>
                                <asp:TextBox ID="txtUsuarioND" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese su clave</label>
                                <asp:TextBox ID="txtPassND" CssClass="form-control" runat="server" type="password"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer" style="text-align: right;">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <button type="button" class="btn btn-primary" id="btnAceptarND"
                        onserverclick="btnAceptarND_ServerClick" runat="server">
                        Aceptar</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>

    <div class="modal fade in" id="modalNC">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span></button>
                    <h4 class="modal-title">Nota de Credito - Factura: 
                        <asp:Label ID="lblNroFact" runat="server" Text=""></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese usuario supervisor</label>
                                <asp:TextBox ID="txtUsuNC" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese clave supervisor</label>
                                <asp:TextBox ID="txtClaveNC" CssClass="form-control" runat="server" type="password"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer" style="text-align: right;">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <button type="button" class="btn btn-primary" runat="server" id="btnAceptarNC"
                        onserverclick="btnAceptarNC_ServerClick">
                        Aceptar</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>

    <div class="modal fade in" id="modalAnula">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span></button>
                    <h4 class="modal-title">Anula Factura</h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese usuario supervisor</label>
                                <asp:TextBox ID="txtUsuarioAnula" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese clave supervisor</label>
                                <asp:TextBox ID="txtPassAnula" CssClass="form-control" runat="server" type="password"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer" style="text-align: right;">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <button type="button" class="btn btn-primary" runat="server" id="btnAceptarAnularFactuera"
                        onserverclick="btnAceptarAnularFactuera_ServerClick">
                        Aceptar</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <script src="../App_Themes/bower_components/jquery/dist/jquery.js"></script>
    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
    <script src="../App_Themes/bower_components/bootstrap/js/modal.js"></script>
    <script src="../App_Themes/bower_components/datatables.net/js/jquery.dataTables.js"></script>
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
                $('#' + '<%=gvFacturas.ClientID %>').DataTable(
                    {
                        initComplete: function () {
                            $(this.api().table().container()).find('input').parent().wrap('<form>').parent().attr('autocomplete', 'off');
                        },
                        "language": {
                            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"

                        },
                        dom: 'Bfrtip',
                        "lengthMenu": [[8, 25, 50, -1], [8, 25, 50, "Todos"]],
                        "iDisplayLength": 8,
                        buttons: ['excel', 'print'],
                        "order": [[ 0, "desc" ]]
                    }
                );
                //$('#modalAdd').on('shown.bs.modal', function () {
                //    $('input:visible:enabled:first', this).focus();
                //});
            });
        // Code that uses other library's $ can follow here.

    </script>


    <script>
        $(document).ready(function (e) {
            $('#modalNC').on('show.bs.modal', function (e) {
                var id = $(e.relatedTarget).data().id;
                var ptovta = $(e.relatedTarget).data().ptovta;
                var nrocbt = $(e.relatedTarget).data().nrocbt;
                $("#ContentPlaceHolder1_hIdVenta").val(id);
                $("#ContentPlaceHolder1_lblNroFact").text(String(ptovta).padStart(4, "0") + '-' + String(nrocbt).padStart(8, "0"));
                $("#ContentPlaceHolder1_txtClaveNC").focus();
            });
            $('#modalND').on('show.bs.modal', function (e) {
                var id = $(e.relatedTarget).data().id;
                var ptovta = $(e.relatedTarget).data().ptovta;
                var nrocbt = $(e.relatedTarget).data().nrocbt;
                alert(id);
                $("#ContentPlaceHolder1_hIdVenta").val(id);
                $("#ContentPlaceHolder1_lblNroFactND").text(String(ptovta).padStart(4, "0") + '-' + String(nrocbt).padStart(8, "0"));
                $("#ContentPlaceHolder1_txtPassND").focus();
            });
             $('#modalAnula').on('show.bs.modal', function (e) {
                var id = $(e.relatedTarget).data().id;
                alert(id);
                $("#ContentPlaceHolder1_txtUsuarioAnula").text("");
                $("#ContentPlaceHolder1_txtPassAnula").text("");
                $("#ContentPlaceHolder1_hIdVenta").val(id);
                $("#ContentPlaceHolder1_txtPassAnula").focus();
            });  
            $("#ContentPlaceHolder1_txtFecha_desde_h").focus();
        });
    </script>
</asp:Content>
