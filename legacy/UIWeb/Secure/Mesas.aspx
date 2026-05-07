<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Mesas.aspx.cs" Inherits="UIWeb.Secure.Mesas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <%--<link href="../App_Themes/Redips/style.css?v=1" rel="stylesheet" />--%>
    <style>
        td {
            width: 70px;
            border: none !important;
        }
    </style>
    <script type="text/javascript">
        function abreMesa(id, nro, estado, idVta) {
            if (estado == 0) {
                $("#ContentPlaceHolder1_hIdMesa").val(id);
                $("#ContentPlaceHolder1_divAbrirMesa").show('slow');
                $("#ContentPlaceHolder1_divMesas").hide('slow');
                $("#ContentPlaceHolder1_divEsperaFactura").hide('slow');
                $("#ContentPlaceHolder1_divCuenta").hide('slow');
                //__doPostBack('abreMesa', id);
            }
            $("#ContentPlaceHolder1_hMesa").val(nro);
            $("#ContentPlaceHolder1_hIdVenta").val(idVta);
            if (estado == 1) {
                $("#ContentPlaceHolder1_hIdMesa").val(id);
                $("#ContentPlaceHolder1_hMesa").val(nro);
                __doPostBack('comanda', idVta);
            }
            if (estado == 2) {
                __doPostBack('facturar', idVta);
            }
            return false;
        }
        function CancaleMesa() {
            $("#ContentPlaceHolder1_divAbrirMesa").hide('slow');
            $("#ContentPlaceHolder1_divMesas").show('slow');
            $("#ContentPlaceHolder1_divEsperaFactura").show('slow');
            $("#ContentPlaceHolder1_divCuenta").hide('slow');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:HiddenField ID="hEstado" runat="server" />
    <asp:HiddenField ID="hIdVenta" runat="server" />
    <asp:HiddenField ID="hMesa" runat="server" />

    <asp:HiddenField ID="hPos" runat="server" />
    <asp:HiddenField ID="hId" runat="server" />
    <asp:HiddenField ID="hIdMesa" runat="server" />
    <asp:HiddenField ID="hIdSalon" Value="1" runat="server" />
    <asp:HiddenField ID="hAgregaEdita" runat="server" />
    <asp:HiddenField ID="hIdPress" runat="server" />

    <asp:HiddenField ID="hIdDetalleComanda" runat="server" />
    <div style="display: none;">
        <iframe runat="server" id="framePrint"></iframe>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <div class="alert alert-danger alert-dismissible fade in" role="alert" id="divError"
                    runat="server" visible="false">
                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                        <span aria-hidden="true">×</span></button>
                    <h4>Error!</h4>
                    <p id="txtError" runat="server">
                    </p>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-8" id="divMesas" runat="server"
                style="background-color: white; padding-top: 30px; padding-bottom: 50px;">
                <div id="redips-drag" style="margin: 0; max-width: 100%;">
                    <div class="nav-tabs-custom" style="margin-bottom: 10px;">
                        <ul class="nav nav-tabs" id="divSalones" runat="server">
                        </ul>
                        <!-- /.tab-content -->
                    </div>
                    <asp:Table ID="tbMesa" Style="table-layout: fixed; max-width: 100%; width: inherit; margin-top: 50px;" runat="server"></asp:Table>
                    <asp:GridView ID="gvMesas"
                        CssClass="table"
                        runat="server"
                        CellPadding="4"
                        AutoGenerateColumns="false"
                        ForeColor="#333333"
                        Font-Bold="true"
                        OnRowDataBound="gvMesas_RowDataBound"
                        GridLines="None">
                        <Columns>
                            <asp:BoundField ControlStyle-Font-Bold="true" HeaderStyle-Width="10"
                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                DataField="NUMERO_MESA" HeaderText="MESA" ControlStyle-Width="5%" />
                            <asp:BoundField DataField="USUARIO" HeaderText="CAMARERO" />
                            <asp:TemplateField HeaderText="ESTADO">
                                <ItemTemplate>
                                    <asp:Label ID="lblEstado" runat="server" Text=""></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="TOTAL" HeaderText="TOTAL" DataFormatString="{0:c}" />
                            <asp:TemplateField ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <div id="divAccion" runat="server">
                                        <span style="color: white; font-size: 20px;" class="fa fa-hand-o-right"></span>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle BackColor="White" ForeColor="white"></AlternatingRowStyle>
                        <EditRowStyle BackColor="#999999"></EditRowStyle>
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
                        <HeaderStyle BackColor="white" Font-Bold="True" ForeColor="black"></HeaderStyle>
                        <PagerStyle HorizontalAlign="Center" BackColor="#284775" ForeColor="White"></PagerStyle>
                        <RowStyle BackColor="#F7F6F3" ForeColor="white"></RowStyle>
                        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="White"></SelectedRowStyle>
                        <SortedAscendingCellStyle BackColor="#E9E7E2"></SortedAscendingCellStyle>
                        <SortedAscendingHeaderStyle BackColor="#506C8C"></SortedAscendingHeaderStyle>
                        <SortedDescendingCellStyle BackColor="#FFFDF8"></SortedDescendingCellStyle>
                        <SortedDescendingHeaderStyle BackColor="#6F8DAE"></SortedDescendingHeaderStyle>
                    </asp:GridView>
                </div>
            </div>
            <div class="col-md-4" id="divEsperaFactura" runat="server">
                <div class="box box-primary">
                    <div class="box-header">
                        <h3 class="box-title">Espera Facturacion</h3>
                    </div>
                    <div class="box-body">
                        <asp:GridView ID="gvEsperaFactura"
                            CssClass="table table-hover"
                            runat="server"
                            CellPadding="4"
                            AutoGenerateColumns="false"
                            ForeColor="#333333"
                            Font-Bold="true"
                            OnRowDataBound="gvMesas_RowDataBound"
                            GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="SALON" HeaderText="SALON" />
                                <asp:BoundField ControlStyle-Font-Bold="true" HeaderStyle-Width="10"
                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataField="NUMERO_MESA" HeaderText="MESA" ControlStyle-Width="5%" />
                                <asp:BoundField DataField="USUARIO" HeaderText="CAMARERO" />
                                <asp:BoundField DataField="TOTAL" HeaderText="TOTAL" DataFormatString="{0:c}" />
                                <asp:TemplateField ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                    <ItemTemplate>
                                        <div id="divAccion" runat="server">
                                            <span style="color: white; font-size: 20px;" class="fa fa-hand-o-right"></span>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>

                        </asp:GridView>
                    </div>
                    <div class="box-footer"></div>
                </div>

            </div>
            <div class="col-md-12" id="divAbrirMesa" runat="server"
                style="background-color: white; padding-top: 30px; padding-bottom: 50px; min-height: 600px; display: none;">
                <div class="box box-primary">
                    <div class="box-header with-border" style="background-color: #3c8dbc; color: white;">
                        <h3 class="box-title">Mesa <span id="lblNombreMesa"></span></h3>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body no-padding">
                        <div class="row">
                            <div class="col-md-12" style="padding: 30px;">
                                <div class="form-group">
                                    <label>Cantidad de personas</label>
                                    <asp:TextBox CssClass="form-control" ID="txtCantPersonas" TextMode="Number" runat="server"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label>Cliente</label>
                                    <asp:DropDownList CssClass="form-control" ID="DDLCliente" runat="server">
                                        <asp:ListItem Text="Consumidor Final" Value="4"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label>Camarero</label>
                                    <asp:DropDownList CssClass="form-control" ID="DDLCamarero" runat="server">
                                        <asp:ListItem>Camarero 1</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label>Observaciones</label>
                                    <asp:TextBox CssClass="form-control" ID="txtObs" TextMode="MultiLine" runat="server"></asp:TextBox>
                                </div>
                                <div style="text-align: right;">
                                    <input id="btnCancelar" onclick="CancaleMesa()" type="button" class="btn btn-warning" value="Cancelar" />

                                    <input id="btnAceptar" type="button" class="btn btn-primary"
                                        value="Abrir Mesa" runat="server" onserverclick="btnAceptar_ServerClick" />
                                </div>

                            </div>
                        </div>
                        <!-- /.row -->
                    </div>



                    <!-- /.box-body -->
                </div>
            </div>
            <div class="col-md-12" id="divCuenta" runat="server"
                style="background-color: white; padding-top: 30px; padding-bottom: 50px; min-height: 600px; display: none;">
                <div class="box">
                    <div class="box-header" style="margin-top: 20px;">
                        <h3 class="box-title">Mesa: <span id="lblNroMesa" runat="server"></span></h3>
                        <div class="pull-right box-tools">
                            <button type="button" class="btn btn-primary btn-sm pull-right"
                                data-widget="collapse" data-toggle="tooltip" title=""
                                runat="server" onserverclick="Unnamed_ServerClick"
                                style="margin-right: 5px;" data-original-title="Collapse">
                                <i class="fa fa-plus" style="font-size: 18px;"></i>
                            </button>
                        </div>
                    </div>
                    <!-- /.box-header -->
                    <div class="box-body no-padding" style="min-height: 100px; padding: 15px !important">
                        <asp:GridView
                            AutoGenerateColumns="false"
                            ID="gvCustomers"
                            CssClass="table"
                            ShowFooter="true"
                            OnRowCommand="gvCustomers_RowCommand"
                            OnRowDataBound="gvCustomers_RowDataBound"
                            ShowHeader="true"
                            runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                            <Columns>
                                <asp:TemplateField HeaderText="PLATO" ItemStyle-Width="70%">
                                    <ItemTemplate>
                                        <div>
                                            <p><strong><%# Eval("NOMBRE_PRODUCTO") %></strong></p>
                                            <p>
                                                <small>
                                                    <asp:Label ID="lblListaTags" runat="server" Text=""></asp:Label></small>
                                            </p>
                                            <p><small><%# Eval("OBS") %></small></p>

                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField ItemStyle-Width="150px" DataFormatString="{0:c}" 
                                    HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" 
                                    DataField="PRECIO" HeaderText="IMPORTE" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtnEliminar"
                                            CommandName="eliminar"
                                            Font-Size="20"
                                            ToolTip="Eliminar"
                                            OnClientClick="return confirm('¿Esta seguro de quitar el producto de la comanda?');"
                                            CommandArgument='<%# Eval("id") %>'
                                            runat="server">
                                            <span class="fa fa-remove" style="color:red;"></span>
                                        </asp:LinkButton>
                                        <span id="btnImpreso" runat="server" class="fa fa-print" style="color: gray; font-size: 20px;"></span>
                                        <a href="#" runat="server" id="btnEliminaComanda"
                                            data-toggle="modal" data-target="#modalNC"
                                            data-id='<%# Eval("id") %>'
                                            data-item='<%# Eval("NOMBRE_PRODUCTO") %>'>
                                            <span style="color: red; font-size: 20px;" class="fa fa-trash"></span></a>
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
                    <!-- /.box-body -->
                    <div class="box-footer" style="text-align: right;">
                        <asp:Button ID="btnLiberar" runat="server" CssClass="btn btn-danger"
                            Text="Liberar Mesa" OnClick="btnLiberar_Click" />
                        <asp:Button ID="btnCancelarCuenta" runat="server" CssClass="btn btn-primary"
                            Text="Volver" OnClick="btnCancelar_Click" />
                        <%--                        <a id="modal" href="#modalPrint" role="button" runat="server" visible="false"
                            class="btn btn-info" data-toggle="modal">
                            <span class="fa fa-print"></span>&nbsp; Imprimir Comanda
                        </a>--%>
                        <asp:Button ID="btnPrintTick" runat="server"
                            OnClick="btnPrintTicket_ServerClick"
                            CssClass="btn btn-primary"
                            OnClientClick="this.disabled=true;this.value = 'Procesando...'" UseSubmitBehavior="false"
                            Text="Imprimir Comanda" />
                        <asp:Button ID="btnCerrarMesa" Visible="false" runat="server" CssClass="btn btn-warning"
                            Text="Cerrar Mesa" OnClick="btnCerrarMesa_Click" />
                        <button type="button" class="btn btn-default" data-toggle="modal" data-target="#modalCambioMesa">
                            Cambiar Mesa
                        </button>
                    </div>
                </div>
            </div>

            <div class="col-md-3" id="divEditMesa" style="display: none; margin-top: 50px;">
            </div>
        </div>

        <div class="modal fade" id="modalPrint" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: #3c8dbc;">
                        <h4 class="modal-title" id="myModalLabel" style="color: white;">Imprimir Ticket
                        </h4>
                        <button type="button" class="close" data-dismiss="modal">
                            <span aria-hidden="true">×</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Seleccione Impresora"></asp:Label>
                            <asp:DropDownList ID="DDLImpresora" CssClass="form-control" runat="server"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="modal-footer">

                        <button type="button" class="btn btn-secondary" data-dismiss="modal">
                            Cancelar
                        </button>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div class="modal fade in" id="modalCambioMesa">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">×</span></button>
                    <h4 class="modal-title">Cambio de mesa</h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <asp:UpdatePanel ID="uPanelCambioMesa"
                            UpdateMode="Conditional" runat="server">
                            <ContentTemplate>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Salon</label>
                                        <asp:DropDownList ID="DDLSalon" CssClass="form-control"
                                            AutoPostBack="true"
                                            OnSelectedIndexChanged="DDLSalon_SelectedIndexChanged"
                                            runat="server">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Mesa</label>
                                        <asp:DropDownList
                                            ID="DDLMesa" CssClass="form-control" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese usuario supervisor</label>
                                <asp:TextBox ID="txtUsuCambioMesa" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Ingrese clave supervisor</label>
                                <asp:TextBox ID="txtPassCambioMesa" TextMode="Password" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer" style="text-align: right;">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <button type="button" class="btn btn-primary" id="btnCambioMesa" runat="server"
                        onserverclick="btnCambioMesa_ServerClick">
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
                    <h4 class="modal-title">Anula item comanda:  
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
                                <asp:TextBox ID="txtClaveNC" TextMode="Password" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer" style="text-align: right;">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <button type="button" class="btn btn-primary" runat="server" id="btnCancelaComanda"
                        onserverclick="btnCancelaComanda_ServerClick">
                        Aceptar</button>
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
    <script>
        $(document).ready(function (e) {
            $('#modalNC').on('show.bs.modal', function (e) {

                var id = $(e.relatedTarget).data().id;
                var item = $(e.relatedTarget).data().item;

                $("#ContentPlaceHolder1_hIdDetalleComanda").val(id);
                $("#ContentPlaceHolder1_lblNroFact").text(item);
            });
        });
    </script>
</asp:Content>
