<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="caja.aspx.cs"
    Inherits="UIWeb.Back.caja" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .gridview {
            background-color: #fff;
            height: 60px;
            padding: 2px;
            margin: 4% auto;
        }

            .gridview a {
                margin: 5px;
                border-radius: 50%;
                background-color: #444;
                padding: 5px 10px 5px 10px;
                color: #fff !important;
                text-decoration: none;
                -o-box-shadow: 1px 1px 1px #111;
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
            }

                .gridview a:hover {
                    background-color: #1e8d12;
                    color: #fff;
                }

            .gridview span {
                background-color: #ae2676;
                color: #fff;
                /*-o-box-shadow: 1px 1px 1px #111;*/
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
                border-radius: 50%;
                padding: 5px 10px 5px 10px;
            }
    </style>
    <link href="../App_Themes/stacktable.css?v=1.0" rel="stylesheet" />
    <style>
        .headerDerecha {
            text-align: right;
        }

        .checkbox .btn, .checkbox-inline .btn {
            padding-left: 3em;
            min-width: 8em;
        }

        .checkbox label, .checkbox-inline label {
            text-align: left;
            padding-left: 0.5em;
        }

        .checkbox input[type="checkbox"] {
            float: none;
            margin-left: -80px;
        }

        td {
            display: table-cell;
            vertical-align: middle !important;
        }

        @media (max-width: 800px) {
            .ocultar {
                display: none;
            }

            .HiddenCol {
                display: none;
            }
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <%--<div class="container">--%>
    <div class="row">
        <div class="col-md-12">
            <div class="row">
                <div class="col-md-12">
                    <asp:UpdatePanel ID="PanelInfomacion" runat="server" UpdateMode="Conditional">
                        <%--<Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnConfirmarPlanilla" />
                        </Triggers>--%>
                        <ContentTemplate>
                            <div class="alert alert-warning alert-dismissible" role="alert" id="divConfirma"
                                runat="server" visible="false">
                                <button type="button" class="close" data-dismiss="alert" aria-label="Close"
                                    onclick="__doPostBack('<%=PanelInfomacion.ClientID%>', 'Confirma');">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                                <strong>Aviso Importante!</strong> <span id="msjConfirmar" runat="server"></span>
                            </div>
                            <div class="alert alert-warning alert-dismissible" role="alert" id="divError"
                                runat="server" visible="false">
                                <button type="button" class="close" data-dismiss="alert" aria-label="Close"
                                    onclick="__doPostBack('<%=PanelInfomacion.ClientID%>', 'Alerta');">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                                <strong>Error!</strong> <span id="txtError" runat="server"></span>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <!-- Bootstrap Pop-up Box -->
                    <div class="modal fade" id="myModalMessage" tabindex="-1" role="dialog" data-backdrop="static" data-keyboard="false" aria-labelledby="myModalLabel">
                        <div class="modal-dialog" role="document">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <button type="button" id="btnModelX" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">×</span></button>
                                    <h4 class="modal-title" id="myModalMessageTitle">Aviso Importante!</h4>
                                </div>
                                <div class="modal-body" id="myModalMessageContent">
                                    <h4>
                                        <strong>
                                            <asp:Label ID="lblPregunta" runat="server" Text="Mensaje Pregunta">
                                            </asp:Label>
                                        </strong></h4>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" id="btnModalYes" runat="server" onserverclick="btnModalYes_ServerClick" class="btn btn-primary" data-dismiss="modal">Si</button>
                                    <button type="button" id="btnModalClose" class="btn btn-default" data-dismiss="modal">No</button>
                                </div>
                                <%--<div class="modal-footer">
                                    <button type="button" class="btn btn-primary" data-dismiss="modal">Close</button>
                                </div>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="nav nav-pills">
                        <div class="tab-pane active" id="tab_arqueo_caja">
                            <div class="box">
                                <!-- /.box-header -->
                                <br />
                                <%--<asp:UpdatePanel ID="UpdatePanelPlanilla" UpdateMode="Conditional" runat="server">
                                    <ContentTemplate>--%>
                                <!-- Content Header (Page header) -->
                                <section class="content-header">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="input-group">
                                                <h3 class="box-title">Planillas de Caja</h3>
                                            </div>
                                            <!-- /input-group -->
                                        </div>
                                        <div class="col-md-2">
                                            <div class="col-md-12">
                                                &nbsp
                                            </div>
                                        </div>
                                        <div class="col-md-4" style="text-align: right;">
                                            <asp:LinkButton ID="lbtnNuevo" CssClass="btn btn-default"
                                                runat="server"
                                                OnClientClick="this.disabled=true;this.value = 'Espere un Momento...'"
                                                UseSubmitBehavior="false"
                                                OnClick="lbtnNuevo_Click">
                                                                <i class="fa fa-plus"></i> Nueva Planilla
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lbtnSalir" CssClass="btn btn-default"
                                                runat="server" OnClick="lbtnSalir_Click">
                                                                <i class="fa fa-sign-out"></i> Salir
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </section>
                                <!-- Main content -->
                                <%--<section class="content">--%>
                                <%--<div id="resultados_ajax"></div>--%>
                                <%--<div class="outer_div">--%>
                                <div class="modal-footer" style="margin-top: 1px; overflow: scroll;">
                                    <%--<div class="col-md-12">--%>
                                    <div class="auto-style1">
                                        <div class="box-header with-border">
                                            <%--<h3 class="box-title">Arqueos de Caja</h3>--%>
                                        </div>
                                        <!-- /.box-header -->
                                        <div class="box-body">
                                            <asp:GridView ID="gvPlanilla"
                                                CssClass="table"
                                                runat="server"
                                                OnRowDataBound="gvPlanilla_RowDataBound"
                                                OnRowCommand="gvPlanilla_RowCommand"
                                                OnPageIndexChanging="gvPlanilla_PageIndexChanging"
                                                CellPadding="4"
                                                AutoGenerateColumns="False"
                                                ForeColor="#333333"
                                                GridLines="None" DataKeyNames="id_planilla"
                                                AllowPaging="True"
                                                PageSize="8" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None">
                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <HeaderTemplate>
                                                            <label>Nro</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p>
                                                                <asp:Label ID="lblNro" runat="server" Text=""></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">Caja</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblCaja" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">F.Planilla </label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblFecPlanilla" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">H.Apertura</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblHsApertura" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">F.Cierre</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblFecCierre" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">H.Cierre</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblHsCierre" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">Turno</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblTurno" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">Usuario</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblUsuario" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha" HeaderStyle-Wrap="False">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">Monto Fijo</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p>
                                                                <asp:Label ID="lblMonto_fijo" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label>Ingreso</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p>
                                                                <asp:Label ID="lbIngreso" runat="server" Text=""></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label>Egreso</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p>
                                                                <asp:Label ID="lblEgreso" runat="server" Text=""></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">Efectivo</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblEfectivo" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <%--<asp:TemplateField HeaderStyle-CssClass="headerDerecha" HeaderText="Banco">
                                                            <ItemTemplate>
                                                                <p>
                                                                    <asp:Label ID="lblBanco" runat="server" Text=""></asp:Label>
                                                                </p>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                        </asp:TemplateField>--%>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">T.Debito</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblDebito" runat="server" Text=""></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">T.Credito</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:Label ID="lblCredito" runat="server" Text=""></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label>Total</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p>
                                                                <asp:Label ID="lblImporte" runat="server" Text="" Font-Bold="True"></asp:Label>
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderStyle-CssClass="headerDerecha">
                                                        <HeaderTemplate>
                                                            <label class="ocultar">Ok</label>
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <p class="ocultar">
                                                                <asp:CheckBox ID="chkConciliada" runat="server" />
                                                            </p>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <div class="btn-group pull-right">
                                                                <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown"
                                                                    aria-expanded="false">
                                                                    <span class="fa fa-bars"></span>
                                                                </button>
                                                                <ul class="dropdown-menu">
                                                                    <li>
                                                                        <asp:LinkButton
                                                                            ID="linkPlanilla"
                                                                            CommandName="planilla"
                                                                            CommandArgument="<%# Container.DataItemIndex %>"
                                                                            runat="server">
                                                                                        <i class="fa fa-money-bill"></i>Ver Planilla Caja
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton
                                                                            ID="btnVer"
                                                                            CommandName="ver"
                                                                            CommandArgument="<%# Container.DataItemIndex %>"
                                                                            runat="server">
                                                                                        <i class="fa fa-list-alt"></i>Ver Detalle
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton
                                                                            ID="btnComanda"
                                                                            CommandName="comanda"
                                                                            CommandArgument="<%# Container.DataItemIndex %>"
                                                                            runat="server">
                                                                                    <i class="fa fa-navicon"></i>Ver Comandas
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton
                                                                            ID="lbtnCerrar"
                                                                            CommandName="cerrar"
                                                                            CommandArgument="<%# Container.DataItemIndex %>"
                                                                            OnClientClick='return confirm("Esta Seguro de Cerrar Caja...");'
                                                                            runat="server">
                                                                                          <i class="fa fa-lock"></i>Cerrar Caja (Turno)
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <li>
                                                                        <asp:LinkButton
                                                                            ID="lbtnEliminar"
                                                                            CommandName="eliminar"
                                                                            CommandArgument="<%# Container.DataItemIndex %>"
                                                                            OnClientClick='return confirm("Esta por Eliminar la Planilla de Caja...");'
                                                                            runat="server">
                                                                                           <i class="fa fa-unlock-alt"></i>Eliminar Caja
                                                                        </asp:LinkButton>
                                                                    </li>
                                                                    <%-- <li>
                                                                                <asp:LinkButton
                                                                                    ID="lbtnEgresos"
                                                                                    CommandName="egreso"
                                                                                    CommandArgument="<%# Container.DataItemIndex %>"
                                                                                    runat="server">
                                                                                        <i class="fa fa-minus"></i>Egresos
                                                                                </asp:LinkButton>
                                                                            </li>--%>
                                                                </ul>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                                <EditRowStyle BackColor="#999999"></EditRowStyle>
                                                <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
                                                <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" HorizontalAlign="Right"></HeaderStyle>
                                                <%--<PagerStyle HorizontalAlign="left" BackColor="#284775" ForeColor="White"></PagerStyle>--%>
                                                <PagerStyle CssClass="gridview"></PagerStyle>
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
                                    <%--</div>--%>
                                    <!-- /.col -->
                                </div>
                                <asp:HiddenField ID="hID" runat="server" />
                                <asp:HiddenField ID="hID_PLANILLA" runat="server" />
                                <asp:Button ID="Button1" runat="server" Text="Button" Style="visibility: hidden;" />
                                <ajaxToolkit:ModalPopupExtender runat="server"
                                    DynamicServicePath=""
                                    BackgroundCssClass="modalBackground"
                                    PopupControlID="modalTipo_mov"
                                    BehaviorID="lbtnNuevo_ModalPopupExtender"
                                    TargetControlID="Button1"
                                    ID="lbtnNuevo_ModalPopupExtender">
                                </ajaxToolkit:ModalPopupExtender>
                                <div class="modal-dialog" id="modalTipo_mov" runat="server">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <button type="button"
                                                runat="server"
                                                id="btnCloseModal"
                                                onserverclick="btnCloseModal_ServerClick"
                                                class="close" data-dismiss="modal"
                                                aria-label="Close">
                                                <span aria-hidden="true">×</span></button>
                                            <h4 class="modal-title">Planilla de Caja</h4>
                                        </div>
                                        <div class="modal-body">
                                            <div class="nav-tabs-custom">
                                                <ul class="nav n    av-tabs">
                                                    <li class="active" style="left: 0px; top: 0px"><a href="#activity" data-toggle="tab">Datos</a></li>
                                                </ul>
                                                <div class="tab-content">
                                                    <div class="active tab-pane" id="planillacaja" style="min-height: 320px;">
                                                        <div class="row">
                                                            <div class="form-group col-md-4">
                                                                <label>Nro Planilla</label>
                                                                <asp:TextBox ID="txtId_planilla" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ValidationGroup="arqueo"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Nro Planilla" ControlToValidate="txtId_planilla">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-4">
                                                                <label>Nº Caja</label>
                                                                <asp:TextBox ID="txtCaja" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ValidationGroup="arqueo"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Nº Caja" ControlToValidate="txtCaja">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-4">
                                                                <label>Fecha Planilla</label>
                                                                <asp:TextBox ID="txtFecha_planilla" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="arqueo"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Fecha" ControlToValidate="txtFecha_planilla">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <%--<div class="form-group col-md-12">
                                                            <label>Caja</label>
                                                            <asp:TextBox ID="txtNroCaja" CssClass="form-control" runat="server"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="planilla"
                                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                                ErrorMessage="Seleccione Caja" ControlToValidate="txtNroCaja">
                                                            </asp:RequiredFieldValidator>
                                                                    </div>--%>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-md-4">
                                                                <label>Turno</label>
                                                                <asp:DropDownList ID="ddlTurno" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                                                                    <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="arqueo"
                                                                    Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                                    ErrorMessage="Seleccione TURNO" ControlToValidate="ddlTurno">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-4">
                                                                <label>Hora Apertura (hh:mm)</label>
                                                                <asp:TextBox ID="txtHora_apertura" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="arqueo"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Hora Apertura" ControlToValidate="txtHora_apertura">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-4">
                                                                <label>Hora Cierre (hh:mm)</label>
                                                                <asp:TextBox ID="txtHora_cierre" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="planilla"
                                                                            Text="*" ForeColor="Red" Display="Dynamic"
                                                                            ErrorMessage="Ingrese Hora Cierre" ControlToValidate="txtHora_cierre">
                                                                        </asp:RequiredFieldValidator>--%>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-md-6">
                                                                <label>Monto Fijo</label>
                                                                <asp:TextBox ID="txtMonto_fijo" CssClass="form-control" runat="server" AutoCompleteType="None"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ValidationGroup="arqueo"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Monto Fijo" ControlToValidate="txtMonto_fijo">
                                                                </asp:RequiredFieldValidator>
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
                                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="planilla" />
                                            <asp:Button ID="btnCancelarPlanilla" runat="server"
                                                CssClass="btn btn-default" Text="Cancelar"
                                                OnClick="btnCancelarPlanilla_Click" />
                                            <asp:Button ID="btnConfirmarPlanilla" runat="server"
                                                ValidationGroup="arqueo"
                                                CssClass="btn btn-primary" Text="Aceptar"
                                                OnClick="btnConfirmarPlanilla_Click" />
                                        </div>
                                    </div>
                                </div>
                                <%-- /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// --%>
                                <asp:HiddenField ID="hID2" runat="server" />
                                <asp:HiddenField ID="hEstado_planilla" runat="server" />
                                <asp:Button ID="Button4" runat="server" Text="Button" Style="visibility: hidden;" />
                                <ajaxToolkit:ModalPopupExtender runat="server"
                                    BackgroundCssClass="modalBackground"
                                    PopupControlID="modalDatosCerrarCaja"
                                    BehaviorID=""
                                    TargetControlID="Button4"
                                    ID="lbtnmodalCerrarCaja">
                                </ajaxToolkit:ModalPopupExtender>
                                <div class="modal-dialog" id="modalDatosCerrarCaja" runat="server" style="background-color: white; padding: 20px;">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <button type="button"
                                                runat="server"
                                                id="btnCloseCerrarCaja"
                                                onserverclick="btnCloseCerrarCaja_ServerClick"
                                                class="close" data-dismiss="modal"
                                                aria-label="Close">
                                                <span aria-hidden="true">×</span></button>
                                            <h4 class="modal-title">
                                                <asp:Label ID="lblCierrePlanilla" runat="server" Text="Label"></asp:Label>
                                            </h4>
                                        </div>
                                        <div class="modal-body" id="activity_cerrarcaja" style="min-height: 320px;">
                                            <div class="row">
                                                <div class="form-group col-md-12">
                                                    <div class="alert alert-success alert-dismissible" runat="server" id="divMsjCerrarCaja"
                                                        visible="false" role="alert">
                                                        <%--   <button type="button" class="close" data-dismiss="alert" onclick="__doPostBack('<%=PanelInfomacion.ClientID%>', 'Alerta');">
                                                                    <span aria-hidden="true">×</span></button>
                                                                </button>--%>
                                                        <h4>Aviso!</h4>
                                                        <p id="msjTraspaso" runat="server">
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="nav-tabs-custom">
                                                <ul class="nav nav-tabs">
                                                    <li class="active" style="left: 0px; top: 0px"><a href="#activity" data-toggle="tab">Datos</a></li>
                                                </ul>
                                                <div class="tab-content">
                                                    <div class="active tab-pane" id="cerrarplanilla" style="min-height: 320px;">
                                                        <div class="row">
                                                            <div class="form-group col-md-6">
                                                                <label>Nro Planilla</label>
                                                                <asp:TextBox ID="txtId_planilla_1" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Nro Planilla" ControlToValidate="txtId_planilla_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-6">
                                                                <label>Caja</label>
                                                                <asp:TextBox ID="txtCaja_1" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Nº Caja" ControlToValidate="txtCaja_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-md-6">
                                                                <label>Fecha Planilla</label>
                                                                <asp:TextBox ID="txtFecha_planilla_1" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Fecha" ControlToValidate="txtFecha_planilla_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-6">
                                                                <label>Hora Apertura (Formato hh:mm)</label>
                                                                <asp:TextBox ID="txtHora_apertura_1" Enabled="true" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Hora Apertura" ControlToValidate="txtHora_apertura_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-md-6">
                                                                <label>Fecha Cierre</label>
                                                                <asp:TextBox ID="txtFecha_cierre_1" TextMode="Date"
                                                                    CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Fecha de Cierre" ControlToValidate="txtFecha_cierre_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-6">
                                                                <label>Hora Cierre <b>(Formato hh:mm)</b></label>
                                                                <asp:TextBox ID="txtHora_cierre_1" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Hora Cierre" ControlToValidate="txtHora_cierre_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-md-4">
                                                                <label>Turno</label>
                                                                <asp:DropDownList ID="ddlTurno_1" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                                                                    <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                                </asp:DropDownList>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                                                    ErrorMessage="Seleccione TURNO" ControlToValidate="ddlTurno_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                            <div class="form-group col-md-6">
                                                                <label>Monto Fijo</label>
                                                                <asp:TextBox ID="txtMonto_fijo_1" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Monto Fijo" ControlToValidate="txtMonto_fijo_1">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <%--<div class="row">
                                                            <div class="form-group col-md-12">
                                                                <label>Comentario Cierre Caja</label>
                                                                <asp:TextBox ID="txtComentario_cierre_caja" CssClass="form-control" runat="server"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ValidationGroup="cerrarplanilla"
                                                                    Text="*" ForeColor="Red" Display="Dynamic"
                                                                    ErrorMessage="Ingrese Comentario" ControlToValidate="txtComentario_cierre_caja">
                                                                </asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>--%>
                                                    </div>
                                                    <!-- /.tab-pane -->
                                                </div>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:ValidationSummary ID="ValidationSummary3" runat="server" ForeColor="Red"
                                                ValidationGroup="cerrarplanilla" />
                                            <asp:Button ID="btnCancelaCierreCaja" runat="server"
                                                CssClass="btn btn-default" Text="Cancelar"
                                                OnClick="btnCancelaCierreCaja_Click" />
                                            <asp:Button ID="btnAceptaCierreCaja" runat="server"
                                                ValidationGroup="cerrarplanilla"
                                                CssClass="btn btn-primary" Text="Aceptar"
                                                OnClick="btnAceptaCierreCaja_Click" />

                                        </div>

                                        <!-- /.tab-pane -->

                                        <!-- /.tab-pane -->

                                        <!-- /.tab-pane -->
                                    </div>
                                    <%-- /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// --%>
                                </div>
                                <%-- /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// --%>
                                <asp:HiddenField ID="hdId_planilla" runat="server" />
                                <asp:Button ID="Button6" runat="server" Text="Button" Style="visibility: hidden;" />
                                <ajaxToolkit:ModalPopupExtender runat="server"
                                    BackgroundCssClass="modalBackground"
                                    PopupControlID="modalEliminaPlanilla"
                                    BehaviorID="lbtnmodalEliminaPlanillaExtender"
                                    TargetControlID="Button6"
                                    ID="lbtnmodalEliminaPlanillaExtender">
                                </ajaxToolkit:ModalPopupExtender>
                                <div class="modal-dialog" id="modalEliminaPlanilla" runat="server" style="background-color: white; padding: 20px;">
                                    <div class="modal-content">
                                        <div class="modal-header">
                                            <button type="button"
                                                runat="server"
                                                id="btnCloseEliminaPlanilla"
                                                onserverclick="btnCloseEliminaPlanilla_ServerClick"
                                                class="close" data-dismiss="modal"
                                                aria-label="Close">
                                                <span aria-hidden="true">×</span></button>
                                            <h4 class="modal-title">
                                                <asp:Label ID="lblEliminaPlanilla" runat="server" Text="Label"></asp:Label>
                                            </h4>
                                        </div>
                                        <div class="modal-body" id="activity_traspaso" style="min-height: 320px;">
                                            <div class="row">
                                                <div class="form-group col-md-12">
                                                    <div class="alert alert-success alert-dismissible" runat="server" id="divMsjTraspaso"
                                                        visible="false" role="alert">
                                                        <button type="button" class="close" data-dismiss="alert">
                                                            <span aria-hidden="true">×</span></button>
                                                        </button>
                                                                    <h4>Aviso!</h4>
                                                        <p id="msjEliminaPlanilla" runat="server">
                                                        </p>
                                                    </div>
                                                </div>
                                            </div>
                                            <ul class="nav nav-tabs">
                                                <li class="active" style="left: 0px; top: 0px"><a href="#activity" data-toggle="tab">Datos</a></li>
                                            </ul>
                                            <div class="tab-content">
                                                <div class="active tab-pane" id="EliminaPlanilla" style="min-height: 320px;">
                                                    <div class="row">
                                                        <div class="form-group col-md-6">
                                                            <label>Nro Planilla</label>
                                                            <asp:TextBox ID="txtId_planilla_2" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-md-6">
                                                            <label>Nº Caja</label>
                                                            <asp:TextBox ID="txtCaja_2" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-md-6">
                                                            <label>Fecha Planilla</label>
                                                            <asp:TextBox ID="txtFecha_planilla_2" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-md-6">
                                                            <label>Hora Apertura <b>(Formato hh:mm)</b></label>
                                                            <asp:TextBox ID="txtHora_apertura_2" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-md-6">
                                                            <label>Fecha Cierre</label>
                                                            <asp:TextBox ID="txtFecha_cierre_2" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                        </div>

                                                        <div class="form-group col-md-6">
                                                            <label>Hora Cierre (Formato hh:mm)</label>
                                                            <asp:TextBox ID="txtHora_cierre_2" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-md-6">
                                                            <label>Monto Fijo</label>
                                                            <asp:TextBox ID="txtMonto_fijo_2" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-md-6">
                                                            <label>Ingresos</label>
                                                            <asp:TextBox ID="txtIngresos_2" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <!-- /.tab-pane -->
                                                </div>
                                                <!-- /.tab-pane -->
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnCancelaEliminaPlanilla" runat="server"
                                                CssClass="btn btn-default" Text="Cancelar"
                                                OnClick="btnCancelaEliminaPlanilla_Click" />
                                            <asp:Button ID="btnAceptaEliminaPlanilla" runat="server"
                                                ValidationGroup="traspaso"
                                                CssClass="btn btn-primary" Text="Aceptar"
                                                OnClick="btnAceptaEliminaPlanilla_Click" />
                                        </div>
                                    </div>
                                </div>
                                <%-- /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// --%>
                                <asp:Button ID="Button5" runat="server" Text="Button" Style="visibility: hidden;" />
                                <ajaxToolkit:ModalPopupExtender runat="server"
                                    BackgroundCssClass="modalBackground"
                                    PopupControlID="modalMSJ"
                                    BehaviorID="popUpMSJ"
                                    TargetControlID="Button5"
                                    ID="popUpMSJ">
                                </ajaxToolkit:ModalPopupExtender>
                                <div id="modalMSJ" runat="server">
                                    <asp:UpdatePanel ID="uPanelMSj" runat="server">
                                        <ContentTemplate>
                                            <div class="modal-dialog">
                                                <div class="alert alert-danger fade in" runat="server" id="divAlerta"
                                                    visible="false" role="alert">
                                                    <button type="button" class="close" runat="server" data-dismiss="alert" onclick="__doPostBack('<%=uPanelMSj.ClientID%>', 'AlertaMSJ');">
                                                        <span arial-hidden="true">&times;</span> <span class="sr-only">Cerrar</span>
                                                    </button>
                                                    <strong>Mensaje! </strong>
                                                    <br />
                                                    <p id="msj" runat="server">
                                                    </p>
                                                    <br />
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <%--</ContentTemplate>
                                </asp:UpdatePanel>--%>
                            </div>
                            <!-- / -->
                            <!-- / -->
                        </div>
                        <%--</div>--%>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <%--</div>--%>


    <script type="text/javascript">

        //function PopupMessage(Title, Message, IsConfirmButton) {
        //    $(document).ready(function () {
        //        $("#myModalMessageTitle").html(Title);
        //        $("#myModalMessageContent").html(Message);
        //        if (IsConfirmButton) {
        //            $('#btnModelX').attr('style', 'display:none');
        //            $('#btnModalClose').text('No');
        //            $('#btnModalYes').removeAttr('style');
        //        }
        //        else {
        //            $('#btnModelX').removeAttr('style');
        //            $('#btnModalClose').text('Close');
        //            $('#btnModalYes').attr('style', 'display:none');
        //        }
        //        $('#myModalMessage').modal();
        //    });
        //}
        //$(document).ready(function () {
        //    //If user click 'Yes'...
        //    $('#btnModalYes').click(function () {
        //        alert('Do something...');
        //    });
        //});

        //$(document).ready(function () {
        //    $('.element').click(function (e) {

        //        $('#myModalMessage').modal('show');
        //        if (confirm) {
        //            return true;
        //        } else {
        //            return false;
        //        }
        //    });
        //});

        //function Confirm(sender) {
        //    var selectedText = $(sender).find(" :selected").text();
        //    if (confirm("Do you want to change status to " + selectedText + " ?")) {
        //        $("#hfResponse").val('Yes');
        //    } else {
        //        $("#hfResponse").val('No');
        //    }
        //}
    </script>



</asp:Content>
