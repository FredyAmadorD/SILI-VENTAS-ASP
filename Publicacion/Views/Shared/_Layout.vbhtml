<!DOCTYPE html>
<html>
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>@ViewBag.Title - Liberaciones Pedidos</title>

    <link type="text/css" href="~/Content/bootstrap.min.css" rel="stylesheet">
    <script type="text/javascript" src="~/Scripts/bootstrap.min.js"></script>
    <script type="text/javascript" src="~/Scripts/jquery-3.3.1.min.js"></script>

    <style>
        .container {
            width: auto;
            padding-right: 0px;
            padding-left: 0px;
            margin-right: auto;
            margin-left: auto;
        }
    </style>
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
    @Styles.Render("~/Content/css")
    @Scripts.Render("~/bundles/modernizr")
</head>
<body>
    <nav class="navbar navbar-expand-sm bg-dark navbar-dark navbar-fixed-top justify-content-center">
        <a class="navbar-brand" href="https://www.dinant.com"><img src="@Url.Content("~/images/Logo_Dinant.png")" title="Dinant" alt="Logo" align="top" width="230" height="40" /></a>
        <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#collapsibleNavbar">
            <span class="navbar-toggler-icon"></span>
        </button>
        <div class="collapse navbar-collapse" id="collapsibleNavbar">
            <ul class="navbar-nav mr-auto">
                <li class="nav-item">
                    <a class="nav-link" id="Uno" href=@Url.Action("Index", "Menu", New With {.pREFRESCAR = True}, Nothing)>Refrescar</a>
                </li>
                <li class="nav-item">
                    <a class="nav-link" id="Dos" href=@Url.Action("Show", "LogIn", New With {.pEXIT = True}, Nothing)>Salir</a>
                </li>
            </ul>
        </div>
        <div id="loading">
            <div id="loadingcontent">
                <p id="loadingspinner">
                    <strong>Espere... Refrescando Pedidos desde SAP Dinant</strong>
                </p>
            </div>
        </div>
    </nav>
    <br />
    <div class="container body-content">
        @RenderBody()
        <hr />
        <footer>
            <p>&copy; @DateTime.Now.Year - Corporación Dinant S.A.</p>
        </footer>
    </div>

    <script type="text/javascript"
            src="@Url.Content("~/Scripts/spin.min.js")"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            
            $('.nav-item').click(function (event) {
                if (event.target.id == 'Uno') {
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
                    event.preventDefault();
                };
            });
        });
    </script>

    @Scripts.Render("~/bundles/jquery")
    @Scripts.Render("~/bundles/bootstrap")
    @RenderSection("scripts", required:=False)
</body>
</html>


@SECTION SCRIPT

    @Scripts.Render("~/bundles/jqueryval")



End Section