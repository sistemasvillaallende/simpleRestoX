<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="ventas_reducido.aspx.cs"
    Inherits="UIWeb.Back.ventas_reducido" Culture="en-US" UICulture="es" %>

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

    <style>
        @page {
            size: A4;
            margin: 40px;
        }

        @media print {
            html, body {
                width: 210mm;
                height: 297mm;
            }

            /*@-moz-document url-prefix() {
            }

            .col-sm-1,
            .col-sm-2,
            .col-sm-3,
            .col-sm-4,
            .col-sm-5,
            .col-sm-6,
            .col-sm-7,
            .col-sm-8,
            .col-sm-9,
            .col-sm-10,
            .col-sm-11,
            .col-sm-12,
            .col-md-1,
            .col-md-2,
            .col-md-3,
            .col-md-4,
            .col-md-5,
            .col-md-6,
            .col-md-7,
            .col-md-8,
            .col-md-9,
            .col-md-10,
            .col-md-11,
            .col-smdm-12 {
                float: left;
            }

            .col-sm-12,
            .col-md-12 {
                width: 100%;
            }

            .col-sm-11,
            .col-md-11 {
                width: 91.66666667%;
            }

            .col-sm-10,
            .col-md-10 {
                width: 83.33333333%;
            }

            .col-sm-9,
            .col-md-9 {
                width: 75%;
            }

            .col-sm-8,
            .col-md-8 {
                width: 66.66666667%;
            }

            .col-sm-7,
            .col-md-7 {
                width: 58.33333333%;
            }

            .col-sm-6,
            .col-md-6 {
                width: 50%;
            }

            .col-sm-5,
            .col-md-5 {
                width: 41.66666667%;
            }

            .col-sm-4,
            .col-md-4 {
                width: 33.33333333%;
            }

            .col-sm-3,
            .col-md-3 {
                width: 25%;
            }

            .col-sm-2,
            .col-md-2 {
                width: 16.66666667%;
            }

            .col-sm-1,
            .col-md-1 {
                width: 8.33333333%;
            }

            .col-sm-pull-12 {
                right: 100%;
            }

            .col-sm-pull-11 {
                right: 91.66666667%;
            }

            .col-sm-pull-10 {
                right: 83.33333333%;
            }

            .col-sm-pull-9 {
                right: 75%;
            }

            .col-sm-pull-8 {
                right: 66.66666667%;
            }

            .col-sm-pull-7 {
                right: 58.33333333%;
            }

            .col-sm-pull-6 {
                right: 50%;
            }

            .col-sm-pull-5 {
                right: 41.66666667%;
            }

            .col-sm-pull-4 {
                right: 33.33333333%;
            }

            .col-sm-pull-3 {
                right: 25%;
            }

            .col-sm-pull-2 {
                right: 16.66666667%;
            }

            .col-sm-pull-1 {
                right: 8.33333333%;
            }

            .col-sm-pull-0 {
                right: auto;
            }

            .col-sm-push-12 {
                left: 100%;
            }

            .col-sm-push-11 {
                left: 91.66666667%;
            }

            .col-sm-push-10 {
                left: 83.33333333%;
            }

            .col-sm-push-9 {
                left: 75%;
            }

            .col-sm-push-8 {
                left: 66.66666667%;
            }

            .col-sm-push-7 {
                left: 58.33333333%;
            }

            .col-sm-push-6 {
                left: 50%;
            }

            .col-sm-push-5 {
                left: 41.66666667%;
            }

            .col-sm-push-4 {
                left: 33.33333333%;
            }

            .col-sm-push-3 {
                left: 25%;
            }

            .col-sm-push-2 {
                left: 16.66666667%;
            }

            .col-sm-push-1 {
                left: 8.33333333%;
            }

            .col-sm-push-0 {
                left: auto;
            }

            .col-sm-offset-12 {
                margin-left: 100%;
            }

            .col-sm-offset-11 {
                margin-left: 91.66666667%;
            }

            .col-sm-offset-10 {
                margin-left: 83.33333333%;
            }

            .col-sm-offset-9 {
                margin-left: 75%;
            }

            .col-sm-offset-8 {
                margin-left: 66.66666667%;
            }

            .col-sm-offset-7 {
                margin-left: 58.33333333%;
            }

            .col-sm-offset-6 {
                margin-left: 50%;
            }

            .col-sm-offset-5 {
                margin-left: 41.66666667%;
            }

            .col-sm-offset-4 {
                margin-left: 33.33333333%;
            }

            .col-sm-offset-3 {
                margin-left: 25%;
            }

            .col-sm-offset-2 {
                margin-left: 16.66666667%;
            }

            .col-sm-offset-1 {
                margin-left: 8.33333333%;
            }

            .col-sm-offset-0 {
                margin-left: 0%;
            }

            .visible-xs {
                display: none !important;
            }

            .hidden-xs {
                display: block !important;
            }

            table.hidden-xs {
                display: table;
            }

            tr.hidden-xs {
                display: table-row !important;
            }

            th.hidden-xs,
            td.hidden-xs {
                display: table-cell !important;
            }

            .hidden-xs.hidden-print {
                display: none !important;
            }

            .hidden-sm {
                display: none !important;
            }

            .visible-sm {
                display: block !important;
            }

            table.visible-sm {
                display: table;
            }

            tr.visible-sm {
                display: table-row !important;
            }

            th.visible-sm,
            td.visible-sm {
                display: table-cell !important;
            }
        }*/
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="tab-pane" id="tabVenta">
        <div class="panel-body">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box box-primary">
                            <div class="box-header">
                                <%--<h3 class="box-title">Ventas</h3>--%>
                                <div class="row">
                                    <div class="col-xs-9">
                                        <div class="widget-user-image">
                                            <span class="glyphicon glyphicon-file" style="float: left; font-size: 40px;"></span>
                                        </div>
                                        <!-- /.widget-user-image -->
                                        <h3 class="widget-user-username"><strong>INFORME VENTAS</strong></h3>
                                    </div>
                                    <div class="col-xs-3">
                                        <a href="#" onclick="printDiv('tabVenta')" class="btn btn-default pull-right">
                                            <span class="fa fa-print" style="font-size: 30px;"></span>
                                        </a>
                                    </div>
                                </div>
                            </div>
                            <div class="box-body">
                                <div class="box">
                                    <section class="content-header">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <label>Fecha Desde</label>
                                                        <asp:TextBox ID="txtFecha_desde_h" CssClass="form-control" TextMode="Date" placeholder="Fecha Desde y Hora" runat="server">
                                                        </asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="KD" runat="server" ValidationGroup="consulta"
                                                            Text="*" ForeColor="Red" Display="Dynamic"
                                                            ErrorMessage="Ingrese Fecha Desde" ControlToValidate="txtFecha_desde_h">
                                                        </asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <label>Fecha Hasta</label>
                                                        <asp:TextBox ID="txtFecha_hasta_h" CssClass="form-control" TextMode="Date" placeholder="Fecha Hasta y Hora" runat="server">
                                                        </asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="consulta"
                                                            Text="*" ForeColor="Red" Display="Dynamic"
                                                            ErrorMessage="Ingrese Fecha Hasta" ControlToValidate="txtFecha_hasta_h">
                                                        </asp:RequiredFieldValidator>
                                                    </div>
                                                    <div class="col-md-4">
                                                        &nbsp
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <br />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <asp:DropDownList ID="ddTurno" runat="server" placeholder="Turno" CssClass="form-control" AppendDataBoundItems="true">
                                                            <asp:ListItem Selected="True" Value="0">Seleccionar Turno</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:DropDownList ID="ddCamarero" runat="server" placeholder="Camarero" CssClass="form-control" AppendDataBoundItems="true">
                                                            <asp:ListItem Selected="True" Value="0">Seleccionar Camarero</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-4">
                                                        &nbsp 
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <br />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <asp:DropDownList ID="ddTiposTicket" runat="server" placeholder="Turno" CssClass="form-control" AppendDataBoundItems="true">
                                                            <asp:ListItem Selected="True" Value="0">Todos</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-2">
                                                        &nbsp
                                                    </div>
                                                    <div class="col-md-6" style="text-align: right;">
                                                        <asp:Button ID="cmdConsulta" runat="server" Text="Consultar" class="btn btn-success"
                                                            ValidationGroup="consulta" OnClick="cmdConsulta_Click" />
                                                        <asp:Button ID="cmdExportar" runat="server" CssClass="btn btn-success"
                                                            OnClick="cmdExportar_Click" Text="Exportar a Excel" />
                                                        <asp:Button ID="cmdSalir" runat="server" CssClass="btn btn-success"
                                                            OnClick="cmdSalir_Click" Text="Salir" />
                                                    </div>

                                                </div>
                                            </div>
                                        </div>
                                        <%-- <div class="modal-footer">--%>
                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="consulta" />
                                        <%--</div>--%>
                                    </section>
                                    <section class="content">
                                        <%--<div id="movimientos_caja"></div>--%>
                                        <div class="outer_div">
                                            <div class="row">

                                                <div class="col-xs-9">
                                                    <h3 style="color: dimgray;"><strong>
                                                        <asp:Label ID="lblTituloInforme" Font-Bold="true" Font-Size="18" ForeColor="GrayText"
                                                            runat="server" Text="Movimiento Ventas">
                                                        </asp:Label>
                                                    </strong></h3>
                                                </div>
                                                <div class="col-xs-3" style="padding-right: 30px; text-align: right;">
                                                    <asp:Label ID="Label1" Font-Bold="true" Font-Size="8" ForeColor="GrayText"
                                                        runat="server" Text="Fecha : ">
                                                    </asp:Label>
                                                    <asp:Label ID="lblFecha" Font-Bold="true" Font-Size="8"
                                                        ForeColor="GrayText" runat="server" Text="">
                                                    </asp:Label>
                                                    <br />
                                                    <asp:Label ID="Label3" Font-Bold="true" Font-Size="8" ForeColor="GrayText"
                                                        runat="server" Text="Usuario : ">
                                                    </asp:Label>
                                                    <asp:Label ID="lblUsuario" Font-Bold="true" Font-Size="8"
                                                        ForeColor="GrayText" runat="server" Text="">
                                                    </asp:Label>
                                                    <br />
                                                    <asp:Label ID="Label2" Font-Bold="true" Font-Size="12" ForeColor="GrayText"
                                                        runat="server" Text="Total: ">
                                                    </asp:Label><asp:Label ID="lblTotal" Font-Bold="true" Font-Size="12"
                                                        ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                                    <br />
                                                    <asp:Label ID="Label5" Font-Bold="true" Font-Size="12" ForeColor="GrayText"
                                                        runat="server" Text="Cant.Mov.: ">
                                                    </asp:Label><asp:Label ID="lblCantReg" Font-Bold="true" Font-Size="12"
                                                        ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                                    <br />
                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <hr style="border-top: 1px solid #a2a2a2;" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col-md-12">
                                                    <asp:Xml ID="Xml1" runat="server"></asp:Xml>
                                                    <%--<div class="box-footer clearfix">
                                                </div>--%>
                                                </div>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                                <br />
                            </div>
                        </div>
                        <%--</div>--%>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        function printDiv(nombreDiv) {
            var contenido = document.getElementById(nombreDiv).innerHTML;
            var contenidoOriginal = document.body.innerHTML;

            document.body.innerHTML = contenido;

            window.print();

            document.body.innerHTML = contenidoOriginal;
        }
    </script>
</asp:Content>




