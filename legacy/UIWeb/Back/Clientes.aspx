<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="UIWeb.Back.Clientes" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.6.1/css/buttons.dataTables.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="uPanelCliente" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hID" runat="server" />
            <!-- Content Header (Page header) -->
            <section class="content-header">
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
                    <div class="col-xs-12">
                        <div class="btn-group pull-right">
                            <asp:LinkButton ID="lbtnNuevo" CssClass="btn btn-default"
                                runat="server" OnClick="lbtnNuevo_Click">
                                <i class="fa fa-plus"></i> Nuevo
                            </asp:LinkButton>
                            <ajaxToolkit:ModalPopupExtender runat="server"
                                DynamicServicePath=""
                                BackgroundCssClass="modalBackground"
                                PopupControlID="modalCliente"
                                BehaviorID="lbtnNuevo_ModalPopupExtender"
                                TargetControlID="lbtnNuevo"
                                ID="lbtnNuevo_ModalPopupExtender">
                            </ajaxToolkit:ModalPopupExtender>
                        </div>
                    </div>
                </div>


            </section>
            <!-- Main content -->
            <section class="content">

                <div id="resultados_ajax"></div>
                <div class="outer_div">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                                <div class="box-header with-border">
                                    <h3 class="box-title">Listado de Clientes</h3>
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <asp:GridView ID="gvClientes"
                                        CssClass="table"
                                        runat="server"
                                        OnRowDataBound="gvClientes_RowDataBound"
                                        OnRowCommand="gvClientes_RowCommand"
                                        CellPadding="4"
                                        AutoGenerateColumns="false"
                                        ForeColor="#333333"
                                        GridLines="None">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="Cliente">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-user"></i>&nbsp;<%# Eval("apellido") %> , <%# Eval("nombre") %></p>
                                                    <p>
                                                        <i class="fa fa-address-card"></i>&nbsp;<span><asp:Literal
                                                            ID="txtCondIva" runat="server"></asp:Literal></span>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Direcci&#243;n">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-address-book"></i>&nbsp;<%# Eval("calle") %> <%# Eval("nro") %> Bº <%# Eval("barrio") %></p>
                                                    <p>
                                                        &nbsp;<%# Eval("localidad") %> - <span>
                                                            <asp:Literal
                                                                ID="txtProvincia" runat="server"></asp:Literal></span>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Contacto">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-phone"></i>&nbsp;<%# Eval("celular") %></p>
                                                    <p><i class="fa fa-envelope"></i>&nbsp;<%# Eval("mail") %></p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
<%--                                                    <div class="btn-group pull-right">
                                                        <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown" aria-expanded="false">Acciones <span class="fa fa-caret-down"></span></button>
                                                        <ul class="dropdown-menu">
                                                            <li>--%>
                                                                <asp:LinkButton
                                                                    ID="lbtnEditar"
                                                                    Font-Size="18"
                                                                    ToolTip="Editar"
                                                                    CommandName="editar"
                                                                    CommandArgument='<%# Eval("id") %>'
                                                                    runat="server">
                                                                    <i class="fa fa-edit"></i>
                                                                </asp:LinkButton>
                                                         <%--   </li>
                                                            <li>--%>
                                                    &nbsp;
                                                                <asp:LinkButton
                                                                    ID="lbtnDesactivar"
                                                                    Font-Size="18"
                                                                    ToolTip="Desactivar"
                                                                    CommandName="desactivar"
                                                                    CommandArgument='<%# Eval("id") %>'
                                                                    runat="server">
                                                                    <i class="fa fa-eye"></i>
                                                                </asp:LinkButton>
                                                                <asp:LinkButton
                                                                    ID="lbtnActivar"
                                                                    ToolTip="Activar"
                                                                    Font-Size="18"
                                                                    CommandName="activar"
                                                                    CommandArgument='<%# Eval("id") %>'
                                                                    runat="server">
                                                                    <i class="fa fa-eye-slash"></i>
                                                                </asp:LinkButton>
