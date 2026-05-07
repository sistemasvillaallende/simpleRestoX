<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Medios_de_pago.aspx.cs" Inherits="UIWeb.Back.Medios_de_pago" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="uPanelCliente" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hID" runat="server" />
            <!-- Content Header (Page header) -->
            <div class="container">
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
                        <div class="col-xs-6">
                            <div class="input-group">
                                <input type="text" class="form-control" placeholder="Buscar por nombre"
                                    id="q" onkeyup="load(1);">
                                <span class="input-group-btn">
                                    <button class="btn btn-default" type="button" onclick="load(1);"><i class="fa fa-search"></i></button>
                                </span>
                            </div>
                            <!-- /input-group -->
                        </div>
                        <div class="col-xs-6">
                            <div class="col-md-12">
                                <div style="text-align: right">
                                    <button class="btn btn-primary" type="submit" onclick="alert('chupame pingo pame');">
                                        <span class="fa fa-plus-square" style="font-size: 20px;"></span>&nbsp;Agregar Medios de Pagos
                                    </a></button>
                                    <%--<a href="#" id="btnAbreModal" class="btn btn-primary" onclick="abreModal('','','','');">
                                        <span class="fa fa-plus-square" style="font-size: 20px;"></span>&nbsp;Agregar Medios de Pagos
                                    </a>--%>
                                    <a id="btnSalir"
                                        runat="server"
                                        href="Index.aspx"
                                        class="btn btn-success ">
                                        <span style="font-weight: 800;" class="fa fa-close">&nbsp;Salir
                                        </span></a>
                                </div>
                            </div>
                            <%--<div class="btn-group pull-right">
                                <asp:LinkButton ID="lbtnNuevo" CssClass="btn btn-default"
                                    runat="server" OnClick="lbtnNuevo_Click">
                                <i class="fa fa-plus"></i> Nuevo Medio de Pago
                                </asp:LinkButton>
                                <ajaxToolkit:ModalPopupExtender runat="server"
                                    DynamicServicePath=""
                                    BackgroundCssClass="modalBackground"
                                    PopupControlID="modalCliente"
                                    BehaviorID="lbtnNuevo_ModalPopupExtender"
                                    TargetControlID="lbtnNuevo"
                                    ID="lbtnNuevo_ModalPopupExtender">
                                </ajaxToolkit:ModalPopupExtender>--%>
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
                                        <h3 class="box-title">Gestion Medios de Pago</h3>
                                    </div>
                                    <!-- /.box-header -->
                                    <div class="box-body">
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
                                                <asp:TemplateField>
                                                    <ItemTemplate>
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

                <%--<div class="modal-dialog" id="modalCliente" runat="server">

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
                                                <asp:RequiredFieldValidator ID="rvUsuario" runat="server" ValidationGroup="usuario"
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
                                                <label>USUARIO</label>
                                                <asp:TextBox ID="txtUsuario" CssClass="form-control"
                                                    placeholder="Ingrese Nombre Usuario" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="usuario"
                                                    Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                    ErrorMessage="Seleccione ROL" ControlToValidate="txtUsuario">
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
                                                <label>Mail</label>
                                                <asp:TextBox ID="txtMail" CssClass="form-control"
                                                    placeholder="Ingrese el mail del Usuario" runat="server"></asp:TextBox>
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
                </div>--%>

                <%--<div class="row" style="margin-top: 20px;">
                    <div class="col-md-12">
                        <div class="modal fade in" id="modal-tags">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <h4 class="modal-title" id="myModalLabel" style="color: white;">AGREGAR Medios de Pagos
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
                                                        CssClass="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rv1" runat="server"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese Tarjeta" ControlToValidate="txtTarjeta">
                                                    </asp:RequiredFieldValidator>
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
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server"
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
            </div>--%>

                <%--<asp:Button ID="Button1" runat="server" Text="Button" Style="visibility: hidden;" />--%>
                <%--<ajaxToolkit:ModalPopupExtender runat="server"
                    BackgroundCssClass="modalBackground"
                    PopupControlID="modalMediodepago"
                    BehaviorID="lbtnMediodepago"
                    TargetControlID="Button1"
                    ID="lbtnMediodepago">
                </ajaxToolkit:ModalPopupExtender>
                <div class="modal-dialog" id="modalMediodepago" runat="server" style="background-color: white; padding: 20px;">
                    <div class="modal-content">
                        <div class="modal-header">
                            <button type="button"
                                runat="server"
                                id="btnCloseModal"
                                onserverclick="btnCloseModal_ServerClick"
                                class="close" data-dismiss="modal"
                                aria-label="Close">
                                <span aria-hidden="true">×</span></button>
                            <h4 class="modal-title">
                                <asp:Label ID="lblTituloFormModal" runat="server" Text="Label"></asp:Label>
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
                                            CssClass="form-control" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rv1" runat="server"
                                            Text="*" ForeColor="Red" Display="Dynamic"
                                            ErrorMessage="Ingrese Tarjeta" ControlToValidate="txtTarjeta">
                                        </asp:RequiredFieldValidator>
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
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator" runat="server"
                                            Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                            ErrorMessage="Seleccione Tipo de Cobro" ControlToValidate="ddListTipoMov">
                                        </asp:RequiredFieldValidator>
                                    </div>
                                </div>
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
                </div>--%>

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
                                                        CssClass="form-control" runat="server"></asp:TextBox>
                                                    <%--<asp:RequiredFieldValidator ID="rv1" runat="server"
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

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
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

    <!-- /.content -->
</asp:Content>
