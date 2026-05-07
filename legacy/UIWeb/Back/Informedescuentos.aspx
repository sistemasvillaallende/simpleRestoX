<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Informedescuentos.aspx.cs"
    Inherits="UIWeb.Back.Informedescuentos" Culture="en-US" UICulture="es" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            position: relative;
            min-height: 1px;
            float: left;
            width: 100%;
            left: 0px;
            top: 0px;
            padding-left: 25px;
            padding-right: 25px;
        }

        @media (max-width: 600px) {
            .ocultar {
                display: none;
            }

            .HiddenCol {
                display: none;
            }
        }
    </style>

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
                <%--<div class="box-header">
                    <h3 class="box-title"><strong>IVA Ventas</strong></h3>
                </div>--%>
                <div class="box-body">
                    <div class="alert alert-warning alert-dismissible" role="alert" id="divError"
                        runat="server" visible="false">
                        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                        <strong>Error!</strong> <span id="txtError" runat="server"></span>
                    </div>
                    <section class="content-header">
                        <div class="row">
                            <div class="col-md-10 col-md-offset-1">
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
                                        <%-- &nbsp
                                        <a href="#" onclick="printDiv('tabVentas')" class="btn btn-default pull-right">
                                            <span class="fa fa-print" style="font-size: 25px;"></span>
                                        </a>--%>
                                    </div>
                                </div>
                                <div class="row">
                                    <br />
                                </div>
                                <div class="outer_div">
                                    <div class="row">
                                        <div class="col-xs-9">
                                            <h3 style="color: dimgray;"><strong>
                                                <asp:Label ID="lblTituloInforme" Font-Bold="true" Font-Size="18" ForeColor="GrayText" runat="server" Text="">
                                                </asp:Label>
                                            </strong></h3>
                                        </div>
                                        <div class="col-xs-3" style="padding-right: 30px; text-align: right;">
                                            <asp:Label ID="Label1" Font-Bold="true" Font-Size="8" ForeColor="GrayText"
                                                runat="server" Text="Fecha : ">
                                            </asp:Label>
                                            <asp:Label ID="lblFecha" Font-Bold="true" Font-Size="8"
                                                ForeColor="GrayText" runat="server" Text="">
                                            </asp:Label>
                                            <br />
                                            <asp:Label ID="Label3" Font-Bold="true" Font-Size="8" ForeColor="GrayText"
                                                runat="server" Text="Usuario : ">
                                            </asp:Label>
                                            <asp:Label ID="lblUsuario" Font-Bold="true" Font-Size="8"
                                                ForeColor="GrayText" runat="server" Text="">
                                            </asp:Label>
                                            <br />
                                            <asp:Label ID="Label2" Font-Bold="true" Font-Size="12" ForeColor="GrayText"
                                                runat="server" Text="Total: ">
                                            </asp:Label><asp:Label ID="lblTotal" Font-Bold="true" Font-Size="12"
                                                ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                            <br />
                                            <asp:Label ID="Label5" Font-Bold="true" Font-Size="12" ForeColor="GrayText"
                                                runat="server" Text="Cant.Mov.: ">
                                            </asp:Label><asp:Label ID="lblCantReg" Font-Bold="true" Font-Size="12"
                                                ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                            <br />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <hr style="border-top: 1px solid #a2a2a2;" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-12">
                                            <asp:Xml ID="Xml1" runat="server"></asp:Xml>
                                            <%--<div class="box-footer clearfix">
                                                </div>--%>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <%--<asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="consulta" />--%>
                                    <asp:GridView ID="gvDescuentos"
                                        runat="server"
                                        CellPadding="4"
                                        OnRowDataBound="gvDescuentos_RowDataBound"
                                        ForeColor="#333333"
                                        CssClass="table"
                                        AutoGenerateColumns="false"
                                        EmptyDataText="No Items Found!!!"
                                        GridLines="None">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="id_descuento" HeaderText="ID_Dto" />
                                            <asp:BoundField DataField="id_comanda" HeaderText="NºComanda" />
                                            <asp:BoundField DataField="id_venta" HeaderText="NºVenta" />
                                            <asp:BoundField DataField="fecha_descuento" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}"
                                                ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="14%" />
                                            <asp:BoundField DataField="usuario" HeaderText="Usuario" HeaderStyle-Width="10%"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="stropcion" HeaderText="Opcion" HeaderStyle-Width="10%"
                                                ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="strtipo" HeaderText="Tipo Dto." HeaderStyle-Width="10%"
                                                ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="total" HeaderText="Total" DataFormatString="{0:N}"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="descuento" HeaderText="Dto."
                                                ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="montodescuento" HeaderText="Monto Dto." DataFormatString="{0:N}"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="montofinal" HeaderText="Monto Final" DataFormatString="{0:N}"
                                                ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="id_cupon" HeaderText="Cupon" />
                                            <asp:BoundField DataField="observaciones" HeaderText="Obs." HeaderStyle-Width="20%"
                                                ItemStyle-HorizontalAlign="Left" />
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
                            </div>
                        </div>
                    </section>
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
                                <asp:TextBox ID="txtPassND" CssClass="form-control" runat="server"></asp:TextBox>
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
                                <asp:TextBox ID="txtClaveNC" CssClass="form-control" runat="server"></asp:TextBox>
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
                                <asp:TextBox ID="txtPassAnula" CssClass="form-control" runat="server"></asp:TextBox>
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
    </div>
    <!-- /.modal-dialog -->
    <script>
        function printDiv(nombreDiv) {
            var contenido = document.getElementById(nombreDiv).innerHTML;
            var contenidoOriginal = document.body.innerHTML;

            document.body.innerHTML = contenido;

            window.print();

            document.body.innerHTML = contenidoOriginal;
        }
    </script>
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
    <script src="https://cdnjs.cloudflare.com/ajax/libs/moment.js/2.18.1/moment.min.js"></script>

    <script>
        $.noConflict();
        jQuery(document).ready(function ($) {
              $('#' + '<%=gvDescuentos.ClientID %>').DataTable(
            //$('#tblVentas').DataTable(
                {
                    initComplete: function () {
                        $(this.api().table().container()).find('input').parent().wrap('<form>').parent().attr('autocomplete', 'off');
                    },
                    "language": {
                        "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
                        //,
                        //"decimal": ",",
                        //"thousands": "."
                    },
                    dom: 'Bfrtip',
                    "lengthMenu": [[8, 25, 50, -1], [8, 25, 50, "Todos"]],
                    "iDisplayLength": 8,
                    //buttons: ['excel', 'print'],
                    "order": [[0, "desc"]]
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
            });
            $('#modalND').on('show.bs.modal', function (e) {
                var id = $(e.relatedTarget).data().id;
                var ptovta = $(e.relatedTarget).data().ptovta;
                var nrocbt = $(e.relatedTarget).data().nrocbt;
                alert(id);
                $("#ContentPlaceHolder1_hIdVenta").val(id);
                $("#ContentPlaceHolder1_lblNroFactND").text(String(ptovta).padStart(4, "0") + '-' + String(nrocbt).padStart(8, "0"));
            });
            $('#modalAnula').on('show.bs.modal', function (e) {
                var id = $(e.relatedTarget).data().id;
                var ptovta = $(e.relatedTarget).data().ptovta;
                var nrocbt = $(e.relatedTarget).data().nrocbt;
                alert(id);
                $("#ContentPlaceHolder1_hIdVenta").val(id);
            });
        });
    </script>
</asp:Content>
