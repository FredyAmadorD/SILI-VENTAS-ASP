Imports System.Web.Mvc


Namespace Controllers
    Public Class LogInController
        Inherits Controller

        Private SAPLogic As New LiberacionesSAP_Services

        ' GET: LogIn
        Function Show(Optional pEXIT As Boolean = False) As ActionResult
            If (pEXIT) Then
                SAPLogic.FREE()
                _Credenciales = Nothing
                listadoPEDIDOS.Clear()
                listadoPEDIDOS = Nothing
            End If
            Return View()
        End Function

        <HttpPost()>
        Function Show(pCREDENCIALES As Credenciales) As ActionResult

            Dim sMessage As String = ""
            Dim bSucessfull As Boolean

            _Credenciales = New Credenciales
            listadoPEDIDOS = New List(Of PedidoVenta)
            listadoPEDIDOS = SAPLogic.CALL_WS_PEDIDOS_A_LIBERAR(pCREDENCIALES, sMessage, bSucessfull)

            If (bSucessfull) Then
                _Credenciales = pCREDENCIALES
                Return RedirectToAction("Index", "Menu")
            Else
                ModelState.AddModelError("PasswordSAP", sMessage)
                Return View()
            End If

        End Function
    End Class
End Namespace