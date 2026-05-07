<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Comanda.aspx.cs" Inherits="UIWeb.Secure.Comanda" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>SimpleRESTO</title>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <!-- Tell the browser to be responsive to screen width -->
    <meta content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" name="viewport" />
    <!-- Bootstrap 3.3.7 -->
    <link href="../App_Themes/bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Font Awesome -->
    <link href="../App_Themes/bower_components/font-awesome/css/font-awesome.min.css" rel="stylesheet" />
    <%--    <link rel="stylesheet" href="https://use.fontawesome.com/releases/v5.2.0/css/all.css" />--%>



    <link href="../App_Themes/bower_components/Ionicons/css/ionicons.min.css" rel="stylesheet" />
    <!-- Theme style -->
    <link href="../App_Themes/AdminLTE/css/AdminLTE.min.css" rel="stylesheet" />
    <!-- AdminLTE Skins. Choose a skin from the css/skins
       folder instead of downloading all of them to reduce the load. -->
    <link href="../App_Themes/AdminLTE/css/skins/_all-skins.css" rel="stylesheet" />

    <!-- HTML5 Shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
  <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
  <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
  <![endif]-->

    <!-- Google Font -->
    <link rel="stylesheet" href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,600,700,300italic,400italic,600italic" />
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
</head>
<body class="skin-blue layout-top-nav sidebar-collapse">
    <form id="form1" runat="server">
        <asp:HiddenField ID="hIdVenta" runat="server" />
        <asp:HiddenField ID="hIdUsuario" runat="server" />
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
                alert(msg.responseText)
                $('#lblCantItem').val(msg)
            }
            function errores(msg) {
                //msg.responseText tiene el mensaje de error enviado por el servidor
                alert('Error: ' + msg.responseText);
            }
        </script>


        <div class="wrapper">
            <header class="main-header">
                <!-- Logo -->
                <a href="../Back/Index.aspx" class="logo">
                    <!-- mini logo for sidebar mini 50x50 pixels -->
                    <span class="logo-mini"><b>S-</b>R</span>
                    <!-- logo for regular state and mobile devices -->
                    <span class="logo-lg"><b>Simple</b>RESTO</span>
                </a>
                <!-- Header Navbar: style can be found in header.less -->
                <nav class="navbar navbar-static-top">
                    <!-- Sidebar toggle button-->
                    <a href="#" class="sidebar-toggle" data-toggle="push-menu" role="button" id="btnAbreMenu"
                        runat="server">
                        <span class="sr-only">Toggle navigation</span>
                    </a>
                    <div class="navbar-custom-menu" style="float: left;" id="Div1"
                        runat="server">
                        <ul class="nav navbar-nav">
                            <li class="dropdown messages-menu">
                                <a href="Mesas.aspx" style="font-size: 24px;" title="Restaurant" id="btnMesas">
                                    <span class="fa fa-cutlery"></span>
                                </a>
                            </li>
                        </ul>
                    </div>

                    <div class="navbar-custom-menu" style="float: left;" id="mnuAdmiistrador"
                        runat="server">
                        <ul class="nav navbar-nav">
                            <li class="dropdown messages-menu">
                                <a href="#" style="font-size: 24px;" title="Restaurant">
                                    <i class="fa fa-cutlery"></i>
                                </a>
                            </li>
                            <li class="dropdown messages-menu">
                                <a href="#" style="font-size: 24px;" title="Caja">
                                    <i class="fa fa-calculator"></i>
                                </a>
                            </li>
                            <li class="dropdown messages-menu">
                                <a href="#" style="font-size: 24px;" title="Productos">
                                    <i class="fa fa-cubes"></i>
                                </a>
                            </li>
                            <li class="dropdown messages-menu">
                                <a href="#" style="font-size: 24px;" title="Clientes">
                                    <i class="fa fa-users"></i>
                                </a>
                            </li>
                            <li class="dropdown messages-menu" title="Proveedores">
                                <a href="#" style="font-size: 24px;">
                                    <i class="fa fa-truck"></i>
                                </a>
                            </li>
                            <li class="dropdown messages-menu" title="Configuracion">
                                <a href="#" style="font-size: 24px;">
                                    <i class="fa fa-cogs"></i>
                                </a>
                            </li>
                        </ul>
                    </div>
                    <div class="navbar-custom-menu">
                        <ul class="nav navbar-nav">
                            <!-- Messages: style can be found in dropdown.less-->
                            <li class="dropdown messages-menu">
                                <a href="#" class="dropdown-toggle" data-toggle="dropdown">
                                    <i class="fa fa-shopping-cart"></i>
                                    <span class="label label-success" id="lblCantItem">0</span>
                                </a>
                                <ul class="dropdown-menu" style="width: 380px;">
                                    <li class="header"><strong>Mesa: 3</strong></li>
                                    <li>
                                        <!-- inner menu: contains the actual data -->
                                        <ul class="menu">
                                            <li>
                                                <!-- Task item -->
                                                <a href="#">
                                                    <small style="color: black;">TABLA DE AHUMADOS PATAGÓNICOS</small>
                                                    <small class="pull-right fa fa-trash" style="color: red;"></small>

                                                    <div>
                                                        <small style="color: black;">$ 750.00</small>
                                                    </div>
                                                </a>
                                            </li>
                                            <li class="divider"></li>
                                            <li>
                                                <!-- Task item -->
                                                <a href="#">
                                                    <strong style="color: black;">TOTAL</strong>
                                                    <strong class="pull-right " style="color: black;">$ 750.00</strong>


                                                </a>
                                            </li>
                                        </ul>
                                    </li>
                                    <li>
                                        <div class="modal-footer">
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal">
                                                Cancelar
                                            </button>
                                            <button type="button" class="btn btn-primary">
                                                Aceptar
                                            </button>

                                        </div>
                                    </li>
                                </ul>
                            </li>

                            <!-- User Account: style can be found in dropdown.less -->
                            <li class="dropdown user user-menu">
                                <a href="#" class="dropdown-toggle" data-toggle="dropdown">
                                    <img src="../App_Themes/IMG/Usuario.jpg" class="user-image" alt="User Image" />
                                    <span class="hidden-xs" id="lblUsuarioDerecha" runat="server"></span>
                                </a>
                                <ul class="dropdown-menu">
                                    <!-- User image -->
                                    <li class="user-header">
                                        <img src="../App_Themes/IMG/Usuario.jpg" class="img-circle" alt="User Image" />

                                        <p id="lblUsuarioDerecha2" runat="server">
                                        </p>
                                    </li>
                                    <!-- Menu Footer-->
                                    <li class="user-footer">
                                        <div>
                                            <a id="modal-209376" href="#modal-container-209376" role="button" data-toggle="modal"
                                                class="btn btn-block btn-default btn-flat"><span class="fa fa-key"></span>&nbsp; Cambiar Contraseña</a>

                                            <a href="#" class="btn btn-block btn-default btn-flat"><span class="fa fa-reply"></span>&nbsp; Salir</a>
                                        </div>
                                    </li>
                                </ul>
                            </li>
                            <!-- Control Sidebar Toggle Button -->
                        </ul>
                    </div>
                </nav>
            </header>
            <!-- Left side column. contains the logo and sidebar -->
            <aside class="main-sidebar" id="divSideBar" runat="server" visible="true">
                <!-- sidebar: style can be found in sidebar.less -->
                <section class="sidebar">
                    <!-- Sidebar user panel -->
                    <div class="user-panel">
                        <div class="pull-left image">
                            <img src="../App_Themes/IMG/Usuario.jpg" class="img-circle" alt="User Image" />
                        </div>
                        <div class="pull-left info">
                            <p id="lblUsuarioIzquierda" runat="server"></p>
                            <a href="#"><i class="fa fa-circle text-success"></i>Online</a>
                        </div>
                    </div>
                    <!-- sidebar menu: : style can be found in sidebar.less -->
                    <ul class="sidebar-menu" data-widget="tree">
                        <li class="header">Panel de Control</li>
                        <li>
                            <a href="../Back/MesasConfig.aspx">
                                <i class="fa fa-th"></i><span>Plano de Mesas</span>
                            </a>
                        </li>
                        <li>
                            <a href="../Back/Clientes.aspx">
                                <i class="fa fa-users"></i><span>Clientes</span>
                            </a>
                        </li>
                        <li>
                            <a href="#">
                                <i class="fa fa-th"></i><span>Proveedores</span>
                            </a>
                        </li>
                        <li>
                            <a href="../Back/Usuarios.aspx">
                                <i class="fa fa-th"></i><span>Usuarios</span>
                            </a>
                        </li>
                        <li class="treeview">
                            <a href="#">
                                <i class="fa fa-cube"></i><span>Productos</span>
                                <span class="pull-right-container">
                                    <i class="fa fa-angle-left pull-right"></i>
                                </span>
                            </a>
                            <ul class="treeview-menu">
                                <li class="active"><a href="../Back/CategoriaProductos.aspx"><i class="fa fa-circle-o"></i>Categorias</a></li>
                                <li><a href="index2.html"><i class="fa fa-circle-o"></i>Productos</a></li>
                            </ul>
                        </li>
                        <li class="treeview">
                            <a href="#">
                                <i class="fa fa-files-o"></i>
                                <span>Layout Options</span>
                                <span class="pull-right-container">
                                    <span class="label label-primary pull-right">4</span>
                                </span>
                            </a>
                            <ul class="treeview-menu">
                                <li><a href="pages/layout/top-nav.html"><i class="fa fa-circle-o"></i>Top Navigation</a></li>
                                <li><a href="pages/layout/boxed.html"><i class="fa fa-circle-o"></i>Boxed</a></li>
                                <li><a href="pages/layout/fixed.html"><i class="fa fa-circle-o"></i>Fixed</a></li>
                                <li><a href="pages/layout/collapsed-sidebar.html"><i class="fa fa-circle-o"></i>Collapsed Sidebar</a></li>
                            </ul>
                        </li>
                        <li>
                            <a href="pages/widgets.html">
                                <i class="fa fa-th"></i><span>Widgets</span>
                                <span class="pull-right-container">
                                    <small class="label pull-right bg-green">new</small>
                                </span>
                            </a>
                        </li>
                    </ul>
                </section>
                <!-- /.sidebar -->
            </aside>

            <!-- Content Wrapper. Contains page content -->
            <div class="content-wrapper">
                <!-- Main content -->
                <section class="content">
                    <div class="col-md-12" id="divOk" runat="server" visible="false">
                        <div class="alert alert-dismissible" role="alert" style="border-color: #00a65a; background-color: white;">
                            <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                            <strong>Felicidades!</strong>
                            <p id="msjOk" runat="server">Su password ha sido cambiado de manera correcta</p>
                            <div style="text-align: center;">
                                <br />
                                <a href="Inicio.aspx" class="btn btn-primary">Aceptar</a>
                            </div>
                        </div>
                    </div>
                    <div class="alert alert-dismissible" role="alert" style="border-color: red; background-color: white;"
                        id="divError" runat="server" visible="false">
                        <strong style="font-size: 18px;">Error!</strong><br />
                        <p style="font-size: 16px;" id="lblError" runat="server">
                        </p>
                        <div style="text-align: center; padding-top: 30px;">
                            <asp:Button ID="btnOkError" CssClass="btn btn-danger"
                                runat="server" Text="Aceptar" />
                        </div>
                    </div>

                </section>
                <!-- /.content -->
            </div>
            <!-- /.content-wrapper -->
            <div class="modal fade" id="modal-container-209376" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">
                        <div class="modal-header" style="background-color: #3c8dbc; color: white;">
                            <h3 class="modal-title" id="myModalLabel">Cambio de Password
                            </h3>
                            <button type="button" class="close" data-dismiss="modal">
                                <span aria-hidden="true">×</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="login-box" style="margin: 3% auto;">
                                <asp:HiddenField ID="hEstado" runat="server" />
                                <!-- /.login-logo -->
                                <div class="login-box-body">
                                    <div class="login-logo">
                                        <%--<img src="../App_Themes/IMG/LogoChicoTransparente.png" style="width: 30%;" />--%>
                                    </div>
                                    <%--            <h3 style="text-align:center; color:white;">Recuperacion de contraseña</h3>--%>



                                    <div id="divLogIn" runat="server">
                                        <p class="login-box-msg" style="color: white; text-align: left; font-size: 18px; padding-left: 0;">
                                        </p>

                                        <div class="form-group has-feedback">
                                            <input type="password" class="form-control" placeholder="Contraseña Actual" id="txtOldPass" runat="server" />
                                            <asp:RequiredFieldValidator ID="rv1" runat="server" ErrorMessage="Ingrese su contraseña actual" ForeColor="red"
                                                ControlToValidate="txtOldPass" ValidationGroup="login"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group has-feedback">
                                            <input type="password" class="form-control" placeholder="Contraseña Nueva" id="txtNewPass" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Ingrese su nueva contraseña" ForeColor="red"
                                                ControlToValidate="txtNewPass" ValidationGroup="login"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="form-group has-feedback">
                                            <input type="password" class="form-control" placeholder="Repita su nueva contraseña" id="txtNewPass2" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Repita su nueva contraseña"
                                                ForeColor="red" Display="Dynamic"
                                                ControlToValidate="txtNewPass2" ValidationGroup="login"></asp:RequiredFieldValidator>
                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ForeColor="red" ControlToValidate="txtNewPass2"
                                                ControlToCompare="txtNewPass" ValidationGroup="login" Display="Dynamic"
                                                ErrorMessage="Las contraseñas ingresadas no coinciden"></asp:CompareValidator>
                                        </div>


                                        <div class="row">
                                        </div>
                                    </div>


                                </div>

                                <!-- /.login-box-body -->
                            </div>
                        </div>
                        <div class="modal-footer">
                            <!-- /.col -->
                            <div class="col-xs-12" style="text-align: right;">
                                <button type="button" class="btn btn-warning" data-dismiss="modal">
                                    <span aria-hidden="true">Cancelar</span>
                                </button>

                                <button id="btnIngresar" class="btn btn-primary" runat="server"
                                    style="font-size: 1.5rem;"
                                    validationgroup="login">
                                    SIGUIENTE</button>
                            </div>
                            <!-- /.col -->
                        </div>
                    </div>

                </div>

            </div>
            <footer class="main-footer">
                <div class="pull-right hidden-xs">
                    <b>Version</b> 2.4.0
   
                </div>
                <strong>Copyright &copy; 2014-2016 <a href="https://adminlte.io">Almsaeed Studio</a>.</strong> All rights
    reserved.
 
            </footer>

            <!-- /.control-sidebar -->
            <!-- Add the sidebar's background. This div must be placed
       immediately after the control sidebar -->
            <div class="control-sidebar-bg"></div>
        </div>
        <div class="panel-group" id="accordion" runat="server" role="tablist" aria-multiselectable="true">
        </div>


        <div class="row">
            <div class="col-md-12">

                <div class="modal fade" id="modal-container-685404" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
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
                                <div class="row">
                                    <div class="col-md-12">
                                        <a href="#"><span class="label bg-green" style="font-size: 100%;">
                                            <span>Sin Queso</span>
                                            <span class="fa fa-plus"></span>
                                        </span></a>&nbsp;
                                    <a href="#"><span class="label bg-green" style="font-size: 100%;">
                                        <span>Sin Verdura</span>
                                        <span class="fa fa-plus"></span>
                                    </span></a>&nbsp;
                                    <a href="#"><span class="label bg-green" style="font-size: 100%;">
                                        <span>Sin Mayonesa</span>
                                        <span class="fa fa-plus"></span>
                                    </span></a>&nbsp;
                                    </div>
                                </div>
                                <div class="row" style="margin-top: 10px;">
                                    <div class="col-md-12">
                                        <div class="form-group">
                                            <label>Otros</label>
                                            <textarea class="form-control"></textarea>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" style="margin-top: 10px;">
                                    <div class="col-md-12">
                                        <hr />
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">

                                <button type="button" class="btn btn-primary">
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



        <!-- jQuery 3 -->
        <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
        <!-- jQuery UI 1.11.4 -->
        <script src="../App_Themes/bower_components/jquery-ui/jquery-ui.min.js"></script>
        <!-- Resolve conflict in jQuery UI tooltip with Bootstrap tooltip -->
        <script>
            $.widget.bridge('uibutton', $.ui.button);
        </script>
        <!-- Bootstrap 3.3.7 -->
        <script src="../App_Themes/bower_components/bootstrap/dist/js/bootstrap.min.js"></script>


        <!-- AdminLTE App -->
        <script src="../App_Themes/AdminLTE/js/adminlte.min.js"></script>
        <!-- AdminLTE dashboard demo (This is only for demo purposes) -->
        <script src="../App_Themes/AdminLTE/js/pages/dashboard.js"></script>
        <!-- AdminLTE for demo purposes -->
        <script src="../App_Themes/AdminLTE/js/demo.js"></script>
    </form>
</body>
</html>
