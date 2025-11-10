@ModelType LiberacionesSAP.ResumenPedidos
@Code
    ViewData("Title") = "Index"
End Code

@*<!DOCTYPE html>*@
@*<html lang="en">*@

<head>
    <title>Bootstrap Theme The Band</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.0/css/bootstrap.min.css">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.4.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.0/js/bootstrap.min.js"></script>
    <style>
        .person {
            border: 1px solid transparent;
            margin-bottom: 25px;
            width: 80%;
            height: 80%;
            opacity: 1.0;
        }

        .person:hover {
             border-color: #fff;
        }

        .carousel-inner img {
            -webkit-filter: grayscale(90%);
            filter: grayscale(90%); /* make all photos black and white */
            width: 100%; /* Set width to 100% */
            margin: auto;
        }

        .carousel-caption h3 {
            color: #fff !important;
        }

        .bg-1 {
            background: rgb(80,123,171);
            color: #bdbdbd;
        }

            .bg-1 h3 {
                color: #fff;
            }

            .bg-1 p {
                font-style: italic;
            }

        .list-group-item:first-child {
            border-top-right-radius: 0;
            border-top-left-radius: 0;
        }

        .list-group-item:last-child {
            border-bottom-right-radius: 0;
            border-bottom-left-radius: 0;
        }

        .thumbnail {
            padding: 7px 7px 7px 7px;
            border: none;
            border-radius: 0;
            width:auto;
        }

            .thumbnail p {
                margin-top: 15px;
                color: #555;
            }

        .btn {
            padding: 10px 20px;
            background-color: rgb(222,100,100);
            color:white;
            border-radius: 0;
            transition: .2s;
        }
        .btn:hover, .btn:focus {
            border: 1px solid #333;
            background-color:rgb(80,123,171);
            color: white;
        }
        .container {
            width:inherit;
            padding-right: 5px;
            padding-left: 5px;
            margin-right: auto;
            margin-left: auto;
        }
    </style>
</head>

<body>
    <div class="bg-1">
        <div class="container">

            @Using (Html.BeginForm("Index", "Menu", FormMethod.Post, New With {.id = "frm-menu"}))
                @<br>
                @<div Class="row text-center">
                    <div Class="col-sm-4">
                        <div Class="thumbnail">
                            <img src="~/images/Canal_Preventa.jpg" Class="img-thumbnail person" alt="Preventa">
                            <p> <strong> CANAL PREVENTA</strong></p>

                            @Html.HiddenFor(Function(x) Model.Cantidad_Preventa, New With {.class = "form-control", Key .id = "Preventa"})

                            <p> <strong>( @Model.Cantidad_Preventa ) Pendientes</strong></p>
                            <Button Class="btn btn-success" type="submit" value="01" name="action">Ver Pedidos</Button>
                        </div>
                    </div>
                    <div Class="col-sm-4">
                        <div Class="thumbnail">
                            <img src="~/images/Canal_Mayoreo.jpg" Class="img-thumbnail person" alt="Mayoreo">
                            <p> <strong> CANAL MAYOREO</strong></p>

                            @Html.HiddenFor(Function(x) Model.Cantidad_Mayoreo, New With {.class = "form-control", Key .id = "Mayoreo"})

                            <p> <strong>( @Model.Cantidad_Mayoreo ) Pendientes</strong></p>
                            <Button Class="btn btn-primary" type="submit" value="02" name="action">Ver Pedidos</Button>
                        </div>
                    </div>
                    <div Class="col-sm-4">
                        <div Class="thumbnail">
                            <img src="~/images/Canal_Super.jpg" Class="img-thumbnail person" alt="Super">
                            <p> <strong> CANAL SUPERMERCADO</strong></p>

                            @Html.HiddenFor(Function(x) Model.Cantidad_Super, New With {.class = "form-control", Key .id = "Super"})

                            <p> <strong>( @Model.Cantidad_Super ) Pendientes</strong></p>
                            <Button Class="btn btn-primary" type="submit" value="03" name="action">Ver Pedidos</Button>
                        </div>
                    </div>
                    <div Class="col-sm-4">
                        <div Class="thumbnail">
                            <img src="~/images/Canal_Otros.jpg" Class="img-thumbnail person" alt="Otros">
                            <p> <strong> OTROS CANALES</strong></p>

                            @Html.HiddenFor(Function(x) Model.Cantidad_Otros, New With {.class = "form-control", Key .id = "Otros"})

                            <p> <strong>( @Model.Cantidad_Otros ) Pendientes</strong></p>
                            <Button Class="btn btn-primary" type="submit" value="04" name="action">Ver Pedidos</Button>
                        </div>
                    </div>
                </div>
            End Using

        </div>

    </div>
</body>


@*</html>*@