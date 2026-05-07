<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="apertura_caja.aspx.cs" Inherits="UIWeb.Back.apertura_caja" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="uPanelCliente" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <!-- Content Header (Page header) -->
            <section class="content-header">
                <div class="row" style="margin-top: 40px; padding-top: 40px">
                    <asp:UpdatePanel ID="PanelInfomacion" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="alert alert-success alert-dismissable" runat="server" id="divConfirma"
                                visible="false" role="alert">
                                <button type="button" class="close" data-dismiss="alert" onclick="__doPostBack('<%=PanelInfomacion.ClientID%>', 'Confirma');">
                                    <span aria-hidden="true">×</span></button>
                                </button>
                                <h4>Aviso Importante!</h4>
                                <p id="msjConfirmar" runat="server">
                                </p>
                            </div>

                            <div class="alert alert-warning alert-dismissible" runat="server" id="divError"
                                visible="false" role="alert">
                                <button type="button" class="close" data-dismiss="alert" onclick="__doPostBack('<%=PanelInfomacion.ClientID%>', 'Alerta');">
                                    <span aria-hidden="true">×</span></button>
                                </button>
                                <h4>Error!</h4>
                                <p id="txtError" runat="server">
                                </p>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>

            </section>
            <!-- Main content -->
            <section class="content">
                <div class="col-md-4 col-md-offset-4">
                    <div class="box-header with-border">
                        <h3 class="box-title">Apertura de Caja</h3>
                    </div>
                    <div class="modal-body" id="activity" style="min-height: 160px; padding-top: 40px;">
                        <div class="row" runat="server" visible="false">
                            <div class="form-group">
                                <label>Nº Planilla</label>
                                <asp:TextBox ID="txtId_planilla" CssClass="form-control"
                                    placeholder="Nº de Planilla" Enabled="false" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label>Fecha Planilla</label>
                                <asp:TextBox ID="txtFecha_planilla" CssClass="form-control"
                                    placeholder="Ingrese Fecha" Enabled="false" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label>Caja</label>
                                <asp:DropDownList ID="ddlCaja" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                                    <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                    <asp:ListItem Value="1">CAJA 1</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rv2" runat="server" ValidationGroup="cliente"
                                    Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                    ErrorMessage="Seleccione CAJA" ControlToValidate="ddlCaja">
                                </asp:RequiredFieldValidator>
                            </div>

                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label>Turno</label>
                                <asp:DropDownList ID="ddlTurno" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                    <asp:ListItem Selected="True" Value="0">Seleccionar</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rv1" runat="server" ValidationGroup="cliente"
                                    Text="*" ForeColor="Red" InitialValue="0" Display="Dynamic"
                                    ErrorMessage="Seleccione TURNO" ControlToValidate="ddlTurno">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row" runat="server" visible="false">
                            <div class="form-group col-md-12">
                                <label>Hora Apertura</label>
                                <asp:TextBox ID="txtHora_apertura" CssClass="form-control"
                                    placeholder="Ingrese Hora Apertura" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="KD" runat="server" ValidationGroup="cliente"
                                    Text="*" ForeColor="Red" Display="Dynamic"
                                    ErrorMessage="Ingrese Hora Apertura de Caja" ControlToValidate="txtHora_apertura">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="form-group col-md-12">
                                <label>Usuario</label>
                                <asp:TextBox ID="txtUsuario" CssClass="form-control" runat="server" Enabled="false"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-md-12">
                                <label>Monto Fijo</label>
                                <asp:TextBox ID="txtMonto_fijo" CssClass="form-control" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rv4" runat="server" ValidationGroup="cliente"
                                    Text="*" ForeColor="Red" Display="Dynamic"
                                    ErrorMessage="Monto Fijo" ControlToValidate="txtMonto_fijo">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row">
                            <%--//--%>
                        </div>


                        <div class="modal-footer" style="padding-right: 0;">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="cliente" />
                            <div class="btn-group pull-right">
                                <asp:LinkButton ID="lbtnConfirmar" CssClass="btn btn-primary" runat="server" OnClick="lbtnConfirmar_Click"
                                    ValidationGroup="cliente">
                                            <i class="fa fa-check"></i> Confirma
                                </asp:LinkButton>
                                <asp:LinkButton ID="lbtnCancelar" CssClass="btn btn-default" runat="server" OnClick="lbtnCancelar_Click"
                                    Visible="true">
                                            <i class="fa fa-file"></i> Cancela
                                </asp:LinkButton>
                                <asp:LinkButton ID="lbtnSalir" CssClass="btn btn-default" runat="server" OnClick="lbtnSalir_Click">
                                            <i class="fa fa-sign-out"></i> Salir
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
            <%-- /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////// --%>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
