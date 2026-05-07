<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="informeproductos.aspx.cs" Inherits="UIWeb.Back.informeproductos"
    Culture="en-US" UICulture="en" %>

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
            margin: 80px;
        }

        @media print {
            html, body {
                width: 210mm;
                height: 297mm;
            }
        }
    </style>


    <script type="text/javascript" src="https://www.gstatic.com/charts/loader.js"></script>
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>
    <script type="text/javascript">

        google.charts.load('current', { 'packages': ['corechart'] });
        google.charts.setOnLoadCallback(drawChartProductosMasVendidos);

        
 <div>
        <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
        <script type="text/javascript" src="http://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
        <link rel="stylesheet" href="http://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" />
        <script type="text/javascript">
            function getData(obj) {
                var spl = obj.id.split('_');
                var id = spl[1];
                if (!isNullOrEmpty(id)) {
                    $.ajax({
                        url: "Default.aspx/Description",
                        type: 'POST',
                        contentType: 'application/json;charset=utf-8',
                        datatype: 'json',
                        data: "{customerId:'" + id + "'}",
                        success: function (data) {
                            $('#DesPopUp').modal('show');
                            $('#listOfNotes').html('');
                            var divContent = '';
                            divContent += '<div class="pop-grid"> <table class="Grid"> <tbody> <tr>';
                            divContent += '<th> </th><th><u><b style="padding:20px;">CustomerID</b></u></th>';
                            divContent += '<th><u><b style="padding:20px;">OrderID</b></u></th>';
                            divContent += '<th><u><b style="padding:20px;">ShipCountry</b></u></th>';

                            var i = 0;
                            $.each(data.d, function (key, val) {
                                i++;
                                divContent += '<tr>';
                                divContent += '<td><label><span>' + i + '</span> </td> <td><b>' + val["CustomerId"] + '</b></label> </td>';
                                divContent += '<td><label> ' + val["OrderId"] + '</label> </td>';
                                divContent += '<td><label>' + val["ShipCountry"] + '</label> </td>';
                                divContent += '</tr>';
                            });

                            divContent += ' </tbody></table> </div>';
                            $('#listOfNotes').append(divContent);
                        },
                        error: function (data) {
                        }
                    });
                }
            }

            function isNullOrEmpty(str) {
                if (str != null && str != '')
                    return false;
                else
                    return true;
            }
        </script>
    </div>




