<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="generar_movimientos.aspx.cs" 
    Inherits="UIWeb.Back.generar_movimientos" %>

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
    <div class="row">
        <div class="col-md-10 col-md-offset-1">
            <div class="box box-primary">
                <div class="box-header">
                    <h3 class="box-title">Asientos Contables</h3>
                </div>
                <div class="box-body">
                    <div class="alert alert-warning alert-dismissible" role="alert" id="divConfirma"
                        runat="server" visible="false">
                        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                        <strong>Aviso Importante!</strong> <span id="msjConfirmar" runat="server"></span>
                    </div>
                    <div class="alert alert-warning alert-dismissible" role="alert" id="divError"
                        runat="server" visible="false">
                        <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                        <strong>Error!</strong> <span id="txtError" runat="server"></span>
                    </div>
                    <div class="box">
                        <br />
                        <%--<section class="content-header">--%>
                        <div class="row">
                            <div class="col-xs-9">
                            </div>
                            <div class="col-xs-3">
                                <div class="btn-group pull-right">
                                    <asp:LinkButton ID="lnkNvo_movimiento" CssClass="btn btn-default"
                                        runat="server" OnClick="lnkNvo_movimiento_Click">
                                                                <i class="fa fa-plus"></i> Nuevo Asiento
                                    </asp:LinkButton>
                                </div>
                                <div class="btn-group pull-right">
                                    <asp:LinkButton ID="lbtnSalir" CssClass="btn btn-default"
                                        runat="server" OnClick="lbtnSalir_Click">
                                                                <i class="fa fa-sign-out"></i> Salir
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                        <%--</section>--%>
                        <%-- <asp:UpdatePanel ID="UpdatePanelMovimiento" UpdateMode="Conditional" runat="server">
                            <ContentTemplate>--%>
                        <asp:HiddenField ID="hID_movimiento" runat="server" />
                        <asp:Button ID="Button2" runat="server" Text="Button" Style="visibility: hidden;" />
                        <ajaxToolkit:ModalPopupExtender runat="server"
                            DynamicServicePath=""
                            BackgroundCssClass="modalBackground"
                            PopupControlID="modalMovimiento"
                            BehaviorID="lbtnMovimiento_ModalPopupExtender"
                            TargetControlID="Button2"
                            ID="lbtnMovimiento_ModalPopupExtender">
                        </ajaxToolkit:ModalPopupExtender>
                        <!-- Content Header (Page header) -->

                        <!-- Main content -->
                        <%--<section class="content">--%>
                        <%--<div id="movimientos_caja"></div>
                        <div class="outer_div">--%>
                        <div class="row">
                            <%--<div class="col-md-12">--%>
                            <div class="auto-style1">
                                <div class="box-header with-border">
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <asp:GridView ID="gvMovimientos_caja"
                                        CssClass="table"
                                        runat="server"
                                        OnRowDataBound="gvMovimientos_caja_RowDataBound"
                                        OnRowCommand="gvMovimientos_caja_RowCommand"
                                        OnPageIndexChanging="gvMovimientos_caja_PageIndexChanging"
                                        CellPadding="4"
                                        AutoGenerateColumns="False"
                                        ForeColor="#333333"
                                        GridLines="None"
                                        DataKeyNames="id_tipo_cuenta,id_grupo_cuenta,id_cuenta,id_tipo_movimiento,nro_comprobante"
                                        AllowPaging="True"
                                        PageSize="8">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label>Tipo</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblTipo_cuenta" runat="server" Text=""></asp:Label>
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="5%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Grupo" ItemStyle-Width="5%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblGrupo" runat="server" Text=""></asp:Label>
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="5%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label class="ocultar">Cuenta</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p class="ocultar">
                                                        <asp:Label ID="lblCuenta" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label class="ocultar">Movimiento</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p class="ocultar">
                                                        <asp:Label ID="lblMovimiento" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label>Fec.Mov</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblFecMovimiento" runat="server" Text=""></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label>Nº Compr</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblNroComprobante" runat="server" Text=""></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label>Importe</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblImporte" runat="server" Text=""></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label class="ocultar">Año</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p class="ocultar">
                                                        <asp:Label ID="lblAnio" runat="server" Text="" CssClass="ocultar"></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                                <ItemStyle Width="3%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label class="ocultar">Concepto</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p class="ocultar">
                                                        <asp:Label ID="lblConcepto" runat="server" Text="" class="ocultar"></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label class="ocultar">Conciliado</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p class="ocultar">
                                                        <asp:CheckBox ID="chkConciliado" runat="server" CssClass="ocultar" />
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <HeaderTemplate>
                                                    <label class="ocultar">Cancelado</label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <p class="ocultar">
                                                        <asp:CheckBox ID="chkCancelado" runat="server" CssClass="ocultar" />
                                                    </p>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <div class="btn-group pull-right">
                                                        <button type="button" class="btn btn-default dropdown-toggle" data-toggle="dropdown" aria-expanded="false">
                                                            <span class="fa fa-bars"></span>
                                                        </button>
                                                        <ul class="dropdown-menu">
                                                            <li>
                                                                <asp:LinkButton
                                                                    ID="lbtnEditar"
                                                                    CommandName="editar"
                                                                    CommandArgument="<%# Container.DataItemIndex %>"
                                                                    runat="server">
                                                                    <i class="fa fa-edit"></i>Editar
                                                                </asp:LinkButton>
                                                            </li>

                                                            <li>
                                                                <asp:LinkButton
                                                                    ID="lbtnConciliar"
                                                                    CommandName="editar"
                                                                    CommandArgument="<%# Container.DataItemIndex %>"
                                                                    runat="server">
                                                                    <i class="fa fa-edit"></i>Conciliar Asiento
                                                                </asp:LinkButton>
                                                            </li>

                                                            <li>
                                                                <asp:LinkButton
                                                                    ID="lbtnBorrar"
                                                                    CommandName="eliminar"
                                                                    CommandArgument="<%# Container.DataItemIndex %>"
                                                                    OnClientClick='return confirm("Esta Seguro de Eliminar el Movimiento...?");'
                                                                    runat="server">
                                                                    <i class="fa fa-trash"></i>Borrar Asiento
                                                                </asp:LinkButton>
                                                            </li>

                                                            <li>
                                                                <asp:LinkButton
                                                                    ID="lbtnCancelar"
                                                                    CommandName="cancelar"
                                                                    CommandArgument="<%# Container.DataItemIndex %>"
                                                                    runat="server">
                                                                    <i class="fa fa-edit"></i>Cancelar Asiento
                                                                </asp:LinkButton>
                                                            </li>
                                                        </ul>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EditRowStyle BackColor="#999999"></EditRowStyle>
                                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></FooterStyle>
                                        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White"></HeaderStyle>
                                        <%--<PagerStyle HorizontalAlign="Center" BackColor="#284775" ForeColor="White"></PagerStyle>--%>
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
                        <!-- /.row -->
                    </div>
                    <!-- Datos ajax Final -->
                    <%--</section>--%>

                    <div class="modal-dialog" id="modalMovimiento" runat="server">
                        <div class="modal-content">
                            <div class="modal-header">
                                <button type="button"
                                    runat="server"
                                    id="Button3"
                                    onserverclick="btnCloseModal_ServerClick"
                                    class="close" data-dismiss="modal"
                                    aria-label="Close">
                                    <span aria-hidden="true">×</span></button>
                                <h4 class="modal-title">
                                    <asp:Label ID="lblMovimiento" runat="server" Text="Movimiento"></asp:Label>
                                </h4>
                            </div>
                            <div class="modal-body">
                                <div class="nav-tabs-custom">
                                    <ul class="nav nav-tabs">
                                        <li class="active"><a href="#activity" data-toggle="tab">Datos</a></li>
                                    </ul>
                                    <div class="tab-content">
                                        <div class="active tab-pane" id="movimientocaja" style="min-height: 320px;">
                                            <div class="row">
                                                <div class="form-group col-md-6">
                                                    <label>Nº Caja</label>
                                                    <asp:TextBox ID="txtCaja_" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator19" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese Nº Caja" ControlToValidate="txtCaja_">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                                <div class="form-group col-md-6">
                                                    <label>Fecha Movimiento</label>
                                                    <asp:TextBox ID="txtFec_movimiento" CssClass="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rv4" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese Fec Movimiento" ControlToValidate="txtFec_movimiento">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="form-group col-md-6">
                                                    <label>Tipo Cuenta</label>
                                                    <asp:DropDownList ID="ddlTipo_cuenta" CssClass="form-control" AppendDataBoundItems="true" runat="server"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlTipo_cuenta_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rv1" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese Tipo de Cuenta" ControlToValidate="ddlTipo_cuenta">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                                <div class="form-group col-md-6">
                                                    <label>Grupo Cuenta</label>
                                                    <asp:DropDownList ID="ddlGrupo_cuenta" CssClass="form-control" AppendDataBoundItems="true" runat="server"
                                                        AutoPostBack="true" OnSelectedIndexChanged="ddlGrupo_cuenta_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="rv2" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese el Grupo de Cuenta" ControlToValidate="ddlGrupo_cuenta">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="form-group col-md-6">
                                                    <label>Plan Cuenta</label>
                                                    <asp:DropDownList ID="ddlPlan_cuenta" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                        <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese el Plan de la Cuenta" ControlToValidate="ddlPlan_cuenta">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                                <div class="form-group col-md-6">
                                                    <label>Tipo Movimiento</label>
                                                    <asp:DropDownList ID="ddlTipo_movimiento" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                        <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese el Tipo de Movimiento" ControlToValidate="ddlTipo_movimiento">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="form-group col-md-6">
                                                    <label>Comprobante 0, O Nº si es un Cheque</label>
                                                    <asp:TextBox ID="txtNro_comprobante" CssClass="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese Nro de Comprobante" ControlToValidate="txtNro_comprobante">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                                <div class="form-group col-md-6">
                                                    <label>Importe Movimiento</label>
                                                    <asp:TextBox ID="txtImporte_movimiento" CssClass="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese el Importe" ControlToValidate="txtImporte_movimiento">
                                                    </asp:RequiredFieldValidator>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="form-group col-md-12">
                                                    <label>Concepto Descripción</label>
                                                    <asp:TextBox ID="txtConcepto" CssClass="form-control" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ValidationGroup="movimiento"
                                                        Text="*" ForeColor="Red" Display="Dynamic"
                                                        ErrorMessage="Ingrese Concepto" ControlToValidate="txtConcepto">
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
                                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ForeColor="Red" ValidationGroup="movimiento" />
                                <asp:Button ID="btnCancelarMovimiento" runat="server"
                                    CssClass="btn btn-default" Text="Cancelar"
                                    OnClick="btnCancelarMovimiento_Click" />
                                <asp:Button ID="btnConfirmarMovimiento" runat="server"
                                    ValidationGroup="movimiento"
                                    CssClass="btn btn-primary" Text="Aceptar"
                                    OnClick="btnConfirmarMovimiento_Click" />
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
                <br />
            </div>
        </div>
    </div>
</asp:Content>
