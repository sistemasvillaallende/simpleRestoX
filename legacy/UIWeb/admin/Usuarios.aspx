<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Admin.Master" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="UIWeb.admin.Usuarios" %>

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
                    <div class="btn-group pull-right">
                        <asp:LinkButton ID="lbtnNuevo" CssClass="btn btn-primary"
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
                        <asp:LinkButton ID="btnSalir" CssClass="btn btn-success"
                            runat="server" OnClick="btnSalir_Click">
                                <i class="fa fa-sign-out"></i> Salir
                        </asp:LinkButton>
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
                                    <h3 class="box-title">Listado de Usuarios</h3>
                                    <h4 id="lblEmpresa" runat="server"></h4>
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <asp:GridView ID="gvUsuarios"
                                        CssClass="table"
                                        runat="server"
                                        OnRowDataBound="gvUsuarios_RowDataBound"
                                        OnRowCommand="gvUsuarios_RowCommand"
                                        CellPadding="4"
                                        AutoGenerateColumns="false"
                                        ForeColor="#333333"
                                        GridLines="None"
                                        DataKeyNames="id">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="Usuario">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-user"></i>&nbsp;<%# Eval("apellido") %>, <%# Eval("nombre") %></p>
                                                    <%--<p>
                                                        <i class="fa fa-address-card"></i>&nbsp;<span><asp:Literal
                                                            ID="txtCondIva" runat="server"></asp:Literal></span>
                                                    </p>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Direcci&#243;n">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-address-book"></i>&nbsp;<%# Eval("domicilio") %></p>
                                                    <p>
                                                        &nbsp;<%# Eval("domicilio") %>- <span>
                                                            <asp:Literal
                                                                ID="txtDomicilio" runat="server"></asp:Literal></span>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Contacto">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-phone"></i>&nbsp;<%# Eval("cel") %></p>
                                                    <p><i class="fa fa-envelope"></i>&nbsp;<%# Eval("mail") %></p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="ROL">
                                                <ItemTemplate>
                                                    <p><i class="fa fa-male"></i>&nbsp;<%# Eval("DES_ROL") %></p>
                                                    <p><i class="fa fa-check-square"></i>&nbsp;<%# Eval("ESTADO") %></p>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%-- <div class="btn-group pull-right">
                                                        <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown" aria-expanded="false">Acciones <span class="fa fa-caret-down"></span></button>
                                                        <ul class="dropdown-menu">
                                                            <li>--%>
                                                    <asp:LinkButton
                                                        ID="lbtnEditar"
                                                        Font-Size="18"
                                                        ToolTip="Editar"
                                                        CommandName="editar"
                                                        CommandArgument="<%# Container.DataItemIndex %>"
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
                                                        CommandArgument="<%# Container.DataItemIndex %>"
                                                        runat="server">
                                                        <i class="fa fa-eye"></i>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton
                                                        ID="lbtnActivar"
                                                        ToolTip="Activar"
                                                        Font-Size="18"
                                                        CommandName="activar"
                                                        CommandArgument="<%# Container.DataItemIndex %>"
                                                        runat="server">
                                                        <i class="fa fa-eye-slash"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton
                                                        ID="lbtnCambiaPass"
                                                        ToolTip="Cambiar Password"
                                                        Font-Size="18"
                                                        CommandName="cambiarpass"
                                                        CommandArgument="<%# Container.DataItemIndex %>"
                                                        runat="server">
                                                        <i class="fa fa-key"></i>
                                                    </asp:LinkButton>
                                                    <%--</li>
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
                        <h4 class="modal-title">Nuevo Usuario</h4>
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
                                                placeholder="Ingrese el Nombre Usuario" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv1" runat="server" ValidationGroup="usuario"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Apellido" ControlToValidate="txtApellido">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Nombre</label>
                                            <asp:TextBox ID="txtNombre" CssClass="form-control"
                                                placeholder="Ingrese el Apellido Usuario" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv2" runat="server" ValidationGroup="usuario"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Nombre" ControlToValidate="txtNombre">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-lg-6">
                                            <label>ROL</label>
                                            <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                                                <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="usuario"
                                                Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                ErrorMessage="Seleccione ROL" ControlToValidate="ddlRol">
                                            </asp:RequiredFieldValidator>
                                        </div>

                                        <div class="form-group col-lg-6">
                                            <label>Mail</label>
                                            <asp:TextBox ID="txtMail" CssClass="form-control"
                                                placeholder="Ingrese el mail del Usuario"
                                                TextMode="Email"
                                                runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv6" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Mail" ControlToValidate="txtMail">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-lg-6">
                                            <label>PASSWORD</label>
                                            <asp:TextBox ID="txtPass" CssClass="form-control" placeholder="Ingrese Password" runat="server" TextMode="Password"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="usuario"
                                                Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                ErrorMessage="Ingrese Password" ControlToValidate="txtPass">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <!-- /.tab-pane -->
                                <div class="tab-pane" id="timeline" style="min-height: 260px;">
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Celular</label>
                                            <asp:TextBox ID="txtCel" CssClass="form-control"
                                                placeholder="Ingrese el celular del Usuario" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv5" runat="server" ValidationGroup="cliente"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese el Celular" ControlToValidate="txtCel">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                        </div>
                                    </div>
                                </div>
                                <!-- /.tab-pane -->

                                <div class="tab-pane" id="settings" style="min-height: 320px;">
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Domicilio</label>
                                            <asp:TextBox ID="txtDomicilio" CssClass="form-control"
                                                placeholder="Ingrese el Domicilio" runat="server"></asp:TextBox>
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
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="usuario" />
                        <asp:Button ID="btnCancelarModal" runat="server"
                            CssClass="btn btn-default" Text="Cancelar"
                            OnClick="btnCancelarModal_Click" />
                        <asp:Button ID="btnCrearCliente" runat="server"
                            ValidationGroup="usuario"
                            CssClass="btn btn-primary" Text="Aceptar"
                            OnClick="btnCrearCliente_Click" />
                    </div>
                </div>
            </div>


            <asp:Button ID="Button1" runat="server" Text="Button" Style="visibility: hidden;" />
            <ajaxToolkit:ModalPopupExtender runat="server"
                BackgroundCssClass="modalBackground"
                PopupControlID="modalPassword"
                BehaviorID="lbtnCambiaPass"
                TargetControlID="Button1"
                ID="lbtnCambiaPass">
            </ajaxToolkit:ModalPopupExtender>
            <div class="modal-dialog" id="modalPassword" runat="server" style="background-color: white; padding: 20px;">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button"
                            runat="server"
                            id="Button2"
                            onserverclick="btnCloseModal_ServerClick"
                            class="close" data-dismiss="modal"
                            aria-label="Close">
                            <span aria-hidden="true">×</span></button>
                        <h4 class="modal-title">
                            <asp:Label ID="lblTituloFormModal" runat="server" Text="Label"></asp:Label>
                        </h4>
                    </div>
                    <div class="modal-body">
                        <div class="login-box" style="margin: 3% auto;">
                            <%--<asp:HiddenField ID="hEstado" runat="server" />--%>
                            <!-- /.login-logo -->
                            <div class="login-box-body">
                                <div class="login-logo">
                                    <%--<img src="../App_Themes/IMG/LogoChicoTransparente.png" style="width: 30%;" />--%>
                                </div>
                                <%--<h3 style="text-align:center; color:white;">Recuperacion de contraseña</h3>--%>

                                <div id="divLogIn" runat="server">
                                    <p class="login-box-msg" style="color: white; text-align: left; font-size: 18px; padding-left: 0;">
                                    </p>
                                    <div class="form-group has-feedback">
                                        <asp:TextBox ID="tbPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nueva Password">
                                        </asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Ingrese su nueva contraseña" ForeColor="red"
                                            ControlToValidate="tbPassword" ValidationGroup="cambiopass">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                    <div class="form-group has-feedback">
                                        <asp:TextBox ID="ConfirmPass" runat="server" CssClass="form-control" TextMode="Password" placeholder="Repita Password">
                                        </asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Repita su nueva contraseña"
                                            ForeColor="red" Display="Dynamic" ControlToValidate="ConfirmPass" ValidationGroup="cambiopass">
                                        </asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ForeColor="red" ControlToValidate="tbPassword"
                                            ControlToCompare="ConfirmPass" ValidationGroup="cambiopass" Display="Dynamic"
                                            ErrorMessage="Las contraseñas ingresadas no coinciden">
                                        </asp:CompareValidator>
                                    </div>

                                    <div class="row">
                                    </div>
                                </div>
                            </div>
                            <!-- /.login-box-body -->
                        </div>
                    </div>
                    <div class="modal-footer">
                        <!-- /.col -->
                        <asp:ValidationSummary ID="ValidationSummary3" runat="server" ForeColor="Red" ValidationGroup="cambiopass" />
                        <div class="col-xs-12" style="text-align: right;">
                            <asp:Button ID="cmdClose" runat="server"
                                CssClass="btn btn-warning" Text="Cancelar" data-dismiss="modal"
                                Style="font-size: 1.5rem;"
                                OnClick="cmdClose_Click" />
                            <asp:Button ID="cmdConfirmaPassword" runat="server"
                                ValidationGroup="cambiopass"
                                CssClass="btn btn-primary" Text="Aceptar"
                                Style="font-size: 1.5rem;"
                                OnClick="cmdConfirmaPassword_Click" />
                        </div>
                        <!-- /.col -->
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
            $('#' + '<%=gvUsuarios.ClientID %>').DataTable(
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
