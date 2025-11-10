@ModelType IList(Of LiberacionesSAP.PedidoVenta)
@Code
    ViewData("Title") = "Liberar"
End Code

<!DOCTYPE html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, user-scalable=no, initial-scale=1.0, maximum-scale=1.0">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.0/css/bootstrap.min.css">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.4.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.0/js/bootstrap.min.js"></script>
    <link href="~/Content/themes/base/jquery-ui.min.css" rel="stylesheet" />
</head>

<style>
    .col-xs-1 {
        display: inline-grid;
        border-width: thin;
        border-bottom-style:groove ;
        margin:0;
        padding: 0 5px;
    }

    .col-xs-2 {
        display: inline-grid;
        border-width: thin;
        border-bottom-style: groove;
        margin:0;
        padding: 0;
    }

    .col-xs-3 {
        display: inline-grid;
        border-width: thin;
        border-bottom-style: groove;
        margin:0;
        padding: 0 5px;
    }

    .col-xs-4 {
        display: inline-grid;
        border-width: thin;
        border-bottom-style: groove;
        margin:0;
        padding:0;
    }

    .col-xs-5 {
        display: inline-grid;
        border-width: thin;
        border-bottom-style: groove;
        padding: 0 15px;
    }

    .col-xs-12 {
        display: inline-table;
    }

    .label-wrapper {
        font-weight: bold !important;
    }

    .col-xs-3 {
        display: inline;
    }

    .True {
        background-color: lightgreen;
    }

    .False {
        background-color: lightcoral;
    }

    h2 {
        margin: 0;
        color: black;
        font-size: 15px;
        font-weight: 400;
        text-align: center;
        letter-spacing: 1px;
        padding-bottom: 15px;
    }
    .container {
        width:inherit;
        padding-right: 5px;
        padding-left: 5px;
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

@Using (Html.BeginForm("PAI_LIBERAR", "LiberarPedidos", FormMethod.Post, New With {.id = "frm-pedido"}))

    Dim idx As Integer = 0
    Dim clGreen As String = "#F0FFF0"
    Dim clRed As String = "#FF4500"
    Dim clWhite As String = "#FFFFFF"
    Dim clrowCOLOR As String = ""
    Dim Attributes As Object = Nothing

    @:<div Class="container">
    @<div Class="row">
         <div class="col-xs-12">
             <div id="loading">
                 <div id="loadingcontent">
                     <p id="loadingspinner">
                         <strong>Procesando Pedidos ...</strong>
                     </p>
                 </div>
             </div>
             <div class="row">
                 <div class="col-xs-12">
                     <a class="btn-link" href=@Url.Action("Index", "Menu")>Regresar a Menú</a>
                     @*@Html.ActionLink("Regresar a Menu", "Index", "Menu")*@
                     <button style="float:right" id="bttRelease" type="submit" class="btn btn-success btn-liberar" value="RELEASE" name="action" onclick="Confirm()">Liberar ++</button>
                     <button style="float:right" id="bttReject" type="submit" Class="btn btn-danger" value="REJECT" name="action" onclick="ConfirmReject()">Rechazar</button>
                     <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
                     <script type="text/javascript">
                         function Confirm() {
                             var input = $("<input />");
                             input.attr("type", "hidden").attr("name", "bConfirmar");
                             if (confirm("¿Está seguro de liberar los pedidos seleccionados?")) {
                                 input.val("true");
                             } else {
                                 input.val("false");
                             }
                             $("form")[0].appendChild(input[0]);
                         }
                         function ConfirmReject() {
                             var input = $("<input />");
                             input.attr("type", "hidden").attr("name", "bConfirmar");
                             if (confirm("¿Está seguro de rechazar los pedidos seleccionados?")) {
                                 input.val("true");
                             } else {
                                 input.val("false");
                             }
                             $("form")[0].appendChild(input[0]);
                         }
                     </script>
                 </div>
             </div>
             <br />

             <ul id="Listado-pedidos" Class="list-group">
                 @If (Model.Count > 0) Then
                     @:<li class="list-group-item">
                     @:</li>
                     @:<li Class="list-group-item">
                         @<div Class="row">
                             <div Class="col-xs-1 text-center">
                                 <input type="checkbox" id="selectall" />
                             </div>
                             <div Class="col-xs-3 text-left">
                                 <b>PEDIDO</b>
                             </div>
                             <div Class="col-xs-5 text-left">
                                 <b>CLIENTE</b>
                             </div>
                             <div Class="col-xs-3 text-right">
                                 <b>NETO</b>
                             </div>
                         </div>
                     @:</li>
                 End if

                 @For idx = 0 To Model.Count - 1

                     If (Model(idx).MARCADO = True) Then
                         If (Model(idx).LIBERADO = True) Then
                             clrowCOLOR = clGreen
                         Else
                             clrowCOLOR = clRed
                         End If
                     Else
                         clrowCOLOR = clWhite
                     End If

                     @:<li Class="list-group-item">


                         @Html.Hidden("Model(" & idx & ").VBELN", Model(idx).VBELN, New With {Key .[class] = "pvbeln"})
                         @Html.Hidden("Model(" & idx & ").MARCAR", Model(idx).MARCAR, New With {Key .[class] = "MARCAR"})
                         @Html.Hidden("Model(" & idx & ").TEXTO", Model(idx).TEXTO, New With {Key .[class] = "texto"})
                         @Html.Hidden("Model(" & idx & ").SKFOR", Model(idx).SKFOR, New With {Key .[class] = "skfor"})
                         @Html.Hidden("Model(" & idx & ").KKBER", Model(idx).KKBER, New With {Key .[class] = "kkber"})

                         @<div Class="row" style="background-color:@clrowCOLOR;" id="linea">

                             <div Class="col-xs-1 text-left control-label">
                                 @Html.HiddenFor(Function(x) Model(idx).LIBERADO, New With {.class = "form-control", Key .id = "Liberado"})

                                 @if (Model(idx).LIBERADO) Then
                                     Attributes = New With {.disabled = "disabled"}
                                 Else
                                     Attributes = Nothing
                                 End If

                                 @Html.CheckBoxFor(Function(x) Model(idx).MARCAR, Attributes)
                             </div>
                             <div Class="col-xs-3 text-left">
                                 @Html.HiddenFor(Function(x) Model(idx).VBELN)
                                 @Html.ActionLink(Model(idx).VBELN, "#", New With {.id = Model(idx).VBELN}, New With {.data_toggle = "modal", .data_target = "#retLIB", .data_id = "Model(idx).VBELN", .class = "ui-btn"})
                             </div>
                             <div Class="col-xs-5 text-left">
                                 @Html.HiddenFor(Function(x) Model(idx).NAME1)
                                 @Html.ActionLink("  " + Model(idx).NAME1, "#", New With {.id = Model(idx).VBELN}, New With {.data_toggle = "modal", .data_target = "#myModal", .data_id = "Model(idx).VBELN", .class = "ui-btn"})
                             </div>
                             <div Class="col-xs-3 text-right label-wrapper">
                                 @Html.HiddenFor(Function(x) Model(idx).NETWR)
                                 @Html.HiddenFor(Function(x) Model(idx).WAERS)
                                 @String.Format("{0} " + Model(idx).WAERS.ToString, Model(idx).NETWR.ToString("#,##0.00"))
                             </div>
                         </div>

                     @:</li>


                 Next

             </ul>

         </div>
    </div>
    @:</div>
End Using

<!------------------------------------------------------------------------------------------------------------------------------>
<!-- Modal DATOS CREDITICIOS-->
<div class="modal fade" id="myModal" role="dialog">
    <div class="modal-dialog">
        <!-- Modal content-->
        <div class="modal-content">
            <div class="modal-header">
                @*<h4><span class="glyphicon glyphicon-credit-card"></span> Datos Crediticios</h4>*@
                @*<button type="button" class="close" data-dismiss="modal">&times;</button>*@
                <div class="form-group">
                    <label for="campo0"><span class="glyphicon glyphicon-user"></span> Cliente : </label>
                    <label class="control-label" id="lblKUNNR"></label>
                </div>
                <div class="form-group">
                    <label for="campo9"><span class="glyphicon glyphicon-th-list"></span> Area CC : </label>
                    <label class="control-label" id="lblKKBER"></label>
                </div>
            </div>
            <div class="modal-body">
                <form role="form">
                    <div class="form-group">
                        <label for="campo1"><span class="glyphicon glyphicon-home"></span> Sucursal : </label>
                        <label class="control-label" id="lblVKORG"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo2"><span class="glyphicon glyphicon-map-marker"></span> Canal : </label>
                        <label class="control-label" id="lblVTWEG"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo3"><span class="glyphicon glyphicon-calendar"></span> Fecha : </label>
                        <label class="control-label" id="lblCMNGV"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo4"><span class="glyphicon glyphicon-usd"></span> Limite Crédito : </label>
                        <label class="control-label" id="lblKLIMK"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo5"><span class="glyphicon glyphicon-signal"></span> Días de Mora maximo en un documento : </label>
                        <label class="control-label" id="lblZZDEMORA_HIGH"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo6"><span class="glyphicon glyphicon-file"></span> Total Créditos : </label>
                        <label class="control-label" id="lblSKFOR"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo7"><span class="glyphicon glyphicon-file"></span> Valor documentos vencidos : </label>
                        <label class="control-label" id="lblZZDOC_VENC"></label>
                    </div>
                    <div class="form-group">
                        <label for="campo8"><span class="glyphicon glyphicon-upload"></span> Agotamiento futuro : </label>
                        <label class="control-label" id="lblZZAGOT_FUT"></label>
                    </div>
                    <div class="form-group">
                        <label for="campoA"><span class="glyphicon glyphicon-time"></span> Días Promedio de cobro : </label>
                        <label class="control-label" id="lblZZDIAPROM_COBRO"></label>
                    </div>
                    <div class="form-group">
                        <label for="campoB"><span class="glyphicon glyphicon-time"></span> Condición de Pago : </label>
                        <label class="control-label" id="lblZTERM"></label>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="submit" class="btn btn-danger btn-default pull-left" data-dismiss="modal">
                    <span class="glyphicon glyphicon-arrow-left"></span>  Volver
                </button>
            </div>
        </div>
    </div>
</div>

<!------------------------------------------------------------------------------------------------------------------------------>
<!-- Modal RESULTADOS LIBERACION-->
<div class="modal fade" id="retLIB" role="dialog">
    <div class="modal-dialog">
        <!-- Modal content-->
        <div class="modal-content">
            <div class="modal-header">
                @*<button type="button" class="close" data-dismiss="modal">&times;</button>*@
                <h2><span class="glyphicon glyphicon-file"></span> Resultados Liberación</h2>
                @*<label class="control-label" id="lblVBELN"></label>*@
            </div>
            <div class="modal-body">
                <form role="form">
                    <div class="form-group">
                        <label for="campo1"><span class="glyphicon glyphicon-list-alt"></span> Texto : </label>
                        <label class="control-label" id="lblTEXTO"> Resultado :</label>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button type="submit" class="btn btn-danger btn-default pull-left" data-dismiss="modal">
                    <span class="glyphicon glyphicon-arrow-left"></span>  Volver
                </button>
            </div>
        </div>
    </div>
</div>

@SECTION SCRIPTS
    @Scripts.Render("~/bundles/jqueryval")

    <script type="text/javascript">

        function Alternar(status) {
            $("#linea input").each(function () {
                $(this).prop("checked", status);
            });
        }

        $(document).ready(function () {

            var checkAllBox = $("#selectall");
            checkAllBox.prop('checked', true);

            checkAllBox.click(function () {
                var status = checkAllBox.prop('checked');
                Alternar(status);
            });
        });
    </script>
    <script>

        $(".ui-btn").on("click", function () {

            var row = $(this).closest('.list-group-item');
            var pvbeln = row.find('.pvbeln').val();
            var ptexto = row.find('.texto').val();
            $.ajax({
                url: "/LiberarPedidos/Obtener_Factura/" + pvbeln,
                cache: false
            }).done(function (data) {
                $('#lblKUNNR').text(data[0].KUNNR);
                $('#lblKKBER').text(data[0].KKBER);
                $('#lblVKORG').text(data[0].VKORG);
                $('#lblVTWEG').text(data[0].VTWEG);
                $('#lblCMNGV').text(data[0].CMNGV);
                $('#lblVBELN').text(data[0].VBELN);
                $('#lblTEXTO').text(ptexto);
                $('#lblKLIMK').text(parseFloat(data[0].KLIMK, 10).toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + ' ' + data[0].WAERS);
                $('#lblZZDEMORA_HIGH').text(data[0].ZZDEMORA_HIGH);
                $('#lblZZDIAPROM_COBRO').text(data[0].ZZDIAPROM_COBRO);
                $('#lblZZDOC_VENC').text(parseFloat(data[0].ZZDOC_VENC, 10).toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + ' ' + data[0].WAERS);
                $('#lblSKFOR').text(parseFloat(data[0].SKFOR, 10).toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString() + ' ' + data[0].WAERS);
                $('#lblZZAGOT_FUT').text(data[0].ZZAGOT_FUT + ' %');
                $('#lblZTERM').text(data[0].ZTERM);
            });
        });
    </script>

    <script type="text/javascript"
            src="@Url.Content("~/Scripts/spin.min.js")"></script>
    <script type="text/javascript">
        $(function () {
            $("#bttRelease").click(function () {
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
        $(function () {
            $("#bttReject").click(function () {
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
    <script src="~/Scripts/jquery-ui-1.12.1.min.js"></script>

END SECTION
