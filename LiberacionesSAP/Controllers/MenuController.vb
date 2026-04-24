Imports System.Web.Mvc

Namespace Controllers
    <SessionExpireFilter()>
    Public Class MenuController
        Inherits Controller

        Private SAPLogic As New LiberacionesSAP_Services

        ' GET: Menu
        Function Index(model As ResumenPedidos, Optional pRefrescar As Boolean = False) As ActionResult
            Dim sMessage As String = ""
            Dim bSucessfull As Boolean

            If (pRefrescar) Then
                SAPLogic.FREE()
                listadoPEDIDOS.Clear()
                listadoPEDIDOS = SAPLogic.CALL_WS_PEDIDOS_A_LIBERAR(_Credenciales, sMessage, bSucessfull)
            End If

            If (listadoPEDIDOS.Count > 0) Then

                listadoPEDIDOS.RemoveAll(Function(x) x.LIBERADO = True)

                model.Cantidad_Mayoreo = listadoPEDIDOS.Where(Function(x) x.VTWEG = "20").Count
                model.Cantidad_Preventa = listadoPEDIDOS.Where(Function(y) y.VTWEG = "27").Count
                model.Cantidad_Super = listadoPEDIDOS.Where(Function(z) z.VTWEG = "22" Or z.VTWEG = "28" Or z.VTWEG = "29").Count
                model.Cantidad_Otros = listadoPEDIDOS.Where(Function(w) w.VTWEG = "21" Or w.VTWEG = "23" Or w.VTWEG = "24" Or w.VTWEG = "25" Or w.VTWEG = "26" Or w.VTWEG = "30" Or w.VTWEG = "95" Or w.VTWEG = "70").Count
            End If
            Return View(model)
        End Function

        <HttpPost()>
        Function Index(model As ResumenPedidos, action As String) As ActionResult
            Dim intCount As Integer

            Select Case action
                Case "01" ' --> Canal Preventa
                    intCount = listadoPEDIDOS.Where(Function(y) y.VTWEG = "27").Count
                Case "02" ' --> Canal Mayoreo
                    intCount = listadoPEDIDOS.Where(Function(x) x.VTWEG = "20").Count
                Case "03" ' --> Canal Supermercado
                    intCount = listadoPEDIDOS.Where(Function(z) z.VTWEG = "22" Or z.VTWEG = "28" Or z.VTWEG = "29").Count
                Case "04" ' --> Otros Canales
                    intCount = listadoPEDIDOS.Where(Function(w) w.VTWEG = "21" Or w.VTWEG = "23" Or w.VTWEG = "24" Or w.VTWEG = "25" Or w.VTWEG = "26" Or w.VTWEG = "30" Or w.VTWEG = "95" Or w.VTWEG = "70").Count
            End Select

            If (intCount > 0) Then
                Return RedirectToAction("PBO_LIBERAR", "LiberarPedidos", New With {.pCANAL = action})
            Else
                Return View(model)
            End If
        End Function
    End Class
End Namespace