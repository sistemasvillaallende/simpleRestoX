<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="resumen_caja.aspx.cs" 
    Inherits="UIWeb.Back.resumen_caja" %>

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

        .list-group-item {
            padding: 5px;
        }

        hr {
            margin-top: 10px;
            margin-bottom: 10px;
            border: 1px;
            border-top: 1px solid #171819;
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
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:HiddenField ID="hidPlanilla" runat="server" />
    <asp:HiddenField ID="hIdUsuario" runat="server" />

    <div class="tab-pane" id="tabResumen">
        <div class="panel-body">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <!-- Widget: user widget style 1 -->
                        <div class="box box-widget widget-user-2">
                            <!-- Add the bg color to the header using any of the bg-* classes -->
                            <div class="widget-user-header bg-white-active">
                                <div class="widget-user-image">
                                    <span class="glyphicon glyphicon-file" style="float: left; font-size: 40px;"></span>
                                </div>
                                <!-- /.widget-user-image -->
                                <h3 class="widget-user-username"><strong>RESUMEN GENERAL DE CAJA</strong></h3>
                                <a href="../Back/caja.aspx" class="btn btn-default pull-right no-print" title="Volver a Caja">
                                    <span class="fa fa-window-close" style="font-size: 30px;"></span>
                                </a>
                                <a href="#" onclick="printDiv('tabResumen')" class="btn btn-default pull-right" title="Imprimir Reporte">
                                    <span class="fa fa-print" style="font-size: 30px;"></span>
                                </a>
                                <hr style="border-top: 1px solid #fffdfd;" />
                                <h5 class="widget-user-desc" id="lblNro_planilla" runat="server">Planilla Nº :</h5>
                                <h5 class="widget-user-desc" id="lblFecha_impresion" runat="server">Fecha Impresion :</h5>
                                <h5 class="widget-user-desc" id="lblFecha_apertura" runat="server">Fecha Apertura :</h5>
                                <h5 class="widget-user-desc" id="lblFecha_cierre" runat="server">Fecha Cierre :</h5>
                                <h5 class="widget-user-desc" id="lblDesTurno" runat="server">Turno : </h5>
                                <h5 class="widget-user-desc" id="lblOperador" runat="server">Usuario :</h5>
                            </div>
                            <div class="box-footer no-padding">
                                <div class="col-md-12" style="padding-top: 5px;">
                                    <ul class="nav nav-stacked" style="margin-bottom: 10px;">
                                        <li style="padding: 10px; background-color: cadetblue; color: white;">DETALLE de CAJA <span class="pull-right" id="lblSolicitante" runat="server"></span></li>
                                    </ul>
                                    <div class="box-footer no-padding">
                                        <ul class="list-group" style="padding: 5px;">
                                            <li class="list-group-item">Monto Fijo <span class="pull-right badge bg-blue">
                                                <asp:Label ID="LblMontoFijo" Font-Bold="true" Font-Size="12"
                                                    runat="server" Text=""></asp:Label>
                                            </span></li>
                                            <li class="list-group-item">Efectivo <span class="pull-right badge bg-aqua">
                                                <asp:Label ID="LblEfectivo" Font-Bold="true" Font-Size="12"
                                                    runat="server" Text=""></asp:Label>
                                            </span></li>
                                            <li class="list-group-item">T.Debito <span class="pull-right badge bg-green">
                                                <asp:Label ID="LblTDebito" Font-Bold="true" Font-Size="12"
                                                    runat="server" Text=""></asp:Label>
                                            </span></li>
                                            <li class="list-group-item">T.Credito <span class="pull-right badge bg-green">
                                                <asp:Label ID="LblTCredito" Font-Bold="true" Font-Size="12"
                                                    runat="server" Text=""></asp:Label>
                                            </span></li>
                                            <li class="list-group-item"><strong>SubTotal</strong> <span class="pull-right badge bg-black">
                                                <asp:Label ID="LblSubTotal" Font-Bold="true" Font-Size="12"
                                                    runat="server" Text=""></asp:Label>
                                            </span></li>
                                            <li class="list-group-item">
                                                <strong>Menos (-) los Siguientes Items</strong></li>
                                            <li class="list-group-item">Egresos
                                                        <span class="pull-right badge bg-red">
                                                            <asp:Label ID="lblEgresos" Font-Bold="true" Font-Size="12"
                                                                runat="server" Text=""></asp:Label>
                                                        </span>
                                            </li>
                                            <li class="list-group-item">Extracciones
                                                        <span class="pull-right badge bg-red">
                                                            <asp:Label ID="lblExtracciones" Font-Bold="true" Font-Size="12"
                                                                runat="server" Text=""></asp:Label>
                                                        </span>
                                            </li>
                                            <li class="list-group-item"><strong>SubTotal</strong>
                                                <span class="pull-right badge bg-black">
                                                    <asp:Label ID="lblSubTotal1" Font-Bold="true" Font-Size="12"
                                                        runat="server" Text=""></asp:Label>
                                                </span></li>
                                            <li class="list-group-item"><strong>Saldo a la Fecha:</strong>
                                                <span class="pull-right badge bg-black">
                                                    <asp:Label ID="lblTotal" Font-Bold="true" Font-Size="12"
                                                        runat="server" Text=""></asp:Label>
                                                </span></li>
                                        </ul>
                                    </div>
                                </div>
                            </div>
                            <div class="box-footer no-padding">
                                <div class="col-md-12" style="padding-top: 5px;">
                                    <ul class="nav nav-stacked" style="margin-bottom: 10px;">
                                        <li style="padding: 10px; background-color: cadetblue; color: white;">FORMA de PAGOS (Efectivo y Tipo de Tarjetas) <span class="pull-right" id="Span1" runat="server"></span></li>
                                    </ul>
                                    <div class="row">
                                        <div class="table-responsive">
                                            <div class="col-md-6 col-md-offset-3">
                                                <asp:Xml ID="XmlTiposdePagos" runat="server"></asp:Xml>
                                                <div class="row">
                                                    <hr />
                                                    <div class="col-md-6">&nbsp;</div>
                                                    <div class="col-md-6">
                                                        <div class="widget-user-footer bg-white-active">
                                                            <h5 class="widget-user-desc" id="H1Cantidad" runat="server" style="font-size: 16px;">Cantidad Mov. :</h5>
                                                            <h5 class="widget-user-desc" id="H2Total" runat="server" style="font-size: 16px;">Total :</h5>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <!-- /.widget-user -->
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


