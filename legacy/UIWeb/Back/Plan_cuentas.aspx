<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Plan_cuentas.aspx.cs" Inherits="UIWeb.Back.Plan_cuentas" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- <link href="../App_Themes/Style.css" rel="stylesheet" />--%>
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div class="container">
        <div class="row">
            <asp:HiddenField ID="hID" runat="server" />
            <asp:HiddenField ID="hId_cuenta" runat="server" />
            <asp:Button ID="Button1" runat="server" Text="Button" Style="visibility: hidden;" />
            <ajaxToolkit:ModalPopupExtender runat="server"
                DynamicServicePath=""
                BackgroundCssClass="modalBackground"
                PopupControlID="modalplancuenta"
                BehaviorID="lbtnNuevo_ModalPopupExtender"
                TargetControlID="Button1"
                ID="lbtnNuevo_ModalPopupExtender">
            </ajaxToolkit:ModalPopupExtender>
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
                    <div class="col-xs-4">
                        <div class="input-group">
                            <input type="text" class="form-control" placeholder="Buscar por nombre"
                                id="q" onkeyup="load(1);">
                            <span class="input-group-btn">
                                <button class="btn btn-default" type="button" onclick="load(1);"><i class="fa fa-search"></i></button>
                            </span>
                        </div>
                        <!-- /input-group -->
                    </div>
                    <div class="col-xs-8">
                        <!-- Datos ajax Final -->
                        <div class="btn-group pull-right">
                            <asp:LinkButton ID="lbtnSalir" CssClass="btn btn-default"
                                runat="server" OnClick="lbtnSalir_Click">
                                            <i class="fa fa-sign-out"></i> Salir
                            </asp:LinkButton>
                        </div>
                        <div class="btn-group pull-right">
                            <asp:LinkButton ID="lbtActiva_plan_cta" CssClass="btn btn-default"
                                runat="server" OnClick="lbtActiva_plan_cta_Click">
                                <i class="fa fa-plus"></i> Activa/Desactiva Plan de Cuenta
                            </asp:LinkButton>
                        </div>
                        <div class="btn-group pull-right">
                            <asp:LinkButton ID="lbtNuevo_plan_cta" CssClass="btn btn-default"
                                runat="server" OnClick="lbtNuevo_plan_cta_Click">
                                <i class="fa fa-plus"></i> Crear Plan de Cuenta
                            </asp:LinkButton>
                        </div>


                        <div class="btn-group pull-right">
                            <asp:LinkButton ID="lbtnNuevo" CssClass="btn btn-default"
                                runat="server" OnClick="lbtnNuevo_Click">
                                <i class="fa fa-plus"></i> Nueva Cuenta
                            </asp:LinkButton>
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
                                    <h3 class="box-title">Plan de Cuentas</h3>
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <asp:GridView ID="gvPlanCuentas"
                                        CssClass="table"
                                        runat="server"
                                        OnRowDataBound="gvPlanCuentas_RowDataBound"
                                        OnRowCommand="gvPlanCuentas_RowCommand"
                                        CellPadding="4"
                                        AutoGenerateColumns="False"
                                        ForeColor="#333333"
                                        GridLines="None" DataKeyNames="id_tipo_cuenta,id_grupo_cuenta,id_cuenta, anio"
                                        AllowPaging="True"
                                        OnPageIndexChanging="gvPlanCuentas_PageIndexChanging" PageSize="8">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="Tipo Cta" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblTipo_cuenta" runat="server" Text=""></asp:Label>
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Grupo Cta" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblGrupo" runat="server" Text=""></asp:Label>
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Descripción Cuenta" ItemStyle-Width="40%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblCuenta" runat="server" Text=""></asp:Label>
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="40%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Año Vigencia" ItemStyle-Width="10%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblAnio" runat="server" Text=""></asp:Label>
                                                    </p>
                                                </ItemTemplate>
                                                <ItemStyle Width="10%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Cta Activa" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:CheckBox ID="chkActivo" runat="server" />
                                                    </p>
                                                </ItemTemplate>
                                                <ItemStyle Width="20%" />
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
                                                                    ID="lbtnBorrar"
                                                                    CommandName="eliminar"
                                                                    CommandArgument="<%# Container.DataItemIndex %>"
                                                                    OnClientClick='return confirm("Esta de eliminar el Plan");'
                                                                    runat="server">
                                                                    <i class="fa fa-trash"></i>Borrar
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
                        </div>
                        <!-- /.col -->
                    </div>
                    <!-- /.row -->


                </div>
            </section>

            <div class="modal-dialog" id="modalplancuenta" runat="server">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button"
                            runat="server"
                            id="btnCloseModal"
                            onserverclick="btnCloseModal_ServerClick"
                            class="close" data-dismiss="modal"
                            aria-label="Close">
                            <span aria-hidden="true">×</span></button>
                        <h4 class="modal-title">Plan Cuenta</h4>
                    </div>
                    <div class="modal-body">
                        <div class="nav-tabs-custom">
                            <ul class="nav nav-tabs">
                                <li class="active"><a href="#activity1" data-toggle="tab">Datos</a></li>
                            </ul>
                            <div class="tab-content">
                                <div class="active tab-pane" id="activity1" style="min-height: 320px;">
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Tipo Cuenta</label>
                                            <asp:DropDownList ID="ddlTipo_cuenta" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rv1" runat="server" ValidationGroup="plancuenta"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Tipo de Cuenta" ControlToValidate="ddlTipo_cuenta">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Grupo Cuenta</label>
                                            <asp:DropDownList ID="ddlGrupo_cuenta" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                                <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rv2" runat="server" ValidationGroup="plancuenta"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Grupo de Cuenta" ControlToValidate="ddlGrupo_cuenta">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Año de aplicacion (AAAA)</label>
                                            <asp:TextBox ID="txtAnio" CssClass="form-control" runat="server" MaxLength="4"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="plancuenta"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Año" ControlToValidate="txtAnio">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group col-md-12">
                                            <label>Cuenta</label>
                                            <asp:TextBox ID="txtDescripcion" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv4" runat="server" ValidationGroup="plancuenta"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Descripcion" ControlToValidate="txtDescripcion">
                                            </asp:RequiredFieldValidator>
                                        </div>

                                        <div class="form-group col-md-12">
                                            <label>Cuenta Activa</label>
                                            <asp:CheckBox ID="chkCuenta_activa" CssClass="form-control" runat="server" />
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
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="plancuenta" />
                        <asp:Button ID="btnCancelarModal" runat="server"
                            CssClass="btn btn-default" Text="Cancelar"
                            OnClick="btnCloseModal_ServerClick" />
                        <asp:Button ID="btnCrearPlan" runat="server"
                            ValidationGroup="plancuenta"
                            CssClass="btn btn-primary" Text="Aceptar"
                            OnClick="btnCrearPlan_Click" />

                    </div>

                </div>

            </div>

            <asp:Button ID="Button2" runat="server" Text="Button" Style="visibility: hidden;" />
            <ajaxToolkit:ModalPopupExtender runat="server"
                DynamicServicePath=""
                BackgroundCssClass="modalBackground"
                PopupControlID="modalPlan_cta"
                BehaviorID="lbtnPlan_cta_ModalPopupExtender"
                TargetControlID="Button2"
                ID="lbtnPlan_cta_ModalPopupExtender">
            </ajaxToolkit:ModalPopupExtender>
            <div class="modal-dialog" id="modalPlan_cta" runat="server">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button"
                            runat="server"
                            id="btnCloseModal_plan_cta"
                            onserverclick="btnCloseModal_plan_cta_ServerClick"
                            class="close" data-dismiss="modal"
                            aria-label="Close">
                            <span aria-hidden="true">×</span></button>
                        <h4 class="modal-title">Obtiene Plan de Cuenta Anterior</h4>
                    </div>
                    <div class="modal-body">
                        <div class="nav-tabs-custom">
                            <ul class="nav nav-tabs">
                                <li class="active"><a href="#activity" data-toggle="tab">Datos</a></li>
                            </ul>
                            <div class="tab-content">
                                <div class="active tab-pane" id="activity" style="min-height: 320px;">
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Ingrese Año Anterior (AAAA)</label>
                                            <asp:TextBox ID="txtAnio_anterior" CssClass="form-control" runat="server" MaxLength="4"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="plancuenta_anterior"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Anio Anterior" ControlToValidate="txtAnio_anterior">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Ingrese Año del Nuevo Plan de Cuenta (AAAA)</label>
                                            <asp:TextBox ID="txtAnio_plan" CssClass="form-control" runat="server" MaxLength="4"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ValidationGroup="plancuenta_anterior"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Anio del Nuevo Plan" ControlToValidate="ddlGrupo_cuenta">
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
                        <asp:ValidationSummary ID="ValidationSummary2" runat="server" ForeColor="Red" ValidationGroup="plancuenta_anterior" />
                        <asp:Button ID="btnCancela_plan" runat="server"
                            CssClass="btn btn-default" Text="Cancelar"
                            OnClick="btnCancela_plan_Click" />
                        <asp:Button ID="btnAceptar_plan" runat="server"
                            ValidationGroup="plancuenta_anterior"
                            CssClass="btn btn-primary" Text="Aceptar"
                            OnClick="btnAceptar_plan_Click" />
                    </div>

                </div>

            </div>

            <%-- /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// --%>


            <asp:Button ID="Button3" runat="server" Text="Button" Style="visibility: hidden;" />
            <ajaxToolkit:ModalPopupExtender runat="server"
                DynamicServicePath=""
                BackgroundCssClass="modalBackground"
                PopupControlID="modalActiva_plan"
                BehaviorID="lbtnActivaPlan_cta_ModalPopupExtender"
                TargetControlID="Button3"
                ID="lbtnActivaPlan_cta_ModalPopupExtender">
            </ajaxToolkit:ModalPopupExtender>

            <div class="modal-dialog" id="modalActiva_plan" runat="server">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button"
                            runat="server"
                            id="btnCloseModal_Activa_plan_cta"
                            onserverclick="btnCloseModal_Activa_plan_cta_ServerClick"
                            class="close" data-dismiss="modal"
                            aria-label="Close">
                            <span aria-hidden="true">×</span></button>
                        <h4 class="modal-title">Activa Desactiva Plan de Cuentas</h4>
                    </div>
                    <div class="modal-body">
                        <div class="nav-tabs-custom">
                            <ul class="nav nav-tabs">
                                <li class="active"><a href="#activity2" data-toggle="tab">Datos</a></li>
                            </ul>
                            <div class="tab-content">
                                <div class="active tab-pane" id="activity2" style="min-height: 320px;">
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Ingrese Año (AAAA)</label>
                                            <asp:TextBox ID="txtAnio_activar" CssClass="form-control" runat="server" MaxLength="4"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ValidationGroup="activa_plancuenta"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese Anio " ControlToValidate="txtAnio_activar">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-6">
                                            <label>Activar</label>
                                            <asp:CheckBox ID="chkActivar" CssClass="form-control" runat="server" />
                                        </div>
                                        <div class="form-group col-md-6">
                                            <label>Desactivar</label>
                                            <asp:CheckBox ID="chkDesactivar" CssClass="form-control" runat="server" />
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
                        <asp:ValidationSummary ID="ValidationSummary3" runat="server" ForeColor="Red" ValidationGroup="activa_plancuenta" />
                        <asp:Button ID="btnCancela_activar_plan" runat="server"
                            CssClass="btn btn-default" Text="Cancelar"
                            OnClick="btnCancela_activar_plan_Click" />
                        <asp:Button ID="btnAceptar_activar_plan" runat="server"
                            ValidationGroup="activa_plancuenta"
                            CssClass="btn btn-primary" Text="Aceptar"
                            OnClick="btnAceptar_activar_plan_Click" />

                    </div>

                </div>

            </div>
        </div>
    </div>
    <!-- /.content -->
</asp:Content>