<%--                                                            </li>
                                                        </ul>
                                                    </div>--%>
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
                                <!-- /.box-body -->
                                <div class="box-footer clearfix">
                                </div>
                            </div>
                            <!-- /.box -->
                        </div>
                        <!-- /.col -->
                    </div>
                    <!-- /.row -->


                </div>
                <!-- Datos ajax Final -->
            </section>

            <div class="modal-dialog" id="modalCliente" runat="server">

                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button"
                            runat="server"
                            id="btnCloseModal"
                            onserverclick="btnCloseModal_ServerClick"
                            class="close" data-dismiss="modal"
                            aria-label="Close">
                            <span aria-hidden="true">×</span></button>
                        <h4 class="modal-title">Nuevo Cliente</h4>
                    </div>
                    <div class="modal-body">


                        <div class="nav-tabs-custom">
                            <ul class="nav nav-tabs">
                                <li class="active"><a href="#activity" data-toggle="tab">Datos Personales</a></li>
                                <li><a href="#timeline" data-toggle="tab">Contacto</a></li>
                                <li><a href="#settings" data-toggle="tab">Dirección</a></li>
                            </ul>
                            <div class="tab-content">
                                <div class="active tab-pane" id="activity" style="min-height: 320px;">
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label>Apellido</label>
                                            <asp:TextBox ID="txtApellido" CssClass="form-control"
                                                placeholder="Ingrese el Nombre del Cliente" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv1" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Apellido" ControlToValidate="txtApellido">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Nombre</label>
                                            <asp:TextBox ID="txtNombre" CssClass="form-control"
                                                placeholder="Ingrese el Apellido del Cliente" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv2" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Nombre" ControlToValidate="txtNombre">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label>Sexo</label>
                                            <asp:DropDownList ID="DDLSexo" CssClass="form-control" runat="server">
                                                <asp:ListItem Value="M" Text="Masculino"></asp:ListItem>
                                                <asp:ListItem Value="F" Text="Femenino"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Fecha de Nacimiento</label>
                                            <asp:TextBox ID="txtFecNac" CssClass="form-control" runat="server"></asp:TextBox>
                                            <ajaxToolkit:CalendarExtender runat="server" BehaviorID="txtFecNac_CalendarExtender"
                                                TargetControlID="txtFecNac" ID="txtFecNac_CalendarExtender"></ajaxToolkit:CalendarExtender>
                                            <asp:RequiredFieldValidator ID="rv4" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese la Fecha de Nacimiento" ControlToValidate="txtFecNac">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label>CUIT</label>
                                            <asp:TextBox ID="txtCUIT" CssClass="form-control"
                                                placeholder="Ingrese el CUIT del Cliente" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv3" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el CUIT" ControlToValidate="txtCUIT">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Condicion IVA</label>
                                            <asp:DropDownList ID="DDLIva" CssClass="form-control" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <!-- /.tab-pane -->
                                <div class="tab-pane" id="timeline" style="min-height: 260px;">
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Teléfono</label>
                                            <asp:TextBox ID="txtTelefono" CssClass="form-control"
                                                placeholder="Ingrese el Telefono del Cliente" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Celular</label>
                                            <asp:TextBox ID="txtCel" CssClass="form-control"
                                                placeholder="Ingrese el celular del Cliente" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv5" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Celular" ControlToValidate="txtCel">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Mail</label>
                                            <asp:TextBox ID="txtMail" CssClass="form-control"
                                                placeholder="Ingrese el mail del Cliente" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv6" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Mail" ControlToValidate="txtMail">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <!-- /.tab-pane -->

                                <div class="tab-pane" id="settings" style="min-height: 320px;">
                                    <div class="row">
                                        <asp:UpdatePanel ID="uPanelModal" UpdateMode="Conditional" runat="server">
                                            <ContentTemplate>
                                                <div class="form-group col-md-6">
                                                    <label>Pais</label>
                                                    <asp:DropDownList ID="DDLPais"
                                                        AutoPostBack="true"
                                                        OnSelectedIndexChanged="DDLPais_SelectedIndexChanged"
                                                        CssClass="form-control" runat="server">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="form-group col-md-6">
                                                    <label>Provincia</label>
                                                    <asp:DropDownList ID="DDLProvincia"
                                                        CssClass="form-control" runat="server">
                                                    </asp:DropDownList>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label>Localidad</label>
                                            <asp:TextBox ID="txtLocalidad" CssClass="form-control"
                                                placeholder="Ingrese la Localidad del Cliente" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Barrio</label>
                                            <asp:TextBox ID="txtBarrio" CssClass="form-control"
                                                placeholder="Ingrese el Barrio del Cliente" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label>Calle</label>
                                            <asp:TextBox ID="txtCalle" CssClass="form-control"
                                                placeholder="Ingrese la Calle del Cliente" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Nro</label>
                                            <asp:TextBox ID="txtNro" CssClass="form-control"
                                                placeholder="Ingrese el Nro del Cliente" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Código Postal</label>
                                            <asp:TextBox ID="txtCP" CssClass="form-control"
                                                placeholder="Ingrese el Codigo Postal del Cliente" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <!-- /.tab-pane -->
                            </div>
                            <!-- /.tab-content -->
                        </div>
                        <!-- /.nav-tabs-custom -->


                    </div>
                    <div class="modal-footer">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="cliente" />
                        <asp:Button ID="btnCancelarModal" runat="server"
                            CssClass="btn btn-default" Text="Cancelar"
                            OnClick="btnCloseModal_ServerClick" />
                        <asp:Button ID="btnCrearCliente" runat="server"
                            ValidationGroup="cliente"
                            CssClass="btn btn-primary" Text="Aceptar"
                            OnClick="btnCrearCliente_Click" />

                    </div>

                </div>

            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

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
            $('#' + '<%=gvClientes.ClientID %>').DataTable(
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
