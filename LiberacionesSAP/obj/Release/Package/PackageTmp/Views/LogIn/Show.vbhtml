@Code
    ViewData("Title") = "Login"
    Layout = "~/Views/_LayoutPage1.vbhtml"
End Code

<style type="text/css">
    #loading {
        display: none;
        position: fixed;
        left: 0;
        top: 0;
        width: 100%;
        height: 100%;
        background: rgba(255,255,255,0.8);
        z-index: 1000;
    }

    #loadingcontent {
        display: table;
        position: fixed;
        left: 0;
        top: 0;
        width: 100%;
        height: 100%;
    }

    #loadingspinner {
        display: table-cell;
        vertical-align: middle;
        width: 100%;
        text-align: center;
        font-size: larger;
        padding-top: 80px;
    }
</style>

<h1><img src="~/images/Logo_Dinant.png" width="250" height="90" alt="Sample Photo" /></h1>
<div class=" w3l-login-form">
    <h2>Credenciales</h2>
    <form action="LogIn" method="POST">
        <div class=" w3l-form-group">
            <label>Usuario:</label>
            <div class="group">
                <i class="fas fa-user"></i>
                <input type="text" name="UsuarioSAP" class="form-control" placeholder="Usuario" required="required" />
            </div>
        </div>
        <div class=" w3l-form-group">
            <label>Contraseña:</label>
            <div class="group">
                <i class="fas fa-unlock"></i>
                <input type="password" name="PasswordSAP" class="form-control" placeholder="Contraseña" required="required" />
                @Html.ValidationMessage("PasswordSAP", Nothing, New With {.class = "label label-danger"})
            </div>
        </div>
        <button id="bttLogin" type="submit">Entrar</button>
        <div id="loading">
            <div id="loadingcontent">
                <p id="loadingspinner">
                    <strong>Connecting to SAP Dinant ...</strong>
                </p>
            </div>
        </div>
    </form>
</div>
<footer>
    <p class="copyright-agileinfo"> &copy; Design by Endel Ramos with collaboration w3schools</p>
</footer>

@SECTION SCRIPTS
    <script type="text/javascript"
            src="@Url.Content("~/Scripts/spin.min.js")"></script>
    <script type="text/javascript">
        $(function () {
            $("#bttLogin").click(function () {
                $("#loading").fadeIn();
                var opts = {
                    lines: 12, // The number of lines to draw
                    length: 7, // The length of each line
                    width: 4, // The line thickness
                    radius: 10, // The radius of the inner circle
                    color: '#000', // #rgb or #rrggbb
                    speed: 1, // Rounds per second
                    trail: 60, // Afterglow percentage
                    shadow: false, // Whether to render a shadow
                    hwaccel: false // Whether to use hardware acceleration
                };
                var target = document.getElementById('loading');
                var spinner = new Spinner(opts).spin(target);
            });
        });
    </script>
End Section