function drawChartProductosMasVendidos() {
            var fdesde = document.getElementById('ContentPlaceHolder1_txtFecha_desde_h').value;
            var fhasta = document.getElementById('ContentPlaceHolder1_txtFecha_hasta_h').value;
            //alert(fdesde);
            //alert(fhasta);
            //alert("{'fecha_desde':'" + fdesde + "','fecha_hasta':'" + fhasta + "'}");
            $.ajax({
                type: "POST",
                url: "informeproductos.aspx/GetChartDataProductoMasVendidos",
                data: "",
                data: "{'fdesde':'" + fdesde + "','fhasta':'" + fhasta + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (r) {
                    var chartdata = new google.visualization.DataTable();
                    chartdata.addColumn('string', 'producto');
                    chartdata.addColumn('number', 'cantidad');
                    chartdata.addRows(r.d);
                    var options = {
                        title: 'Resumen Solo 10 Productos mas Vendidos',
                        subtitle: ' ',
                    };

                    var chart = new google.visualization.PieChart(document.getElementById('piechartProductosMasVendidos'));
                    chart.draw(chartdata, options);
                },
                failure: function (r) {
                    alert('Error 1');
                },
                error: function (r) {
                    alert('Error 2');
                }
            });

        }


    </script>




    <link rel="stylesheet" type="text/css" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.20/css/jquery.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.6.1/css/buttons.dataTables.min.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:HiddenField ID="hFecha_desde" runat="server" />
    <asp:HiddenField ID="hFecha_hasta" runat="server" />
    <div class="tab-pane" id="tabInforme">
        <div class="panel-body">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box box-primary">
                            <div class="box-header">
                                <div class="row">
                                    <div class="col-xs-9">
                                        <div class="widget-user-image">
                                            <span class="glyphicon glyphicon-file" style="float: left; font-size: 40px;"></span>
                                        </div>
                                        <h3 class="widget-user-username"><strong>INFORME PRODUCTOS</strong></h3>
                                    </div>
                                    <div class="col-xs-3">
                                        <a href="#" onclick="printDiv('tabInforme')" class="btn btn-default pull-right">
                                            <span class="fa fa-print" style="font-size: 30px;"></span>
                                        </a>
                                    </div>
                                </div>
                            </div>
                            <div class="box-body">
                                <div class="box">
                                    <br />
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
                                                        <asp:DropDownList ID="ddCategoria" runat="server" placeholder="Turno" CssClass="form-control" AppendDataBoundItems="true"
                                                            OnSelectedIndexChanged="ddCategoria_SelectedIndexChanged" AutoPostBack="True">
                                                            <asp:ListItem Selected="True" Value="0">Seleccionar Categoria de Producto</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <asp:DropDownList ID="ddProducto" runat="server" placeholder="Producto" CssClass="form-control" AppendDataBoundItems="true">
                                                            <asp:ListItem Selected="True" Value="0">Seleccionar Producto/Articulo</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-4">
                                                        <div class="col-md-12">
                                                            &nbsp
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <br />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-md-4">
                                                        <asp:DropDownList ID="ddCamarero" runat="server" placeholder="Camarero" CssClass="form-control" AppendDataBoundItems="true">
                                                            <asp:ListItem Selected="True" Value="0">Seleccionar Camarero</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                    <div class="col-md-2">
                                                        <div class="col-md-12">
                                                            &nbsp
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6" style="text-align: right;">
                                                        <asp:Button ID="cmdConsulta" runat="server" Text="Consultar" class="btn btn-success"
                                                            OnClientClick="drawChartConceptos()"
                                                            ValidationGroup="consulta" OnClick="cmdConsulta_Click" />
                                                        <asp:Button ID="cmdExportar" runat="server" CssClass="btn btn-success"
                                                            OnClick="cmdExportar_Click" Text="Exportar a Excel" />
                                                        <asp:Button ID="cmdSalir" runat="server" CssClass="btn btn-success"
                                                            OnClick="cmdSalir_Click" Text="Salir" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <%--<div class="modal-footer">--%>
                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" ValidationGroup="consulta" />
                                        <%--</div>--%>
                                    </section>
                                    <section class="content">
                                        <%--<div id="movimientos_caja"></div>--%>
                                        <div class="outer_div">
                                            <div class="row">
                                                <div class="col-xs-9">
                                                    <h3 style="color: dimgray;"><strong>
                                                        <asp:Label ID="lblTituloInforme" Font-Bold="true" Font-Size="18" ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                                    </strong></h3>
                                                </div>
                                                <div class="col-xs-3" style="padding-right: 30px; text-align: right;">
                                                    <asp:Label ID="Label1" Font-Bold="true" Font-Size="8" ForeColor="GrayText"
                                                        runat="server" Text="Fecha : "></asp:Label>
                                                    <asp:Label ID="lblFecha" Font-Bold="true" Font-Size="8"
                                                        ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                                    <br />
                                                    <asp:Label ID="Label3" Font-Bold="true" Font-Size="8" ForeColor="GrayText"
                                                        runat="server" Text="Usuario : "></asp:Label>
                                                    <asp:Label ID="lblUsuario" Font-Bold="true" Font-Size="8"
                                                        ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                                    <br />
                                                    <asp:Label ID="Label2" Font-Bold="true" Font-Size="12" ForeColor="GrayText"
                                                        runat="server" Text="Total: "></asp:Label><asp:Label ID="lblTotal" Font-Bold="true" Font-Size="12"
                                                            ForeColor="GrayText" runat="server" Text=""></asp:Label>
                                                    <br />
                                                    <asp:Label ID="Label5" Font-Bold="true" Font-Size="12" ForeColor="GrayText"
                                                        runat="server" Text="Cant.Mov.: "></asp:Label><asp:Label ID="lblCantReg" Font-Bold="true" Font-Size="12"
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
                                                <div class="nav-tabs-custom">
                                                    <ul class="nav nav-tabs">
                                                        <li class="active"><a href="#tab_1" data-toggle="tab">Detalle</a></li>
                                                        <li><a href="#tab_2" data-toggle="tab">Resumen</a></li>
                                                        <li class="pull-right">
                                                            <%-- <a href="expensas.aspx" class="btn btn-success">
                                                                <span class="fa fa-sign-out">&nbsp; Salir</span>
                                                            </a>--%>
                                                        </li>
                                                    </ul>
                                                    <div class="tab-content">
                                                        <div class="tab-pane active" id="tab_1">
                                                            <div class="row">
                                                                <div class="col-md-12">
                                                                    <div class="box box-warning">
                                                                        <div class="box-header">
                                                                            <h3 class="box-title">Detalle Venta de Productos</h3>
                                                                        </div>
                                                                        <div class="box-body">
                                                                            <div class="col-md-12">
                                                                                <asp:Xml ID="Xml1" runat="server"></asp:Xml>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <!-- /.tab-pane -->
                                                        <div class="tab-pane" id="tab_2">
                                                            <div class="row">
                                                                <div class="col-md-4">
                                                                    <div class="box box-warning">
                                                                        <div class="box-header">
                                                                            <h3 class="box-title">Informe Vta de Productos</h3>
                                                                        </div>
                                                                        <div class="box-body">
                                                                            <asp:GridView ID="gvResumeProducto"
                                                                                AutoGenerateColumns="false"
                                                                                GridLines="None"
                                                                                ShowHeader="false"
                                                                                CssClass="table" runat="server">
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="Producto" HeaderText="" />
                                                                                    <asp:BoundField DataField="Cantidad" HeaderText="" />
                                                                                    <asp:BoundField DataFormatString="{0:c}" DataField="Total" HeaderText="" />
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                            <div class="row">
                                                                                <div class="col-md-12">
                                                                                    <span class="pull-right badge bg-black">
                                                                                        <asp:Label ID="lblTotalMasVendido" Font-Bold="true" Font-Size="12"
                                                                                            runat="server" Text=""></asp:Label>
                                                                                    </span>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-md-8">
                                                                    <div class="box box-info">
                                                                        <div class="box-header">
                                                                            <h3 class="box-title">Graficos</h3>
                                                                        </div>
                                                                        <div class="row">
                                                                            <div class="col-md-12">
                                                                                <div id="piechartProductosMasVendidos"></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <!-- /.tab-content -->
                                                </div>
                                            </div>
                                        </div>
                                    </section>
                                </div>
                                <div>
                                    <br />
                                </div>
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
    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
    <script src="../App_Themes/bower_components/bootstrap/js/modal.js"></script>
    <script src="../App_Themes/bower_components/datatables.net/js/jquery.dataTables.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/dataTables.buttons.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/buttons.flash.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/buttons.html5.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.1/js/buttons.print.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/moment.js/2.18.1/moment.min.js"></script>

    <script>
        $.noConflict();
        jQuery(document).ready(function ($) {
                <%--$('#' + '<%=gvFacturas.ClientID %>').DataTable(--%>
            $('#tblInforme').DataTable(
                {
                    initComplete: function () {
                        $(this.api().table().container()).find('input').parent().wrap('<form>').parent().attr('autocomplete', 'off');
                    },
                    "language": {
                        "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
                        //,
                        //"decimal": ",",
                        //"thousands": "."
                    },
                    dom: 'Bfrtip',
                    "lengthMenu": [[8, 25, 50, -1], [8, 25, 50, "Todos"]],
                    "iDisplayLength": 10
                    //buttons: ['excel', 'print'],
                    //"order": [[0, "desc"]]
                }

            );

            //$('#modalAdd').on('shown.bs.modal', function () {
            //    $('input:visible:enabled:first', this).focus();
            //});
        });
        // Code that uses other library's $ can follow here.
        jQuery(document).ready(function ($) {
            $('#' + '<%=gvResumeProducto.ClientID %>').DataTable(
                {
                    initComplete: function () {
                        $(this.api().table().container()).find('input').parent().wrap('<form>').parent().attr('autocomplete', 'off');
                    },
                    "language": {
                        "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
                        //,
                        //"decimal": ",",
                        //"thousands": "."
                    },
                    dom: 'Bfrtip',
                    "lengthMenu": [[8, 25, 50, -1], [8, 25, 50, "Todos"]],
                    "iDisplayLength": 10
                    //buttons: ['excel', 'print'],
                    //"order": [[0, "desc"]]
                }

            );

            //$('#modalAdd').on('shown.bs.modal', function () {
            //    $('input:visible:enabled:first', this).focus();
            //});
        });


    </script>

</asp:Content>




