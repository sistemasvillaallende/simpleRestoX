<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="UIWeb.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
                    "id": $(this).attr("value"),
                    "title": $(this).text()
                });
            })
            alert(JSON.stringify(mylist));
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
    </script>
    <div class="row">
        <div class="col-md-12">
            <div id="divProd" runat="server">
            </div>
            <a id="Amodal" runat="server" href="#modal-container-763210" role="button" class="btn btn-default" data-toggle="modal">Launch demo modal</a>

            <div class="modal fade" id="modal" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">
                        <div class="modal-header" style="background-color: #3c8dbc;">
                            <h4 class="modal-title" id="myModalLabel" style="color: white;">Observaciones
                            </h4>
                            <button type="button" class="close" data-dismiss="modal">
                                <span aria-hidden="true">×</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div id="divResultados" style="overflow: visible; width: 90%">
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-primary" onclick="addPedidoConTags()" id="btnAddConTag" runat="server">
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
