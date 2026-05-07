<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Facturacion_cobranza.aspx.cs"
    Inherits="UIWeb.Secure.Facturacion_cobranza" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        hr {
            margin-top: 20px;
            margin-bottom: 20px;
            border: 0;
            border-top: 1px solid #cecece;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="gvDetalleFactura" />
        </Triggers>
        <ContentTemplate>--%>
    <script type="text/javascript">
        function agregarPago() {
            $("#divMedioPago").show("slow");
        }
    </script>
    <asp:HiddenField ID="hPruductos" runat="server" />
    <asp:HiddenField ID="hIdCliente" runat="server" />
    <asp:HiddenField ID="hIdMesa" runat="server" />

    <section class="content-header">
        <h1><i class="fa fa-edit"></i>Movimientos de Fondos</h1>
    </section>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSave" />
        </Triggers>
        <ContentTemplate>
            <asp:HiddenField ID="hId" runat="server" />
            <asp:HiddenField ID="hDescuentoSiNo" runat="server" />
            <asp:HiddenField ID="hDescuentoMonto" runat="server" />
            <asp:HiddenField ID="hIdComanda" runat="server" />
            <div style="display: none;">
                <iframe runat="server" id="framePrint"></iframe>
            </div>
            <section class="content">
                <div class="row" id="divFactura" runat="server">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">
                                <h3 class="box-title" id="lblMesaCerrar" runat="server">CERRAR MESA: </h3>
                                <%--<button class="btn btn-success pull-right" type="button" 
                                    id="btnAgregarPago" onclick="agregarPago();">
                                    <span class="fa fa-plus"></span>
                                </button>--%>
                            </div>
                            <div class="box-body">
                                <div class="alert alert-warning alert-dismissible" role="alert" id="divError"
                                    runat="server" visible="false">
                                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                    <strong>Error!</strong> <span id="txtError" runat="server"></span>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="box box-info">
                                            <div class="box-header box-header-background-light with-border">
                                                <h3 class="box-title">ADICIONES</h3>
                                            </div>
                                            <div class="box-background">
                                                <div class="box-body">
                                                    <div class="row" style="margin-top: 20px;">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="gvDetalleVenta"
                                                                runat="server"
                                                                CellPadding="4"
                                                                OnRowDataBound="gvDetalleVenta_RowDataBound"
                                                                ShowHeader="true"
                                                                DataKeyNames="ID_VENTA,ID_PRODUCTO,CANTIDAD,COMENTARIO,IMPORTE,NOMBRE_PRODUCTO"
                                                                ForeColor="#333333"
                                                                CssClass="table table-condensed"
                                                                GridLines="None"
                                                                AutoGenerateColumns="False">
                                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="CANTIDAD" HeaderText="Cant." HeaderStyle-Width="5%" />
                                                                    <asp:BoundField DataField="NOMBRE_PRODUCTO" HeaderText="Item" HeaderStyle-Width="20%" />
                                                                    <asp:BoundField DataField="importe" HeaderText="Precio Unit." DataFormatString="{0:c}"
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="20%" />
                                                                    <asp:TemplateField HeaderText="SubTotal" HeaderStyle-Width="15%"
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <span runat="server" id="lblTotal"></span>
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
                                                <div class="box-footer">
                                                    <div class="row" style="padding-left: 15px; padding-right: 15px;">
                                                        <div class="col-md-12" style="background-color: gray;">
                                                            <h5 class="pull-left box-title" style="color: white;">TOTAL: </h5>
                                                            <h5 class="pull-right box-title" style="color: white;">$
                                                            <span id="txtMontoFactu" runat="server"></span></h5>
                                                        </div>
                                                    </div>
                                                    <div class="row" style="margin-top: 20px;">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="gvDescuentos"
                                                                runat="server"
                                                                CellPadding="4"
                                                                OnRowDataBound="gvDescuentos_RowDataBound"
                                                                OnRowCommand="gvDescuentos_RowCommand"
                                                                ShowHeader="true"
                                                                DataKeyNames="id_descuento, fecha_descuento, id_comanda, opcion, tipo, total, descuento, montodescuento, montofinal, usuario, id_cupon, observaciones"
                                                                ForeColor="#333333"
                                                                CssClass="table table-condensed"
                                                                EmptyDataText="No hay resultados..."
                                                                GridLines="None" AutoGenerateColumns="False" Caption="Descuentos: 1 Monto, 2 %,
                                                                Tipos: 1 Invitacion, 2 Empleados, 3 Propietarios, 4 Cupon, 5 Promocion ">
                                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="fecha_descuento" HeaderText="Fecha" HeaderStyle-Width="20%" />
                                                                    <asp:BoundField DataField="id_comanda" HeaderText="Comanda" HeaderStyle-Width="10%" />
                                                                    <%--<asp:BoundField DataField="opcion" HeaderText="Opcion" HeaderStyle-Width="10%" />
                                                                    <asp:BoundField DataField="tipo" HeaderText="Tipo" HeaderStyle-Width="10%" />--%>
                                                                    <asp:TemplateField HeaderText="Opcion">
                                                                        <ItemTemplate>
                                                                            <p><span runat="server" id="lblOpcion"></span></p>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Tipo">
                                                                        <ItemTemplate>
                                                                            <p><span runat="server" id="lblTipo"></span></p>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:BoundField DataField="total" HeaderText="Total" DataFormatString="{0:c}"
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="10%" />
                                                                    <asp:BoundField DataField="descuento" HeaderText="Dto."
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="10%" />
                                                                    <asp:TemplateField HeaderText="Imp.Dto." HeaderStyle-Width="10%"
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <%--<i class="fa fa-dollar"></i>&nbsp;--%>
                                                                            <span runat="server" id="lblImpDto"></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:BoundField DataField="montofinal" HeaderText="Monto Final" DataFormatString="{0:c}" HeaderStyle-Width="15%"
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"></asp:BoundField>

                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton
                                                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="eliminar"
                                                                                ID="lbtnQuitarDto" runat="server">
                                                                        <i class="fa fa-remove" style="color:red;"></i>
                                                                            </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <EditRowStyle BackColor="#999999"></EditRowStyle>
                                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
                                                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></HeaderStyle>
                                                                <PagerStyle HorizontalAlign="Center" BackColor="#284775" ForeColor="White"></PagerStyle>
                                                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333"></RowStyle>
                                                                <EmptyDataRowStyle BackColor="LightBlue" ForeColor="Red" />
                                                                <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333"></SelectedRowStyle>
                                                                <SortedAscendingCellStyle BackColor="#E9E7E2"></SortedAscendingCellStyle>
                                                                <SortedAscendingHeaderStyle BackColor="#506C8C"></SortedAscendingHeaderStyle>
                                                                <SortedDescendingCellStyle BackColor="#FFFDF8"></SortedDescendingCellStyle>
                                                                <SortedDescendingHeaderStyle BackColor="#6F8DAE"></SortedDescendingHeaderStyle>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                    <div class="row" style="padding-left: 15px; padding-right: 15px;" id="divTotalDto" visible="false" runat="server">
                                                        <div class="col-md-12" style="background-color: gray;">
                                                            <h5 class="pull-left box-title" style="color: white;">TOTAL con Descuento: </h5>
                                                            <h5 class="pull-right box-title" style="color: white;"><i class="fa fa-dollar"></i>&nbsp;
                                                            <span id="txtMontoFinal" runat="server"></span></h5>
                                                        </div>
                                                    </div>
                                                    <div class="row" style="margin-top: 15px; text-align: right;">
                                                        <div class="col-md-12">
                                                            <!--BOTON AGREGAR DESCUENTOS-->
                                                            <button type="button" class="btn btn-success" runat="server"
                                                                id="btnDescuento" style="text-align: center;"
                                                                data-toggle="modal" data-target="#modal"
                                                                onclick="abreModal('1','1','1','1');">
                                                                Aplicar Descuentos
                                                            <br />
                                                                <span class="fa fa-calculator" style="font-size: 22px;"></span>
                                                            </button>
                                                            <!--BOTON IMPRIMIR CUENTA NO AFECTA FACTURACION-->
                                                            <button type="button" class="btn btn-success" runat="server"
                                                                id="btnCuenta" style="text-align: center;"
                                                                onserverclick="btnCuenta_ServerClick">
                                                                Imprimir Cuenta
                                                            <br />
                                                                <span class="fa fa-money" style="font-size: 22px;"></span>
                                                            </button>
                                                        </div>
                                                    </div>


                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6" style="min-height: 400px;">
                                        <div class="box box-primary" style="box-shadow: 1px 1px 12px 10px rgba(0,0,0,0.1);">
                                            <div class="box-header box-header-background-light with-border">
                                                <h3 class="box-title">PAGO: </h3>
                                                <%--<h3 class="pull-right box-title">TOTAL: $                                                                                                             
                                                    
                                                </h3>--%>
                                            </div>
                                           <%-- <div class="box-background">
                                                <div class="box-body">
                                                    <div class="row" id="divMedioPagoSimple">
                                                        <div class="col-md-4">
                                                            <label>Medio de Pago</label>
                                                            <asp:DropDownList ID="DropDownList1"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="DDLMediosPAgo_SelectedIndexChanged"
                                                                CssClass="form-control"
                                                                runat="server">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Plan de Pago</label>
                                                                <asp:DropDownList ID="DropDownList2"
                                                                    CssClass="form-control"
                                                                    runat="server">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div style="display: none;">
                                                            <label>Nro. Cupon</label>
                                                            <asp:TextBox ID="TextBox1" CssClass="form-control" Enabled="false"
                                                                runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <label>Saldo</label>
                                                            <div class="input-group">
                                                                <span class="input-group-addon" id="basic-addon2">$</span>
                                                                <asp:TextBox ID="TextBox2"
                                                                    CssClass="form-control" runat="server"></asp:TextBox>
                                                            </div>

                                                        </div>
                                                        <div class="col-md-2" style="padding-top: 25px;">
                                                            <asp:LinkButton ID="LinkButton1"
                                                                OnClick="lbtnAddValor_Click"
                                                                CssClass="btn btn-success "
                                                                runat="server"><i class="fa fa-check"></i> </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <div class="box-background">
                                                <div class="box-body">
                                                    <div class="row" id="divMedioPago">
                                                        <div class="col-md-4">
                                                            <label>Medio de Pago</label>
                                                            <asp:DropDownList ID="DDLMediosPAgo"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="DDLMediosPAgo_SelectedIndexChanged"
                                                                CssClass="form-control"
                                                                runat="server">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Plan de Pago</label>
                                                                <asp:DropDownList ID="DDLCuotas"
                                                                    CssClass="form-control"
                                                                    runat="server">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div style="display: none;">
                                                            <label>Nro. Cupon</label>
                                                            <asp:TextBox ID="txtNroCupon" CssClass="form-control" Enabled="false"
                                                                runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <label>Saldo</label>
                                                            <div class="input-group">
                                                                <span class="input-group-addon" id="basic-addon1">$</span>
                                                                <asp:TextBox ID="txtMontoVal"
                                                                    CssClass="form-control" runat="server"></asp:TextBox>
                                                            </div>

                                                        </div>
                                                        <div class="col-md-2" style="padding-top: 25px;">
                                                            <asp:LinkButton ID="lbtnAddValor"
                                                                OnClick="lbtnAddValor_Click"
                                                                CssClass="btn btn-success "
                                                                runat="server"><i class="fa fa-check"></i> </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row" style="margin-top: 20px;">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="gvValores"
                                                                runat="server"
                                                                CellPadding="4"
                                                                DataKeyNames="MEDIO_PAGO,PLAN_PAGO,MONTO,ID_PLAN_PAGO"
                                                                ShowHeader="false"
                                                                ForeColor="#333333"
                                                                OnRowDataBound="gvValores_RowDataBound"
                                                                OnRowCommand="gvValores_RowCommand"
                                                                CssClass="table table-condensed"
                                                                GridLines="None" AutoGenerateColumns="False">
                                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="MEDIO_PAGO" HeaderText="Medio de Pago" />
                                                                    <asp:BoundField DataField="PLAN_PAGO" HeaderText="Plan de Pago" />
                                                                    <asp:BoundField DataField="MONTO" ItemStyle-HorizontalAlign="Right" HeaderText="Monto" DataFormatString="{0:c}" />
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton
                                                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="eliminar"
                                                                                ID="lbtnQuitar" runat="server">
                                                                        <i class="fa fa-remove" style="color:red;"></i>
                                                                            </asp:LinkButton>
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
                                                        <div class="col-md-8 col-md-offset-4" style="padding-right: 30px;">
                                                            <p>
                                                                <strong class="pull-left box-title">Subtotal: </strong>
                                                                <strong class="pull-right box-title"><i class="fa fa-dollar"></i>&nbsp;
                                                                <span id="Span1" runat="server"></span>
                                                                </strong>
                                                            </p>
                                                            <br />
                                                            <p>
                                                                <strong class="pull-left box-title">Importe Otros Tributos: </strong>
                                                                <strong class="pull-right box-title"><i class="fa fa-dollar"></i>&nbsp;
                                                                <span id="Span2" runat="server"></span>
                                                                </strong>
                                                            </p>
                                                            <br />
                                                            <p>
                                                                <strong class="pull-left box-title">TOTAL: </strong>
                                                                <strong class="pull-right box-title"><i class="fa fa-dollar"></i>&nbsp;
                                                                <span id="txtSaldo" runat="server"></span>
                                                                </strong>
                                                            </p>
                                                        </div>
                                                    </div>
                                                    <div class="box-footer">
                                                        <div class="modal fade in" id="modalCUIT">
                                                            <div class="modal-dialog">
                                                                <div class="modal-content">
                                                                    <div class="modal-header">
                                                                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                                            <span aria-hidden="true">×</span></button>
                                                                        <h4 class="modal-title">CUIT Cliente</h4>
                                                                    </div>
                                                                    <div class="modal-body">
                                                                        <div class="form-group">
                                                                            <label>C.U.I.T. del Cliente</label>
                                                                            <asp:TextBox ID="txtCuitCliente" CssClass="form-control"
                                                                                placeholder="Ingrese el CUIT del Cliente"
                                                                                runat="server"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="modal-footer" style="text-align: right;">
                                                                        <button type="button" class="btn btn-default" data-dismiss="modal">Salir</button>
                                                                        <button type="button" class="btn btn-primary"
                                                                            runat="server" id="btnFacturarA"
                                                                            onserverclick="btnFacturarA_ServerClick">
                                                                            Aceptar</button>
                                                                    </div>
                                                                </div>
                                                                <!-- /.modal-content -->
                                                            </div>
                                                            <!-- /.modal-dialog -->
                                                        </div>


                                                        <br />
                                                        <p style="display: none;">
                                                            <strong class="pull-left box-title">VUELTO: </strong>
                                                            <strong class="pull-right box-title"><i class="fa fa-dollar"></i>&nbsp;
                                                                <span id="txtVuelto" runat="server"></span>
                                                            </strong>
                                                        </p>
                                                        <br />
                                                        <hr />
                                                        <!--FACTURACION LUEGO DE GUARDAR PAGOS
                                                        <button type="button" class="btn btn-success pull-right" runat="server"
                                                            id="btnSave" style="text-align: center;"
                                                            onserverclick="btnSave_ServerClick">
                                                            Pre-Venta
                                                            <br />
                                                            <span class="fa fa-money" style="font-size: 22px;"></span>
                                                        </button>-->
                                                        <button type="button" class="btn btn-default pull-right" data-toggle="modal"
                                                            id="btnFacturaA" runat="server" data-target="#modalCUIT">
                                                            Factura A
                                                            <br />
                                                            <span class="fa fa-money" style="font-size: 22px;"></span>
                                                        </button>
                                                        <button type="button" class="btn btn-primary pull-right" runat="server"
                                                            id="btnFacturaB"
                                                            onserverclick="btnFacturaB_ServerClick">
                                                            Factura B
                                                            <br />
                                                            <span class="fa fa-money" style="font-size: 22px;"></span>
                                                        </button>
                                                        <!--GUARDAR PAGOS-->
                                                        <asp:LinkButton OnClick="btnFacturar_Click" ID="btnFacturar"
                                                            CssClass="btn btn-primary pull-right"
                                                            OnClientClick="this.disabled=true;this.value = 'Registrando pago...'"
                                                            UseSubmitBehavior="false"
                                                            runat="server">
                                                            Aceptar
                                                            <br />
                                                            <span class="fa fa-save" style="font-size: 22px;"></span>
                                                        </asp:LinkButton>
                                                        <a href="Mesas.aspx" id="btnCancelar" runat="server" class="btn btn-danger pull-right">Salir
                                                            <br />
                                                            <span class="fa fa-remove" style="font-size: 22px;"></span>
                                                        </a>
                                                        <%--<asp:TextBox ID="txtTot" Enabled="false" runat="server"></asp:TextBox></h4>--%>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div id="resultados_ajax" class="col-md-12" style="margin-top: 4px">
                                    <asp:Label ID="lblError2" ForeColor="Red" runat="server" Text=""></asp:Label>
                                </div>
                                <div id="resultados" class="col-md-12" style="margin-top: 4px"></div>
                                <div class="box-footer" style="text-align: right;">
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <div id="divCliente" runat="server" visible="false" class="col-md-6 col-md-offset-3">
                    <div class="box box-primary">
                        <div class="box-header">
                            <h4 class="modal-title">Cargar Datos cliente</h4>
                        </div>
                        <div class="box-body" id="divNuevoCliente" runat="server" visible="false">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>CUIT</label>
                                        <asp:TextBox ID="txtCuit" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Nombre</label>
                                        <asp:TextBox ID="txtNombre" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Apellido</label>
                                        <asp:TextBox ID="txtApellido" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Direccion</label>
                                        <asp:TextBox ID="txtDireccion" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12" style="text-align: right;">
                                    <button type="button" class="btn btn-warning" id="btnCancelAddCliente" runat="server"
                                        onserverclick="btnCancelAddCliente_ServerClick">
                                        Cancelar</button>
                                    <button type="button" class="btn btn-primary" id="btnTfA" runat="server">
                                        Aceptar</button>
                                </div>
                            </div>
                        </div>
                        <div class="box-body" id="divListaCliente" runat="server">
                            <div class="row">
                                <div class="col-md-12" style="text-align: right; padding-bottom: 15px;">
                                    <asp:LinkButton ID="btnCancelFactA" CssClass="btn btn-warning"
                                        OnClick="btnCancelFactA_Click" runat="server">
                                    <span class="fa fa-sign-out"></span>&nbsp;
                                    Cancelar
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnAddCliente" CssClass="btn btn-primary"
                                        OnClick="btnAddCliente_Click" runat="server">
                                    <span class="fa fa-plus"></span>&nbsp;
                                    Agregar Cliente
                                    </asp:LinkButton>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:GridView ID="gvClientes"
                                        CssClass="table"
                                        runat="server"
                                        CellPadding="4"
                                        EmptyDataText="No se encontraron clientes"
                                        ForeColor="#333333"
                                        GridLines="None">
                                        <Columns>
                                            <asp:BoundField DataField="CUIT" HeaderText="CUIT" />
                                            <asp:BoundField DataField="APELLIDO" HeaderText="APELLIDO" />
                                            <asp:BoundField DataField="NOMBRE" HeaderText="NOMBRE" />
                                            <asp:BoundField DataField="CALLE" HeaderText="DRECCION" />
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
                        <div class="box-footer">
                        </div>
                    </div>
                    <!-- /.modal-dialog -->
                </div>
                <div class="row" style="margin-top: 20px;">
                    <div class="col-md-12">
                        <div class="modal fade in" id="modal-tags">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h4 class="modal-title" id="myModalLabel" style="color: black;">AGREGAR Descuentos
                                        </h4>
                                    </div>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Opcion</label>
                                                    <asp:DropDownList ID="ddListOpcion" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                        <asp:ListItem Value="1">Dto Monto</asp:ListItem>
                                                        <asp:ListItem Value="2">Dto Porcentaje</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                                        Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                        ErrorMessage="Seleccione Opcion" ControlToValidate="ddListOpcion">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-6">
                                                <label>Monto / o %</label>
                                                <div class="input-group">
                                                    <div class="input-group-btn">
                                                        <button type="button" onclick="minusCantidad()" class="btn btn-info">-</button>
                                                    </div>
                                                    <!-- /btn-group -->
                                                    <input type="number" id="txtCant" style="text-align: center;" value="1" min="1" class="form-control" runat="server" />
                                                    <div class="input-group-btn">
                                                        <button type="button" onclick="addCantidad()" class="btn btn-info">+</button>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Tipo</label>
                                                    <asp:DropDownList ID="ddListTipo" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                        <asp:ListItem Value="1">Invitacion</asp:ListItem>
                                                        <asp:ListItem Value="2">Empleados</asp:ListItem>
                                                        <asp:ListItem Value="3">Propietarios</asp:ListItem>
                                                        <asp:ListItem Value="4">Cupon</asp:ListItem>
                                                        <asp:ListItem Value="5">Promocion</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                                        Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                        ErrorMessage="Seleccione Tipo de Descuento" ControlToValidate="ddListTipo">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Observaciones:</label>
                                                    <asp:TextBox runat="server" Rows="4"
                                                        TextMode="MultiLine"
                                                        CssClass="form-control"
                                                        ID="txtObservaciones"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="modal-footer">
                                        <button type="button" class="btn btn-default pull-left" data-dismiss="modal">Cancelar</button>
                                        <button type="button" runat="server" id="btnAceptarDescuento" data-dismiss="modal"
                                            onserverclick="btnAceptarDescuento_ServerClick" class="btn btn-primary">
                                            Aceptar</button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>

    <script>
        function abreModal(idopcion, cantidad, idtipo, idtipo) {
            $("#ContentPlaceHolder1_ddListOpcion").val(idopcion);
            $("#ContentPlaceHolder1_txtCant").val(cantidad);
            $("#ContentPlaceHolder1_hddListTipo").val(idtipo);
            $("#ContentPlaceHolder1_txtObservaciones").text("");
            $("#modal-tags").modal();
            $("#ContentPlaceHolder1_ddListOpcion").focus();            
        }
    </script>

    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1/jquery.min.js"></script>
    <script type="text/javascript" src="../js/MaxLength.min.js"></script>
    <script type="text/javascript">
        $(function () {
            //Specifying the Character Count control explicitly
            $("[id*=ContentPlaceHolder1_txtObservaciones]").MaxLength(
                {
                    MaxLength: 400,
                    CharacterCountControl: $('#counter')
                });

            //Disable Character Count
            //$("[id*=TextBox3]").MaxLength(
            //{
            //    MaxLength: 20,
            //    DisplayCharacterCount: false
            //});
        });

        function addCantidad() {
            var cant = parseInt($('#txtCant').val(), 10);
            cant = cant + 1;
            $('#txtCant').val(cant);
        }
        function minusCantidad() {
            var cant = parseInt($('#txtCant').val(), 10);
            if (cant > 1) {
                cant = cant - 1;
            }
            $('#txtCant').val(cant);
        }
    </script>





</asp:Content>
