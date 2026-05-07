<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Tipos_Movimientos.aspx.cs" Inherits="UIWeb.Back.Tipos_Movimientos" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../App_Themes/Style.css" rel="stylesheet" />
    <style type="text/css">
        .auto-style1 {
            position: relative;
            border-radius: 3px;
            background: #ffffff;
            border-top: 3px solid #d2d6de;
            margin-bottom: 20px;
            width: 100%;
            box-shadow: 0 1px 1px rgba(0,0,0,0.1);
            left: 0px;
            top: 0px;
        }
    </style>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="container">
        <div class="row">
            <asp:HiddenField ID="hID" runat="server" />
            <asp:HiddenField ID="hId_movimiento" runat="server" />
            <asp:Button ID="Button1" runat="server" Text="Button" Style="visibility: hidden;" />
            <ajaxToolkit:ModalPopupExtender runat="server"
                DynamicServicePath=""
                BackgroundCssClass="modalBackground"
                PopupControlID="modalTipo_mov"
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
                    <div class="col-xs-9">
                        <div class="input-group">
                            <input type="text" class="form-control" placeholder="Buscar por nombre"
                                id="q" onkeyup="load(1);">
                            <span class="input-group-btn">
                                <button class="btn btn-default" type="button" onclick="load(1);"><i class="fa fa-search"></i></button>
                            </span>
                        </div>
                        <!-- /input-group -->

                    </div>
                    <div class="col-xs-3">
                        <div class="btn-group pull-right">
                            <asp:LinkButton ID="lbtnNuevo" CssClass="btn btn-default"
                                runat="server" OnClick="lbtnNuevo_Click">
                                <i class="fa fa-plus"></i> Nuevo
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


            </section>
            <!-- Main content -->
            <section class="content">

                <div id="resultados_ajax"></div>
                <div class="outer_div">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="auto-style1">
                                <div class="box-header with-border">
                                    <h3 class="box-title">Tipos de Asientos</h3>
                                </div>
                                <!-- /.box-header -->
                                <div class="box-body">
                                    <asp:GridView ID="gvTiposmovimiento"
                                        CssClass="table"
                                        runat="server"
                                        OnRowDataBound="gvTiposmovimiento_RowDataBound"
                                        OnRowCommand="gvTiposmovimiento_RowCommand"
                                        OnPageIndexChanging="gvTiposmovimiento_PageIndexChanging"
                                        CellPadding="4"
                                        AutoGenerateColumns="False"
                                        ForeColor="#333333"
                                        GridLines="None" DataKeyNames="id_tipo_movimiento"
                                        AllowPaging="True"
                                        PageSize="8" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None">
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="Descripcion Movimiento" ItemStyle-Width="30%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:Label ID="lblDes_tipo_movimiento" runat="server" Text=""></asp:Label>
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="30%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Mov.Bancario" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:CheckBox ID="chkBancario" runat="server" />
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="20%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Mov.Ingreso" ItemStyle-Width="20%">
                                                <ItemTemplate>
                                                    <p>
                                                        <asp:CheckBox ID="chkIngreso" runat="server" />
                                                    </p>

                                                </ItemTemplate>
                                                <ItemStyle Width="20%" />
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
                                                                    OnClientClick='return confirm("Esta de eliminar el Tipo Movimiento");'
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
                                        <PagerStyle HorizontalAlign="left" BackColor="#284775" ForeColor="White"></PagerStyle>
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
                        <h4 class="modal-title">Tipos de Movimientos</h4>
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
                                            <label>Tipo Movimiento</label>
                                            <asp:TextBox ID="txtDescripcion_mov" CssClass="form-control" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rv1" runat="server" ValidationGroup="movimientos"
                                                Text="*" ForeColor="Red" Display="Dynamic"
                                                ErrorMessage="Ingrese la Descripcion" ControlToValidate="txtDescripcion_mov">
                                            </asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Mov. Bancario</label>
                                            <asp:CheckBox ID="chkBancario" CssClass="form-control" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group col-md-12">
                                            <label>Mov Ingreso</label>
                                            <asp:CheckBox ID="chkIngreso" CssClass="form-control" runat="server" />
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
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="movimientos" />
                        <asp:Button ID="btnCancelarModal" runat="server"
                            CssClass="btn btn-default" Text="Cancelar"
                            OnClick="btnCancelarModal_Click" />
                        <asp:Button ID="btnCrearMovimiento" runat="server"
                            ValidationGroup="movimientos"
                            CssClass="btn btn-primary" Text="Aceptar"
                            OnClick="btnCrearMovimiento_Click" />

                    </div>

                </div>

            </div>

        </div>
    </div>
    <!-- /.content -->
</asp:Content>
