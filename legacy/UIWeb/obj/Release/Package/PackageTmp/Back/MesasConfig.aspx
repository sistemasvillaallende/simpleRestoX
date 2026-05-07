<%@ Page Title="" Language="C#" MasterPageFile="~/MP/Back.Master" AutoEventWireup="true" CodeBehind="MesasConfig.aspx.cs" Inherits="UIWeb.Back.MesasConfig" %>

<%@ Register TagPrefix="ajaxToolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../App_Themes/Redips/style.css?v=1" rel="stylesheet" />
    <script type="text/javascript">
        var redipsURL = '/javascript/drag-and-drop-content-shift/';
    </script>
    <script src="../App_Themes/Redips/redips-drag-source.js?v=5"></script>
    <script src="../App_Themes/21/script.js?v=15"></script>

    <style>
        .redips-drag {
            width: 80px;
        }
    </style>

    <script src="http://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.5.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#ContentPlaceHolder1_txtNroMesa').change(function () {
                $.ajax({
                    async: false,
                    type: "POST",
                    url: "MesasConfig.aspx/validaDisponibilidad",
                    data: '{idMesa: ' + $('#ContentPlaceHolder1_txtNroMesa').val() + ', idSalon: ' + $('#ContentPlaceHolder1_hIdSalon').val() + '}',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: resultadoValida,
                    error: errores
                });
            });
        });
        function resultadoValida(msg) {
            if (msg.d == 'NO') {
                alert('Nro de Mesa no disponible');
                $('#ContentPlaceHolder1_txtNroMesa').val('')
                $('#ContentPlaceHolder1_txtNroMesa').focus();

            }
        }
        function errores(msg) {
            //msg.responseText tiene el mensaje de error enviado por el servidor
            alert('Error: ' + msg.responseText);
        }
        function noAnonima(num1, num2) {
            $.ajax({
                async: true,
                type: "POST",
                url: "MesasConfig.aspx/ActualizaPosicion",
                data: '{idMesa: ' + num1 + ', posicionNueva: ' + num2 + '}',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: resultado,
                error: errores
            });
        };
        function agregarSalon() {
            $('#ContentPlaceHolder1_hAgregaEdita').val('A');
            $('#ContentPlaceHolder1_txtIdSalon').val('');
            $('#ContentPlaceHolder1_txtNombreSalon').val('');
            $('#modalSalon').modal();
        };
        function elimina(id) {
            $('#ContentPlaceHolder1_hId').val(id);
            $('#modalEliminar').modal();
        };
        function ocultar(id) {
            $('#ContentPlaceHolder1_hId').val(id);
            $('#modalOcultar').modal();
        }
        function eliminaSalon() {
            $('#modalEliminarSalon').modal();
        };
        function resultadoDelete(msg) {
            alert('Se elimino');
        }
        function resultado(msg) {
            //msg.d tiene el resultado devuelto por el método
            //$('#ContentPlaceHolder1_num3').val(msg.d);
        }
        function edit(id, _nroMesa, sillas, forma) {
            $('#ContentPlaceHolder1_hId').val(id);
            $('#ContentPlaceHolder1_txtNroMesa').val(_nroMesa);
            $('#ContentPlaceHolder1_txtSillas').val(sillas);
            REDIPS.drag.enableDrag(false);
            document.getElementById("ContentPlaceHolder1_DDLForma").selectedIndex = forma;
            //$("#divEditMesa").show();
            $('#modalAgregar').modal();
        }
        function editSalon(idSal, nom) {
            $('#ContentPlaceHolder1_hAgregaEdita').val('E');
            $('#ContentPlaceHolder1_txtIdSalon').val(idSal);
            $('#ContentPlaceHolder1_txtNombreSalon').val(nom);
            $('#modalSalon').modal();
        }
        function validaRequeridos() {
            if ($('#ContentPlaceHolder1_txtNroMesa').val() == '') {
                alert('Ingrese el numero de mesa');
                $('#ContentPlaceHolder1_txtNroMesa').focus();
                return false;
            }
            if ($('#ContentPlaceHolder1_txtSillas').val() == '') {
                alert('Ingrese la cantidad de sillas');
                $('#ContentPlaceHolder1_txtSillas').focus();
                return false;
            }
            return true;
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <!-- tables inside this DIV could contain drag-able content  -->
    <div class="modal fade" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true" id="modalEliminar">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="myModalLabel">¿Esta seguro de eliminar la mesa?
                    </h5>
                </div>


                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnAceptarEliminar" runat="server" Text="Aceptar" OnClick="btnAceptarEliminar_Click" CssClass="btn btn-primary" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" role="dialog" aria-labelledby="myModalLabelOcultar" aria-hidden="true" id="modalOcultar">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="myModalLabelOcultar">¿Esta seguro de deshabilitar la mesa?
                    </h5>
                </div>


                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnAceptarOcultar" runat="server" Text="Aceptar" OnClick="btnAceptarOcultar_Click" CssClass="btn btn-primary" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true"
        id="modalEliminarSalon">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: red; color: white;">
                    <h2 class="modal-title" id="myModalLabel34">Eliminar
                    </h2>

                </div>
                <div style="padding: 10px; font-size: 18px; margin: 20px; font-size: 18px;"></div>
                <p style="padding: 10px; font-size: 18px; margin: 20px; font-size: 18px;">
                    Al eliminar el salon se eliminaran todas las mesas dentro de el
                        <br />
                    ¿Esta seguro de continuar?
                </p>

                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Cancelar</button>
                    <asp:Button ID="btnEliminarSalon" runat="server" Text="Aceptar" OnClick="btnEliminarSalon_Click" CssClass="btn btn-primary" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true" id="modalAgregar">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3c8dbc; color: white;">
                    <h5 class="modal-title" id="myModalLabel2">Agregar Mesa
                    </h5>
                </div>
                <div class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Nro. de Mesa</label>
                                <asp:TextBox TextMode="Number" placeholder="Ingrese el numero de la mesa" ID="txtNroMesa" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Cant. de Sillas</label>
                                <asp:TextBox TextMode="Number" placeholder="" ID="txtSillas" CssClass="form-control" runat="server"></asp:TextBox>

                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Forma</label>
                                <asp:DropDownList ID="DDLForma" CssClass="form-control" runat="server">
                                    <asp:ListItem>Cuadrada</asp:ListItem>
                                    <asp:ListItem>Rectangular</asp:ListItem>
                                    <asp:ListItem>Redonda</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnCancelarMesa" runat="server" Text="Cancelar" CssClass="btn btn-warning" OnClick="btnCancelarMesa_Click" />
                    <asp:Button ID="btnAceptarMesa" OnClick="btnAceptarMesa_Click" OnClientClick="return validaRequeridos();" runat="server" Text="Aceptar" CssClass="btn btn-primary" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true" id="modalSalon">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3c8dbc; color: white;">
                    <h5 class="modal-title" id="myModalLabel3">Agregar Salon
                    </h5>
                </div>
                <div class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Id</label>
                                <asp:TextBox Enabled="false" TextMode="Number" ID="txtIdSalon" CssClass="form-control" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label>Nombre</label>
                                <asp:TextBox ID="txtNombreSalon" placeholder="Ingrese el nombre del salon" CssClass="form-control" runat="server"></asp:TextBox>

                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">
                        Cancelar
                    </button>
                    <asp:Button ID="btnAceptarSalon" OnClick="btnAceptarSalon_Click" runat="server" Text="Aceptar" CssClass="btn btn-primary" />
                </div>
            </div>
        </div>
    </div>
    <div class="row">
        <div id="divMesas" class="col-md-12">
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div id="redips-drag" style="margin: 0; width: 100%;">
                <%--<asp:TextBox ID="num3" CssClass="form-control" runat="server"></asp:TextBox>--%>
                <table id="mini" style="width: 30%;">
                    <colgroup>
                        <col width="100" />
                        <%--                        <col width="100" />
                        <col width="300" />--%>
                    </colgroup>
                    <tbody>
                        <tr>
                            <!-- clone cell is forbidden for any element -->
                            <td class="redips-mark" style="background-color: #ecf0f5; text-align: left; border: none;">
                                <div class="redips-drag redips-clone orange" style="text-align: center; border-color: #3c8dbc; margin-top: 10px; margin-left: 0px;">
                                    <span class="fa fa-plus-circle" style="font-size: 30px; color: steelblue;"></span>
                                </div>
                            </td>
                            <!-- trash cell -->
                            <%--                            <td class="redips-trash">Trash</td>
                            <td id="overflow" class="redips-mark"></td>--%>
                        </tr>
                    </tbody>
                </table>
                <hr style="border-top: 1px solid #a8abad;" />
                <div class="nav-tabs-custom" style="margin-bottom: 0;">
                    <ul class="nav nav-tabs" id="divSalones" runat="server">
                    </ul>

                    <!-- /.tab-content -->
                </div>
                <asp:Table ID="tbMesa" Style="table-layout: fixed;" runat="server"></asp:Table>
            </div>
        </div>
        <asp:HiddenField ID="hPos" runat="server" />
        <asp:HiddenField ID="hId" runat="server" />
        <asp:HiddenField ID="hIdSalon" runat="server" />
        <asp:HiddenField ID="hAgregaEdita" runat="server" />
        <asp:HiddenField ID="hActivaDesactiva" runat="server" />
        <div class="col-md-3" id="divEditMesa" style="display: none; margin-top: 50px;">
        </div>

    </div>

</asp:Content>
