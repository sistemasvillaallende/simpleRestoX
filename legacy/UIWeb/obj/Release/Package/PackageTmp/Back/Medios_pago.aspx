<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Medios_pago.aspx.cs"
    Inherits="UIWeb.Back.Medios_pago" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
    <link rel="stylesheet" type="text/css" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.6.1/css/buttons.dataTables.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <%--<asp:UpdatePanel ID="uPanelCliente" UpdateMode="Conditional" runat="server">
        <ContentTemplate>--%>
    <asp:HiddenField ID="hID" runat="server" />
    <div class="container">
        <section class="content-header">
            <div class="row">
                <div class="col-md-12">
                    <h1 style="color: #3c8dbc;">Medios de Pago</h1>
                    <hr style="border-top: 1px solid #5d7b9d;" />
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div style="text-align: right" id="divActualiza" runat="server">
                        <a href="#" class="btn btn-primary" onclick="abreModal('','','','');">
                            <span class="fa fa-plus-square" style="font-size: 20px;"></span>&nbsp;Agregar Medios de Pagos
                        </a>
                        <a id="btnSalir"
                            runat="server"
                            href="Index.aspx"
                            class="btn btn-success ">
                            <span style="font-weight: 800;" class="fa fa-close">&nbsp;Salir
                            </span></a>
                    </div>
                </div>
            </div>
        </section>
        <!-- Main content -->
        <section class="content">
            <div class="row" style="margin-top: 20px;">
                <div class="col-md-12" id="divLista" runat="server">
                    <asp:GridView ID="gvMedios"
                        CssClass="table"
                        runat="server"
                        OnRowDataBound="gvMedios_RowDataBound"
                        OnRowCommand="gvMedios_RowCommand"
                        CellPadding="4"
                        AutoGenerateColumns="false"
                        ForeColor="#333333"
                        GridLines="None"
                        DataKeyNames="id">
                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                        <Columns>
                            <asp:BoundField DataField="ID" HeaderText="ID" />
                            <asp:BoundField DataField="NOMBRE" HeaderText="DESCRIPCION" />
                            <asp:BoundField DataField="FECHA_ALTA" HeaderText="Fecha Alta" />
                            <asp:BoundField DataField="DIAS_ACREDITACION" HeaderText="DIAS_ACREDITACION" />
                            <asp:TemplateField HeaderText="Activa">
                                <ItemTemplate>
                                    <p><i class="fa fa-check-square"></i>&nbsp;<%# (Convert.ToInt16(Eval("activa"))) == 1 ? "Activo" : "No" %></p>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Por Defecto">
                                <ItemTemplate>
                                    <p><i class="fa fa-check-square"></i>&nbsp;<%# (Convert.ToInt16(Eval("por_defecto"))) == 1 ? "Por Defecto" : "No" %></p>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="TipoMov.">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddListTipoMov" CssClass="form-control" Enabled="false" runat="server">
                                        <asp:ListItem Value="1">Efectivo</asp:ListItem>
                                        <asp:ListItem Value="2">T.Debito</asp:ListItem>
                                        <asp:ListItem Value="3">T.Credito</asp:ListItem>
                                    </asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="IMAGEN" HeaderText="IMAGEN" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <%--<asp:LinkButton
                                        ID="lbtnEditar"
                                        Font-Size="18"
                                        ToolTip="Editar"
                                        CommandName="editar"
                                        CommandArgument="<%#Container.DataItemIndex%>"
                                        runat="server">
                                        <i class="fa fa-edit"></i>
                                        </asp:LinkButton>--%>
                                    <a href="#" title="Editar" onclick="abreModal('<%#Eval("NOMBRE")%>','<%#Eval("ACTIVA")%>','<%#Eval("ID_TIPO_PAGO")%>','<%#Eval("ID")%>');">
                                        <span class="fa fa-edit" style="font-size: 20px;"></span>
                                    </a>
                                    <asp:LinkButton
                                        ID="lbtnPorDefecto"
                                        Font-Size="18"
                                        ToolTip="Desactivar Por Defecto"
                                        CommandName="por_defecto"
                                        CommandArgument="<%#Container.DataItemIndex%>"
                                        runat="server">
                                        <i class="fa fa-eye"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton
                                        ID="lbtnNoDefecto"
                                        Font-Size="18"
                                        ToolTip="Activar Por Defecto"
                                        CommandName="no_defecto"
                                        CommandArgument="<%#Container.DataItemIndex%>"
                                        runat="server">
                                        <i class="fa fa-eye-slash"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton
                                        ID="lbtnDesactivar"
                                        Font-Size="18"
                                        ToolTip="Desactivar"
                                        CommandName="desactivar"
                                        CommandArgument="<%#Container.DataItemIndex%>"
                                        runat="server">
                                        <i class="fa fa-check-square"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton
                                        ID="lbtnActivar"
                                        ToolTip="Activar"
                                        Font-Size="18"
                                        CommandName="activar"
                                        CommandArgument="<%#Container.DataItemIndex%>"
                                        runat="server">
                                        <i class="fa fa-square-o"></i>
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
            </div>
            <div class="row" style="margin-top: 20px;">
                <div class="col-md-12">
                    <div class="modal fade in" id="modal-tags">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h4 class="modal-title" id="myModalLabel" style="color: white;">AGREGAR Tarjetas
                                    </h4>
                                </div>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-md-12">
                                            <div class="form-group">
                                                <label>Descripcion</label>
                                                <asp:TextBox ID="txtTarjeta"
                                                    Style="text-transform: uppercase;"
                                                    placeholder="Ingrese Tarjeta "
                                                    CssClass="form-control" runat="server" required=""></asp:TextBox>
                                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                                            Text="*" ForeColor="Red" Display="Dynamic"
                                                            ErrorMessage="Ingrese Tarjeta" ControlToValidate="txtTarjeta">
                                                        </asp:RequiredFieldValidator>--%>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Activa</label>
                                                <asp:CheckBox ID="chkActiva" CssClass="form-control" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label>Tipo</label>
                                                <asp:DropDownList ID="ddListTipoMov" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                    <asp:ListItem Value="1">Efectivo</asp:ListItem>
                                                    <asp:ListItem Value="2">T.Debito</asp:ListItem>
                                                    <asp:ListItem Value="3">T.Credito</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                                    Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                    ErrorMessage="Seleccione Tipo de Cobro" ControlToValidate="ddListTipoMov">
                                                </asp:RequiredFieldValidator>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-default pull-left" data-dismiss="modal">Cancelar</button>
                                    <button type="button" runat="server" id="btnAceptar" data-dismiss="modal"
                                        onserverclick="btnAceptar_ServerClick" class="btn btn-primary">
                                        Aceptar</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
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
                $('#' + '<%=gvMedios.ClientID %>').DataTable(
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
                        //buttons: ['excel', 'print'],
                        "order": [[0, "asc"]]
                    }

                );

                //$('#modalAdd').on('shown.bs.modal', function () {
                //    $('input:visible:enabled:first', this).focus();
                //});
            });
            // Code that uses other library's $ can follow here.
    </script>
    <script>
        function abreModal(tarjeta, activa, id_tipo, id) {
            $("#ContentPlaceHolder1_txtTarjeta").val(tarjeta);
            if (activa == 'True')
                $("#ContentPlaceHolder1_chkActiva").prop("checked", true);
            else
                $("#ContentPlaceHolder1_chkActiva").prop("checked", false);
            $("#ContentPlaceHolder1_ddListTipoMov").val(id_tipo);
            $("#ContentPlaceHolder1_hID").val(id);
            $("#modal-tags").modal();
            $("#ContentPlaceHolder1_txtTarjeta").focus();
        }
    </script>
</asp:Content>
