<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Facturacion_cobranza.aspx.cs"
    Inherits="UIWeb.Secure.Facturacion_cobranza" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        hr {
            margin-top: 20px;
            margin-bottom: 20px;
            border: 0;
            border-top: 1px solid #cecece;
        }
    </style>

    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.2.0/css/all.css" />
    <script type="text/javascript">
        function filtros(todo, padre, elegida) {
            if (todo != 'todas') {
                $('.' + padre).hide('slow');
                $('.' + elegida).show('slow');
            }
            else {
                $('.' + padre).show('slow');
            }
        }
    </script>
    <script>
    <!--

    //Nombre del control DIV asignado por ASP.NET en el cliente
    var NombreDiv = "divResultados";

    //Escribe dentro del DIV el HTML que se le pase
    function EscribeTexto(txt) {
        document.getElementById(NombreDiv).innerHTML = txt;
    }

    //Procesa los resultados del servidor
    function ActualizaVista(res, context) {
        $('#modal').modal();
        document.getElementById(NombreDiv).innerHTML = "";
        EscribeTexto(res);
    }

    //Muestra un mensaje de error en el DIV
    function MuestraError(txtError, context) {
        EscribeTexto("Error: " + txtError);
    }

    //-->
    </script>

    <link href="../App_Themes/bower_components/font-awesome/css/font-awesome.min.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="gvDetalleFactura" />
        </Triggers>
        <ContentTemplate>--%>
    <script type="text/javascript">
        function agregarPago() {
            $("#divMedioPago").show("slow");
        }
    </script>
    <asp:HiddenField ID="hIdVenta" runat="server" />
    <asp:HiddenField ID="hIdUsuario" runat="server" />
    <asp:HiddenField ID="hIdProd" runat="server" />
    <script>
        $(document).ready(function () {
            //$('#ContentPlaceHolder1_btnAddConTag').clic(function () {
            //    var el = document.getElementById("lista").getElementsByTagName("li");
            //    var jSon;
            //    jSon="{"
            //    for (var i = 0; i < el.length; i++) {
            //            jSon+=el[i].innerHTML;
            //    }
            //    alert(jSon);
            //    $.ajax({
            //        async: false,
            //        type: "POST",
            //        url: "http://localhost:56468/Back/MesasConfig.aspx/validaDisponibilidad",
            //        data: '{idMesa: ' + $('#ContentPlaceHolder1_txtNroMesa').val() + ', idSalon: ' + $('#ContentPlaceHolder1_hIdSalon').val() + '}',
            //        contentType: "application/json; charset=utf-8",
            //        dataType: "json",
            //        success: resultadoValida,
            //        error: errores
            //    });
            //});
        });
        //function addPedidoConTags() {
        //    var mylist = [];

        //    $("ul.nameList > li").each(function () {
        //        mylist.push({
        //            "id": $(this).attr('id'),
        //            "title": $(this).text()
        //        });
        //    })
        //    var idProd = $('#spanProducto').text();
        //    var idVenta = $('#ContentPlaceHolder1_hIdVenta').val();
        //    var idUsuario = $('#ContentPlaceHolder1_hIdUsuario').val();
        //    var obs = $('#txtObs').val();
        //    var cant = $('#txtCant').val();
        //    //alert('idProd: ' + idProd + ', idVenta: ' + idVenta + ', idUsuario: ' + idUsuario + ', Tags: ' + JSON.stringify(mylist).toString() + ', Obs: ' + obs);
        //    var tags = JSON.stringify(mylist).toString();
        //    $.ajax({
        //        async: false,
        //        type: "POST",
        //        url: "Facturacion_cobranza.aspx/addItemTagComanda",
        //        data: '{idProd: ' + idProd + ', idVenta: ' + idVenta + ', cantidad: ' + cant + ',idUsuario: ' + idUsuario + ',tags: ' + JSON.stringify(mylist) + ', obs: "' + obs + '"}',
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: resultadoValida,
        //        error: errores
        //    });

        //}
        function addCantidad() {
            var cant = parseInt($('#txtCant').val(), 10);
            cant = cant + 1;
            $('#txtCant').val(cant);
        }
        function minusCantidad() {
            var cant = parseInt($('#txtCant').val(), 10);
            if (cant > 1) {
                cant = cant - 1;
            }
            $('#txtCant').val(cant);
        }
        function add_li(elemento) {
            var id = elemento.id
            var li = document.createElement('li');
            var tag = elemento.innerHTML;
            li.id = id;

            li.innerHTML = "<span id=tag_" + id + " class='label bg-primary' onclick='eliminar(this)' style='padding: 10px;cursor: pointer;'>" + tag + "</span>"

            document.getElementById('lista').appendChild(li);

            var id = elemento.parentNode.getAttribute("id");
            node = document.getElementById(id);
            node.parentNode.removeChild(node);
        }

        /**
         * Funcion que busca si existe ya el <li> dentrol del <ul>
         * Devuelve true si no existe.
         */
        function find_li(contenido) {
            var el = document.getElementById("listaDesordenada").getElementsByTagName("li");
            for (var i = 0; i < el.length; i++) {
                if (el[i].innerHTML == contenido)
                    return false;
            }
            return true;
        }

        /**
         * Funcion para eliminar los elementos
         * Tiene que recibir el elemento pulsado
         */
        function eliminar(elemento) {

            var id = elemento.parentNode.getAttribute("id");
            node = document.getElementById(id);
            node.parentNode.removeChild(node);

            var li = document.createElement('li');

            var tag = elemento.innerHTML;

            li.id = id;
            li.innerHTML = "<span id=" + id + " style='padding: 10px;cursor: pointer;' onclick ='add_li(this)' class='label bg-primary'>" + tag + "</span>"
            document.getElementById('disponibles').appendChild(li);

        }
        //AGREGAR DESCUENTOS A LA CUENTA
        function addItemDescuento(elemento) {
            $.ajax({
                async: false,
                type: "POST",
                url: "Facturacion_cobranza.aspx/addItemDescuento",
                //data: '{idProd: ' + elemento + ', idVenta: ' + $('#ContentPlaceHolder1_hIdVenta').val() + ',idUsuario: ' + $('#ContentPlaceHolder1_hIdUsuario').val() + '}',
                alert(),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultadoValida,
                error: errores
            });
        }
        function resultadoValida(msg) {
            document.getElementById('lblCantVta').innerHTML = msg.d;
            //$('#lblCantVta').innerText = msg.d;
        }
        function errores(msg) {
            //msg.responseText tiene el mensaje de error enviado por el servidor
            alert('Error: ' + msg.responseText);
        }
    </script>

    <asp:HiddenField ID="hPruductos" runat="server" />
    <asp:HiddenField ID="hIdCliente" runat="server" />
    <asp:HiddenField ID="hIdMesa" runat="server" />
    <asp:HiddenField ID="hIdComanda" runat="server" />

    <asp:HiddenField ID="HCantidad" runat="server" />
    <asp:HiddenField ID="HProducto" runat="server" />
    <asp:HiddenField ID="HImporte" runat="server" />
    <section class="content-header">
        <h1><i class="fa fa-edit"></i>Movimientos de Fondos</h1>
    </section>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSave" />
        </Triggers>
        <ContentTemplate>
            <asp:HiddenField ID="hId" runat="server" />
            <div style="display: none;">
                <iframe runat="server" id="framePrint"></iframe>
            </div>
            <section class="content">
                <div class="row" id="divFactura" runat="server">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">
                                <h3 class="box-title" id="lblMesaCerrar" runat="server">CERRAR MESA: </h3>
                                <%--<button class="btn btn-success pull-right" type="button" 
                                    id="btnAgregarPago" onclick="agregarPago();">
                                    <span class="fa fa-plus"></span>
                                </button>--%>
                            </div>
                            <div class="box-body">
                                <div class="alert alert-warning alert-dismissible" role="alert" id="divError"
                                    runat="server" visible="false">
                                    <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                    <strong>Error!</strong> <span id="txtError" runat="server"></span>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="box box-info">
                                            <div class="box-header box-header-background-light with-border">
                                                <h3 class="box-title">ADICIONES</h3>
                                            </div>

                                            <div class="box-background">
                                                <div class="box-body">
                                                    <div class="row" style="margin-top: 20px;">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="gvDetalleVenta"
                                                                runat="server"
                                                                CellPadding="4"
                                                                OnRowDataBound="gvDetalleVenta_RowDataBound"
                                                                ShowHeader="true"
                                                                DataKeyNames="ID_VENTA,ID_PRODUCTO,CANTIDAD,COMENTARIO,IMPORTE,NOMBRE_PRODUCTO"
                                                                ForeColor="#333333"
                                                                CssClass="table table-condensed"
                                                                GridLines="None" AutoGenerateColumns="False">
                                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="CANTIDAD" HeaderText="Cant." HeaderStyle-Width="5%" />
                                                                    <asp:BoundField DataField="NOMBRE_PRODUCTO" HeaderText="Item" HeaderStyle-Width="20%" />
                                                                    <asp:BoundField DataField="importe" HeaderText="Precio Unit." DataFormatString="{0:c}"
                                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="20%" />
                                                                    <asp:TemplateField HeaderText="SubTotal" HeaderStyle-Width="15%"
                                                                        HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <span runat="server" id="lblTotal"></span>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <%--<asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton
                                                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="eliminar"
                                                                                ID="lbtnQuitarDesc" runat="server">
                                                                        <i class="fa fa-remove" style="color:red;"></i>
                                                                            </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>--%>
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
                                                    </div>
                                                </div>
                                                <div class="box-footer">
                                                    <div class="row" style="padding-left: 15px; padding-right: 15px;">
                                                        <div class="col-md-12" style="background-color: gray;">
                                                            <h4 class="pull-left box-title" style="color: white;">TOTAL: </h4>
                                                            <h4 class="pull-right box-title" style="color: white;">$
                                                            <span id="txtMontoFactu" runat="server"></span></h4>
                                                        </div>
                                                    </div>
                                                    <div class="row" style="margin-top: 15px; text-align: right;">
                                                        <div class="col-md-12">
                                                            <!--BOTON AGREGAR DESCUENTOS-->
                                                            <button type="button" class="btn btn-success" runat="server"
                                                                id="btnDescuento" style="text-align: center;"
                                                                data-toggle="modal" data-target="#modal">
                                                                Agregar Descuentos
                                                            <br />
                                                                <span class="fa fa-calculator" style="font-size: 22px;"></span>
                                                            </button>

                                                            <!--BOTON IMPRIMIR CUENTA NO AFECTA FACTURACION-->
                                                            <button type="button" class="btn btn-success" runat="server"
                                                                id="btnCuenta" style="text-align: center;"
                                                                onserverclick="btnCuenta_ServerClick">
                                                                Imprimir Cuenta
                                                            <br />
                                                                <span class="fa fa-money" style="font-size: 22px;"></span>
                                                            </button>
                                                        </div>
                                                    </div>


                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6" style="min-height: 400px;">
                                        <div class="box box-primary" style="box-shadow: 1px 1px 12px 10px rgba(0,0,0,0.1);">
                                            <div class="box-header box-header-background-light with-border">
                                                <h3 class="box-title">PAGO: </h3>
                                                <%--<h3 class="pull-right box-title">TOTAL: $                                                                                                             
                                                    
                                                </h3>--%>
                                            </div>
                                            <div class="box-background">
                                                <div class="box-body">
                                                    <div class="row" id="divMedioPago">
                                                        <div class="col-md-4">
                                                            <label>Medio de Pago</label>
                                                            <asp:DropDownList ID="DDLMediosPAgo"
                                                                AutoPostBack="true"
                                                                OnSelectedIndexChanged="DDLMediosPAgo_SelectedIndexChanged"
                                                                CssClass="form-control"
                                                                runat="server">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Plan de Pago</label>
                                                                <asp:DropDownList ID="DDLCuotas"
                                                                    CssClass="form-control"
                                                                    runat="server">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div style="display: none;">
                                                            <label>Nro. Cupon</label>
                                                            <asp:TextBox ID="txtNroCupon" CssClass="form-control" Enabled="false"
                                                                runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <label>Saldo</label>
                                                            <div class="input-group">
                                                                <span class="input-group-addon" id="basic-addon1">$</span>
                                                                <asp:TextBox ID="txtMontoVal"
                                                                    CssClass="form-control" runat="server"></asp:TextBox>
                                                            </div>

                                                        </div>
                                                        <div class="col-md-2" style="padding-top: 25px;">
                                                            <asp:LinkButton ID="lbtnAddValor"
                                                                OnClick="lbtnAddValor_Click"
                                                                CssClass="btn btn-success "
                                                                runat="server"><i class="fa fa-check"></i> </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row" style="margin-top: 20px;">
                                                        <div class="col-md-12">
                                                            <asp:GridView ID="gvValores"
                                                                runat="server"
                                                                CellPadding="4"
                                                                DataKeyNames="MEDIO_PAGO,PLAN_PAGO,MONTO,ID_PLAN_PAGO"
                                                                ShowHeader="false"
                                                                ForeColor="#333333"
                                                                OnRowDataBound="gvValores_RowDataBound"
                                                                OnRowCommand="gvValores_RowCommand"
                                                                CssClass="table table-condensed"
                                                                GridLines="None" AutoGenerateColumns="False">
                                                                <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
                                                                <Columns>
                                                                    <asp:BoundField DataField="MEDIO_PAGO" HeaderText="Medio de Pago" />
                                                                    <asp:BoundField DataField="PLAN_PAGO" HeaderText="Plan de Pago" />
                                                                    <asp:BoundField DataField="MONTO" ItemStyle-HorizontalAlign="Right" HeaderText="Monto" DataFormatString="{0:c}" />
                                                                    <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton
                                                                                CommandArgument='<%# Container.DataItemIndex %>'
                                                                                CommandName="eliminar"
                                                                                ID="lbtnQuitar" runat="server">
                                                                        <i class="fa fa-remove" style="color:red;"></i>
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
                                                        <div class="col-md-8 col-md-offset-4" style="padding-right: 30px;">
                                                            <p>
                                                                <strong class="pull-left box-title">Subtotal: </strong>
                                                                <strong class="pull-right box-title">$
                                                                <span id="Span1" runat="server"></span>
                                                                </strong>
                                                            </p>
                                                            <br />
                                                            <p>
                                                                <strong class="pull-left box-title">Importe Otros Tributos: </strong>
                                                                <strong class="pull-right box-title">$
                                                                <span id="Span2" runat="server"></span>
                                                                </strong>
                                                            </p>
                                                            <br />
                                                            <p>
                                                                <strong class="pull-left box-title">TOTAL: </strong>
                                                                <strong class="pull-right box-title">$
                                                                <span id="txtSaldo" runat="server"></span>
                                                                </strong>
                                                            </p>
                                                        </div>
                                                    </div>
                                                    <div class="box-footer">


                                                        <div class="modal fade in" id="modalCUIT">
                                                            <div class="modal-dialog">
                                                                <div class="modal-content">
                                                                    <div class="modal-header">
                                                                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                                            <span aria-hidden="true">×</span></button>
                                                                        <h4 class="modal-title">CUIT Cliente</h4>
                                                                    </div>
                                                                    <div class="modal-body">
                                                                        <div class="form-group">
                                                                            <label>C.U.I.T. del Cliente</label>
                                                                            <asp:TextBox ID="txtCuitCliente" CssClass="form-control"
                                                                                placeholder="Ingrese el CUIT del Cliente"
                                                                                runat="server"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="modal-footer" style="text-align: right;">
                                                                        <button type="button" class="btn btn-default" data-dismiss="modal">Salir</button>
                                                                        <button type="button" class="btn btn-primary"
                                                                            runat="server" id="btnFacturarA"
                                                                            onserverclick="btnFacturarA_ServerClick">
                                                                            Aceptar</button>
                                                                    </div>
                                                                </div>
                                                                <!-- /.modal-content -->
                                                            </div>
                                                            <!-- /.modal-dialog -->
                                                        </div>


                                                        <br />
                                                        <p style="display: none;">
                                                            <strong class="pull-left box-title">VUELTO: </strong>
                                                            <strong class="pull-right box-title">$
                                                                <span id="txtVuelto" runat="server"></span>
                                                            </strong>
                                                        </p>
                                                        <br />
                                                        <hr />
                                                        <!--FACTURACION LUEGO DE GUARDAR PAGOS
                                                        <button type="button" class="btn btn-success pull-right" runat="server"
                                                            id="btnSave" style="text-align: center;"
                                                            onserverclick="btnSave_ServerClick">
                                                            Pre-Venta
                                                            <br />
                                                            <span class="fa fa-money" style="font-size: 22px;"></span>
                                                        </button>-->
                                                        <button type="button" class="btn btn-default pull-right" data-toggle="modal"
                                                            id="btnFacturaA" runat="server" data-target="#modalCUIT">
                                                            Factura A
                                                            <br />
                                                            <span class="fa fa-money" style="font-size: 22px;"></span>
                                                        </button>
                                                        <button type="button" class="btn btn-primary pull-right" runat="server"
                                                            id="btnFacturaB"
                                                            onserverclick="btnFacturaB_ServerClick">
                                                            Factura B
                                                            <br />
                                                            <span class="fa fa-money" style="font-size: 22px;"></span>
                                                        </button>
                                                        <!--GUARDAR PAGOS-->
                                                        <asp:LinkButton OnClick="btnFacturar_Click" ID="btnFacturar" CssClass="btn btn-primary pull-right" runat="server">
                                                            Aceptar
                                                            <br />
                                                            <span class="fa fa-save" style="font-size: 22px;"></span>
                                                        </asp:LinkButton>
                                                        <a href="Mesas.aspx" id="btnCancelar" runat="server" class="btn btn-danger pull-right">Salir
                                                            <br />
                                                            <span class="fa fa-remove" style="font-size: 22px;"></span>
                                                        </a>


                                                        <%--<asp:TextBox ID="txtTot" Enabled="false" runat="server"></asp:TextBox></h4>--%>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                </div>
                                <div id="resultados_ajax" class="col-md-12" style="margin-top: 4px">
                                    <asp:Label ID="lblError2" ForeColor="Red" runat="server" Text=""></asp:Label>
                                </div>
                                <div id="resultados" class="col-md-12" style="margin-top: 4px"></div>
                                <div class="box-footer" style="text-align: right;">
                                </div>

                            </div>
                        </div>
                    </div>
                </div>

                <div id="divCliente" runat="server" visible="false" class="col-md-6 col-md-offset-3">
                    <div class="box box-primary">
                        <div class="box-header">
                            <h4 class="modal-title">Cargar datos cliente</h4>
                        </div>
                        <div class="box-body" id="divNuevoCliente" runat="server" visible="false">
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>CUIT</label>
                                        <asp:TextBox ID="txtCuit" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Nombre</label>
                                        <asp:TextBox ID="txtNombre" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Apellido</label>
                                        <asp:TextBox ID="txtApellido" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="form-group">
                                        <label>Direccion</label>
                                        <asp:TextBox ID="txtDireccion" CssClass="form-control" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12" style="text-align: right;">
                                    <button type="button" class="btn btn-warning" id="btnCancelAddCliente" runat="server"
                                        onserverclick="btnCancelAddCliente_ServerClick">
                                        Cancelar</button>
                                    <button type="button" class="btn btn-primary" id="btnTfA" runat="server">
                                        Aceptar</button>
                                </div>
                            </div>
                        </div>
                        <div class="box-body" id="divListaCliente" runat="server">
                            <div class="row">
                                <div class="col-md-12" style="text-align: right; padding-bottom: 15px;">
                                    <asp:LinkButton ID="btnCancelFactA" CssClass="btn btn-warning"
                                        OnClick="btnCancelFactA_Click" runat="server">
                                    <span class="fa fa-sign-out"></span>&nbsp;
                                    Cancelar
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnAddCliente" CssClass="btn btn-primary"
                                        OnClick="btnAddCliente_Click" runat="server">
                                    <span class="fa fa-plus"></span>&nbsp;
                                    Agregar Cliente
                                    </asp:LinkButton>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-12">
                                    <asp:GridView ID="gvClientes"
                                        CssClass="table"
                                        runat="server"
                                        CellPadding="4"
                                        EmptyDataText="No se encontraron clientes"
                                        ForeColor="#333333"
                                        GridLines="None">
                                        <Columns>
                                            <asp:BoundField DataField="CUIT" HeaderText="CUIT" />
                                            <asp:BoundField DataField="APELLIDO" HeaderText="APELLIDO" />
                                            <asp:BoundField DataField="NOMBRE" HeaderText="NOMBRE" />
                                            <asp:BoundField DataField="CALLE" HeaderText="DRECCION" />
                                        </Columns>
                                        <AlternatingRowStyle BackColor="White" ForeColor="#284775"></AlternatingRowStyle>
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
                            </div>
                        </div>
                        <div class="box-footer">
                        </div>
                    </div>
                    <!-- /.modal-dialog -->
                </div>



                <div class="row">
                    <div class="col-md-12">
                        <div id="divProd" runat="server">
                        </div>
                        <div class="modal fade" id="modal" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
                            <div class="modal-dialog" role="document">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: #3c8dbc;">
                                        <button type="button" class="close" data-dismiss="modal">
                                            <span aria-hidden="true">×</span>
                                        </button>
                                    </div>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="row">
                                                    <div class="col-md-6">
                                                        <label>Porcentaje Descuento</label>
                                                        <asp:CheckBox ID="chkProcentaje" CssClass="form-control" runat="server" />
                                                    </div>
                                                    <div class="col-md-6">
                                                        <label>Monto Descuento</label>
                                                        <asp:CheckBox ID="ChkMonto" CssClass="form-control" runat="server" />
                                                    </div>
                                                </div>
                                                <label>Descuento</label>
                                                <div class="input-group">
                                                    <div class="input-group-btn">
                                                        <button type="button" onclick="minusCantidad()" class="btn btn-info">-</button>
                                                    </div>
                                                    <!-- /btn-group -->
                                                    <input type="number" id="txtCant" style="text-align: center;" value="1" min="1" class="form-control" />
                                                    <div class="input-group-btn">
                                                        <button type="button" onclick="addCantidad()" class="btn btn-info">+</button>
                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                        <%--<h4 class="modal-title" id="myModalLabel" style="color: gray;">Observaciones
                                        </h4>
                                        <div id="divResultados" style="overflow: visible; width: 90%">
                                        </div>--%>
                                    </div>
                                    <div class="modal-footer">
                                        <button data-dismiss="modal" type="button" class="btn btn-primary" onclick="addItemDescuento()" id="btnAddConTag" runat="server">
                                            Aceptar
                                        </button>
                                        <button type="button" class="btn btn-secondary" data-dismiss="modal">
                                            Cancelar
                                        </button>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>




        </ContentTemplate>
    </asp:UpdatePanel>

    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
</asp:Content>
