<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="Camarero.aspx.cs" Inherits="UIWeb.Secure.Camarero" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
        $("#txtCant").val('1');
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
        function addPedidoConTags() {
            var mylist = [];

            $("ul.nameList > li").each(function () {
                mylist.push({
                    "id": $(this).attr('id'),
                    "title": $(this).text()
                });
            })
            var idProd = $('#spanProducto').text();
            var idVenta = $('#ContentPlaceHolder1_hIdVenta').val();
            var idUsuario = $('#ContentPlaceHolder1_hIdUsuario').val();
            var obs = $('#txtObs').val();
            var cant = $('#txtCant').val();
            //alert('idProd: ' + idProd + ', idVenta: ' + idVenta + ', idUsuario: ' + idUsuario + ', Tags: ' + JSON.stringify(mylist).toString() + ', Obs: ' + obs);
            var tags = JSON.stringify(mylist).toString();
            $.ajax({
                async: false,
                type: "POST",
                url: "Camarero.aspx/addItemTagComanda",
                data: '{idProd: ' + idProd + ', idVenta: ' + idVenta + ', cantidad: ' + cant + ',idUsuario: ' + idUsuario + ',tags: ' + JSON.stringify(mylist) + ', obs: "' + obs + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultadoValida,
                error: errores
            });

        }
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
        //AGREGAR PRODUCTO A LA COMANDA SIN OBSERVACIONES
        function addSinTag(elemento) {
            $.ajax({
                async: false,
                type: "POST",
                url: "Camarero.aspx/addItemComanda",
                data: '{idProd: ' + elemento + ', idVenta: ' + $('#ContentPlaceHolder1_hIdVenta').val() + ',idUsuario: ' + $('#ContentPlaceHolder1_hIdUsuario').val() + '}',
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
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <div class="panel-group" id="accordion" runat="server" role="tablist" aria-multiselectable="true">
                </div>
            </div>
        </div>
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
                                <div class="col-md-4">
                                    <label>Cantidad</label>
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
                            <h4 class="modal-title" id="myModalLabel" style="color: gray;">Observaciones
                            </h4>
                            <div id="divResultados" style="overflow: visible; width: 90%">
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button data-dismiss="modal" type="button" class="btn btn-primary" onclick="addPedidoConTags()" id="btnAddConTag" runat="server">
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
</asp:Content>
