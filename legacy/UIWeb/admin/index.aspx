<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="UIWeb.admin.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title>SimpleResto</title>
    <!-- Tell the browser to be responsive to screen width -->
    <meta content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" name="viewport" />
    <!-- Bootstrap 3.3.7 -->
    <link href="../App_Themes/bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" />

    <!-- Font Awesome -->
    <link href="../App_Themes/bower_components/font-awesome/css/font-awesome.min.css" rel="stylesheet" />
    <!-- Theme style -->
    <link href="../App_Themes/AdminLTE/css/AdminLTE.min.css" rel="stylesheet" />

    <!-- iCheck -->


    <!-- HTML5 Shim and Respond.js IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
  <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
  <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
  <![endif]-->

    <!-- Google Font -->
    <link rel="stylesheet"
        href="https://fonts.googleapis.com/css?family=Source+Sans+Pro:300,400,600,700,300italic,400italic,600italic" />

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <section class="content-header">
            <div class="row" style="margin-top: 40px; padding-top: 40px">
            </div>

        </section>

        <div class="login-box">
            <div class="box box-warning" id="divError" runat="server" visible="false">
                <div class="box-header">
                </div>
                <div class="box-body">
                    <div class="alert alert-dismissible" role="alert" style="border-color: red;">
                        <strong style="font-size: 18px;">Sr. Usuario:</strong><br />
                        <p style="font-size: 16px;" id="lblErrorMensaje" runat="server"></p>
                        <div style="text-align: center; padding-top: 30px;">
                            <asp:Button ID="btnOkError" CssClass="btn btn-danger" 
                                OnClick="btnOkError_Click"
                                runat="server" Text="Aceptar" />
                        </div>
                    </div>
                </div>
                <div class="box-footer">
                </div>
            </div>
            <!-- /.login-logo -->
            <div class="login-box-body" id="divLogIn" runat="server">
                <p style="text-align: center; margin-bottom: 20px;">
                    <img src="../App_Themes/IMG/logo.png" style="width: 70%;" />
                </p>
                <p class="login-box-msg"><strong>Iniciar Sesion</strong></p>

                <div class="form-group has-feedback">
                    <input type="text" id="txtUser" class="form-control" placeholder="Usuario" runat="server" />
                    <span class="glyphicon glyphicon-envelope form-control-feedback"></span>
                </div>
                <div class="form-group has-feedback">
                    <input type="password" id="txtPass" runat="server" class="form-control" placeholder="Password" />
                    <span class="glyphicon glyphicon-lock form-control-feedback"></span>
                </div>
                <div class="row">
                    <!-- /.col -->
                    <div class="col-xs-12">
                        <button type="submit" runat="server" id="btnLogIn" 
                            onserverclick="btnLogIn_ServerClick"
                            class="btn btn-primary btn-block btn-flat">
                            Iniciar Sesion</button>
                    </div>
                    <!-- /.col -->
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:Label ID="lblErrorLogin" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                    </div>
                </div>
            </div>
            <!-- /.login-box-body -->
        </div>
        <!-- /.login-box -->

        <!-- jQuery 3 -->
        <script src="../App_Themes/bower_components/jquery/dist/jquery.min.js"></script>
        <!-- Bootstrap 3.3.7 -->
        <script src="../App_Themes/bower_components/bootstrap/dist/js/bootstrap.min.js"></script>
        <script>
            $(function () {
                $('input').iCheck({
                    checkboxClass: 'icheckbox_square-blue',
                    radioClass: 'iradio_square-blue',
                    increaseArea: '20%' /* optional */
                });
            });
        </script>

    </form>
</body>
</html>
