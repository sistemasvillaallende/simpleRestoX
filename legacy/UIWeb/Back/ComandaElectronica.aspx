<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true"
    CodeBehind="ComandaElectronica.aspx.cs" Inherits="UIWeb.Back.ComandaElectronica" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
    <script type="text/javascript">
        function mueveReloj(cates) {
            actualizaEspera(cates);
            actualizaEnProceso(cates);
            setTimeout("mueveReloj(" + cates + ")", 10000)
        }
        function actualizaEspera(cates) {
            $.ajax({
                async: true,
                type: "POST",
                url: "ComandaElectronica.aspx/actualizaTurnos",
                data: '{cates: "' + cates + '",estado: "' + 0 + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultado,
                error: error
            });
        };
        function actualizaEnProceso(cates) {
            $.ajax({
                async: true,
                type: "POST",
                url: "ComandaElectronica.aspx/actualizaTurnos",
                data: '{cates: "' + cates + '",estado: "' + 2 + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultado2,
                error: error
            });
        };
        function resultado(msg) {
            var data = msg.d;
            $('#divEspera').html(data);
        }
        function resultado2(msg) {
            var data = msg.d;
            $('#divProceso').html(data);
        }
        function error(msg) {
            //msg.d tiene el resultado devuelto por el método
            alert(msg.responseText);
        }
        function tomarComanda(lote, cocina) {
            $.ajax({
                async: true,
                type: "POST",
                url: "ComandaElectronica.aspx/tomarComanda",
                data: '{lote: "' + lote + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultadoLlamada,
                error: error
            });
        };
        function volverComanda(lote, cocina) {
            $.ajax({
                async: true,
                type: "POST",
                url: "ComandaElectronica.aspx/volverComanda",
                data: '{lote: "' + lote + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultadoLlamada,
                error: error
            });
        };
        function cerrarComanda(lote, cocina) {
            $.ajax({
                async: true,
                type: "POST",
                url: "ComandaElectronica.aspx/cerrarComanda",
                data: '{lote: "' + lote + '"}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultadoLlamada,
                error: error
            });
        };
        function resultadoLlamada(msg) {
            var data = msg.d;
            actualizaEspera(data);
            actualizaEnProceso(data);
        }
    </script>
    <style>
        img {
            height: 35px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" onload="mueveReloj()">
    <asp:HiddenField ID="hIdUsuario" runat="server" />
    <asp:HiddenField ID="hCates" runat="server" />
    <asp:HiddenField ID="hIdTurno" runat="server" />
    <asp:HiddenField ID="hPuesto" runat="server" />

    <div class="container-fluid" id="divGeneral" style="background-color: white;">

        <div class="row" style="height: auto; min-height: 100%; margin-bottom: 10px;">
            <div class="col-md-12">
                <h3 id="lblCocina" runat="server"></h3>
            </div>
            <div class="col-md-6" id="divEspera">
            </div>
            <div class="col-md-6" id="divProceso">
            </div>
        </div>
    </div>

    <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>



    <script>
        $(".espera").click(function () {
            $("#divGeneral").hide();
            $("#divSpinner").show();
        });
    </script>


</asp:Content>
