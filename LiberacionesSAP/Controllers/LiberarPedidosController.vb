Imports System.Web.Mvc

Namespace Controllers
    <SessionExpireFilter()>
    Public Class LiberarPedidosController
        Inherits Controller

        Public modelFilter As IList(Of PedidoVenta)
        Private SAPLogic As LiberacionesSAP_Services

        ' GET: LiberarPedidos
        Function PBO_LIBERAR(pCANAL As String) As ActionResult

            Select Case pCANAL
                Case "01" ' --> Canal Preventa
                    modelFilter = listadoPEDIDOS.Where(Function(y) y.VTWEG = "27").ToList.OrderBy(Function(a) a.VBELN).ToList
                Case "02" ' --> Canal Mayoreo
                    modelFilter = listadoPEDIDOS.Where(Function(x) x.VTWEG = "20").ToList.OrderBy(Function(a) a.VBELN).ToList
                Case "03" ' --> Canal Supermercado
                    modelFilter = listadoPEDIDOS.Where(Function(z) z.VTWEG = "22" Or z.VTWEG = "28" Or z.VTWEG = "29").ToList.OrderBy(Function(a) a.VBELN).ToList
                Case "04" ' --> Otros Canales
                    modelFilter = listadoPEDIDOS.Where(Function(w) w.VTWEG = "21" Or w.VTWEG = "23" Or w.VTWEG = "24" Or w.VTWEG = "25" Or w.VTWEG = "26" Or w.VTWEG = "30" Or w.VTWEG = "95" Or w.VTWEG = "70").ToList.OrderBy(Function(a) a.VBELN).ToList
            End Select

            Return View(modelFilter)

        End Function

        <HttpPost()>
        Function PAI_LIBERAR(action As String, bConfirmar As Boolean, Model As List(Of PedidoVenta)) As ActionResult
            Dim results As New List(Of ResultRelease)
            Dim intCountRelease As Integer
            Dim strMSG As String = ""
            Dim bLibAut As Boolean = False

            ModelState.Clear()

            SAPLogic = New LiberacionesSAP_Services

            If (bConfirmar = True) Then
                intCountRelease = Model.Where(Function(x) x.MARCAR = True And x.LIBERADO = False).Count
                If (intCountRelease > 0) Then
                    results = SAPLogic.LIBERAR_LISTA_PEDIDOS(action, intCountRelease, _Credenciales, Model, strMSG)

                    For Each pedidoresultado As ResultRelease In results
                        bLibAut = False
                        If (pedidoresultado.AUTORIZADO = "X" Or pedidoresultado.LIBERADO = "X") Then
                            bLibAut = True
                        End If

                        ' --> Por cada pedido devuelto, se busca el Pedido y se actualiza el valor Liberado
                        For Each pedidoModel As PedidoVenta In Model.Where(Function(x) x.VBELN = pedidoresultado.VBELN)
                            pedidoModel.LIBERADO = bLibAut
                            pedidoModel.MARCADO = True
                            pedidoModel.TEXTO = pedidoresultado.MSG
                        Next
                        ' --> Por cada pedido devuelto, se busca el Pedido y se actualiza el valor Liberado en Model Maestro
                        For Each pedidoModel As PedidoVenta In listadoPEDIDOS.Where(Function(x) x.VBELN = pedidoresultado.VBELN)
                            pedidoModel.LIBERADO = bLibAut
                            pedidoModel.MARCADO = True
                            pedidoModel.MARCAR = True
                            pedidoModel.TEXTO = pedidoresultado.MSG
                        Next
                    Next

                    ' --> Hago esto porque el campo MARCAR del modelo no se llena cuando deshabilito el campo Marcar
                    For Each pedidoMaster As PedidoVenta In listadoPEDIDOS.Where(Function(x) x.MARCADO = True)
                        For Each Pedido As PedidoVenta In Model.Where(Function(y) y.VBELN = pedidoMaster.VBELN)
                            Pedido.MARCADO = pedidoMaster.MARCADO
                            Pedido.MARCAR = pedidoMaster.MARCAR
                            Pedido.TEXTO = pedidoMaster.TEXTO
                        Next
                    Next

                End If
            End If
            Return View("PBO_LIBERAR", Model)
        End Function

        Function Obtener_Factura(id As String) As JsonResult
            Dim r As JsonResult
            r = Json(listadoPEDIDOS.Where(Function(x) x.VBELN = id).ToList, JsonRequestBehavior.AllowGet)
            Return r
        End Function

    End Class
End Namespace