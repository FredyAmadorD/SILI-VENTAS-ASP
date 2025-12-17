'Imports LiberacionesSAP.com.dinant.srvbsapdbprd es la anterior configuración soap que se conectaba a soap
Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Net
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates
Imports LiberacionesSAP.com.dinant.sap.vhdniproci

Public Class LiberacionesSAP_Services
    Sub FREE()
        HttpContext.Current.Session("SAPUser") = Nothing
    End Sub
    Function CALL_WS_PEDIDOS_A_LIBERAR(ByVal vCREDENCIALES As Credenciales, ByRef pMSG As String, ByRef pExitoso As Boolean) As List(Of PedidoVenta)

        'ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12
        'ServicePointManager.ServerCertificateValidationCallback =
        'Function(sender As Object,
        '     certificate As X509Certificate,
        '     chain As X509Chain,
        '     sslPolicyErrors As SslPolicyErrors) True


        Dim wsLIBERACIONES As New ZWS_LIBERACIONES
        Dim parameterSAP As New ZF_SD_XXXX_PEDIDOS_A_LIBERAR
        Dim respuestaSAP As New ZF_SD_XXXX_PEDIDOS_A_LIBERARResponse
        Dim cr As NetworkCredential

        Dim ListaPedidos As New List(Of PedidoVenta)
        Dim Pedido As PedidoVenta
        Dim intSeparador As Integer
        Dim intLongitud As Integer


        Try
            intSeparador = vCREDENCIALES.UsuarioSAP.IndexOf("\")
            intLongitud = vCREDENCIALES.UsuarioSAP.Length

            cr = New NetworkCredential
            If (intSeparador > 0) Then
                cr.UserName = CStr(vCREDENCIALES.UsuarioSAP.Substring(0, intSeparador))
            Else
                cr.UserName = vCREDENCIALES.UsuarioSAP
            End If
            cr.Password = vCREDENCIALES.PasswordSAP

            wsLIBERACIONES.Credentials = cr

            parameterSAP.PUSER = CStr(IIf(intSeparador > 0, vCREDENCIALES.UsuarioSAP.Substring(intSeparador + 1, intLongitud - intSeparador - 1), vCREDENCIALES.UsuarioSAP)).ToUpper.ToString
            respuestaSAP = wsLIBERACIONES.ZF_SD_XXXX_PEDIDOS_A_LIBERAR(parameterSAP)

            With respuestaSAP
                For i As Integer = 0 To .PPEDIDOS_A_LIBERAR.Count - 1
                    Pedido = New PedidoVenta

                    Pedido.MANDT = .PPEDIDOS_A_LIBERAR(i).MANDT
                    Pedido.KKBER = .PPEDIDOS_A_LIBERAR(i).KKBER
                    Pedido.CMGST = .PPEDIDOS_A_LIBERAR(i).CMGST
                    Pedido.SBGRP = .PPEDIDOS_A_LIBERAR(i).SBGRP
                    Pedido.CMNGV = .PPEDIDOS_A_LIBERAR(i).CMNGV
                    Pedido.KNKLI = .PPEDIDOS_A_LIBERAR(i).KNKLI
                    Pedido.KUNNR = .PPEDIDOS_A_LIBERAR(i).KNKLI & " - " & .PPEDIDOS_A_LIBERAR(i).NAME1
                    Pedido.NAME1 = .PPEDIDOS_A_LIBERAR(i).NAME1
                    Pedido.WAERS = .PPEDIDOS_A_LIBERAR(i).WAERS
                    Pedido.KLIMK = .PPEDIDOS_A_LIBERAR(i).KLIMK
                    Pedido.CTLPC = .PPEDIDOS_A_LIBERAR(i).CTLPC
                    Pedido.GRUPP = .PPEDIDOS_A_LIBERAR(i).GRUPP
                    Pedido.CMFRE = .PPEDIDOS_A_LIBERAR(i).CMFRE
                    Pedido.CMNUP = .PPEDIDOS_A_LIBERAR(i).CMNUP
                    Pedido.VKORG = .PPEDIDOS_A_LIBERAR(i).VKORG
                    Pedido.VTWEG = .PPEDIDOS_A_LIBERAR(i).VTWEG
                    Pedido.SPART = .PPEDIDOS_A_LIBERAR(i).SPART
                    Pedido.VBELN = .PPEDIDOS_A_LIBERAR(i).VBELN
                    Pedido.NETWR = .PPEDIDOS_A_LIBERAR(i).NETWR
                    Pedido.ZZREV_NIV1 = .PPEDIDOS_A_LIBERAR(i).ZZREV_NIV1
                    Pedido.ZZREV_NIV2 = .PPEDIDOS_A_LIBERAR(i).ZZREV_NIV2
                    Pedido.ZZREV_NIV3 = .PPEDIDOS_A_LIBERAR(i).ZZREV_NIV3
                    Pedido.ZZREV_NIV4 = .PPEDIDOS_A_LIBERAR(i).ZZREV_NIV4
                    Pedido.ZZREV_NIV5 = .PPEDIDOS_A_LIBERAR(i).ZZREV_NIV5
                    Pedido.ZZAGOT_FUT = CStr(.PPEDIDOS_A_LIBERAR(i).ZZAGOT_FUT).TrimStart(CType("0", Char)).ToString
                    Pedido.ZZAGOT_FUT = String.Format("{0:n0}", Pedido.ZZAGOT_FUT)
                    Pedido.ZZDOC_VENC = .PPEDIDOS_A_LIBERAR(i).ZZDOC_VENC
                    Pedido.ZZPRC_VENC = CDec(.PPEDIDOS_A_LIBERAR(i).ZZPRC_VENC)
                    Pedido.ZZDEMORA = .PPEDIDOS_A_LIBERAR(i).ZZDEMORA
                    Pedido.ZZDEMORA_HIGH = .PPEDIDOS_A_LIBERAR(i).ZZDEMORA_HIGH
                    Pedido.ZZDIAPROM_COBRO = .PPEDIDOS_A_LIBERAR(i).ZZDIAPROM_COBRO
                    Pedido.ZZTENIA_AUTH = .PPEDIDOS_A_LIBERAR(i).ZZTENIA_AUTH
                    Pedido.MARCAR = CBool(IIf(CStr(.PPEDIDOS_A_LIBERAR(i).MARCAR) = "", False, True))
                    Pedido.SKFOR = CDec(.PPEDIDOS_A_LIBERAR(i).SKFOR)
                    Pedido.ZTERM = .PPEDIDOS_A_LIBERAR(i).ZTERM

                    ListaPedidos.Add(Pedido)
                Next
            End With
            pExitoso = True
            HttpContext.Current.Session.Timeout = 10
            HttpContext.Current.Session("SAPUser") = cr.UserName

        Catch ex As Exception
            Try
                If (TryCast(TryCast(ex, System.Net.WebException).Response, System.Net.HttpWebResponse).StatusCode = Net.HttpStatusCode.Unauthorized) Then
                    pMSG = "Credenciales incorrectas"
                Else
                    pMSG = ex.Message
                End If
            Catch ex2 As Exception
                pMSG = ex.Message
            End Try
            pExitoso = False

        End Try

        Return ListaPedidos

    End Function

    Function LIBERAR_LISTA_PEDIDOS(pAction As String, pCountRelease As Integer, pCredenciales As Credenciales, pListadoAprobado As List(Of PedidoVenta), ByRef pMSG As String) As List(Of ResultRelease)

        Dim wsLIBERACIONES As New ZWS_LIBERACIONES
        Dim parameterSAP As New ZF_SD_XXXX_LIBERACION_PEDIDOS
        Dim respuestaSAP As New ZF_SD_XXXX_LIBERACION_PEDIDOSResponse
        Dim filterPEDIDOS As New List(Of PedidoVenta)

        Dim it_result As New List(Of PedidoVenta)
        Dim wa_result As New PedidoVenta
        Dim it_return As New List(Of ResultRelease)
        Dim wa_return As ResultRelease

        Dim it_A_Liberar As List(Of ZSTR_A_LIBERAR) = New List(Of ZSTR_A_LIBERAR)
        Dim strLIBERAR(pCountRelease - 1) As ZSTR_A_LIBERAR

        Dim cr As NetworkCredential

        Dim intSeparador As Integer
        Dim intLongitud As Integer
        Dim intCount As Integer = 0

        Try
            intSeparador = pCredenciales.UsuarioSAP.IndexOf("\")
            intLongitud = pCredenciales.UsuarioSAP.Length

            cr = New NetworkCredential
            If (intSeparador > 0) Then
                cr.UserName = CStr(pCredenciales.UsuarioSAP.Substring(0, intSeparador))
            Else
                cr.UserName = pCredenciales.UsuarioSAP
            End If
            cr.Password = pCredenciales.PasswordSAP

            wsLIBERACIONES.Credentials = cr

            filterPEDIDOS = pListadoAprobado.Where(Function(X) X.MARCAR = True And X.LIBERADO = False).ToList

            For Each Pedido As PedidoVenta In filterPEDIDOS

                wa_result = listadoPEDIDOS.Where(Function(X) X.VBELN = Pedido.VBELN).Single
                strLIBERAR(intCount) = New ZSTR_A_LIBERAR

                strLIBERAR(intCount).MANDT = wa_result.MANDT
                strLIBERAR(intCount).KKBER = wa_result.KKBER
                strLIBERAR(intCount).CMGST = wa_result.CMGST
                strLIBERAR(intCount).SBGRP = wa_result.SBGRP
                strLIBERAR(intCount).CMNGV = wa_result.CMNGV
                strLIBERAR(intCount).KNKLI = wa_result.KNKLI
                strLIBERAR(intCount).NAME1 = wa_result.NAME1
                strLIBERAR(intCount).WAERS = wa_result.WAERS
                strLIBERAR(intCount).KLIMK = wa_result.KLIMK
                strLIBERAR(intCount).CTLPC = wa_result.CTLPC
                strLIBERAR(intCount).GRUPP = wa_result.GRUPP
                strLIBERAR(intCount).CMFRE = wa_result.CMFRE
                strLIBERAR(intCount).CMNUP = wa_result.CMNUP
                strLIBERAR(intCount).VKORG = wa_result.VKORG
                strLIBERAR(intCount).VTWEG = wa_result.VTWEG
                strLIBERAR(intCount).SPART = wa_result.SPART
                strLIBERAR(intCount).VBELN = wa_result.VBELN
                strLIBERAR(intCount).NETWR = wa_result.NETWR
                strLIBERAR(intCount).ZZREV_NIV1 = wa_result.ZZREV_NIV1
                strLIBERAR(intCount).ZZREV_NIV2 = wa_result.ZZREV_NIV2
                strLIBERAR(intCount).ZZREV_NIV3 = wa_result.ZZREV_NIV3
                strLIBERAR(intCount).ZZREV_NIV4 = wa_result.ZZREV_NIV4
                strLIBERAR(intCount).ZZREV_NIV5 = wa_result.ZZREV_NIV5
                strLIBERAR(intCount).ZZAGOT_FUT = wa_result.ZZAGOT_FUT
                strLIBERAR(intCount).ZZDOC_VENC = wa_result.ZZDOC_VENC
                strLIBERAR(intCount).ZZPRC_VENC = CStr(wa_result.ZZPRC_VENC)
                strLIBERAR(intCount).ZZDEMORA = wa_result.ZZDEMORA
                strLIBERAR(intCount).ZZDEMORA_HIGH = wa_result.ZZDEMORA_HIGH
                strLIBERAR(intCount).ZZDIAPROM_COBRO = wa_result.ZZDIAPROM_COBRO
                strLIBERAR(intCount).ZZTENIA_AUTH = wa_result.ZZTENIA_AUTH
                strLIBERAR(intCount).MARCAR = "X"
                strLIBERAR(intCount).ZTERM = wa_result.ZTERM

                it_A_Liberar.Add(strLIBERAR(intCount))

                intCount = intCount + 1
            Next

            parameterSAP.PUSER = CStr(IIf(intSeparador > 0, pCredenciales.UsuarioSAP.Substring(intSeparador + 1, intLongitud - intSeparador - 1), pCredenciales.UsuarioSAP)).ToUpper.ToString
            parameterSAP.PACTION = pAction
            parameterSAP.PPEDIDOS_A_LIBERAR = it_A_Liberar.ToArray()

            respuestaSAP = wsLIBERACIONES.ZF_SD_XXXX_LIBERACION_PEDIDOS(parameterSAP)

            For intCount = 0 To respuestaSAP.PRESULTADOS.Count - 1
                wa_return = New ResultRelease

                wa_return.MANDT = respuestaSAP.PRESULTADOS(intCount).MANDT
                wa_return.VBELN = respuestaSAP.PRESULTADOS(intCount).VBELN
                wa_return.MSG = respuestaSAP.PRESULTADOS(intCount).MESSAGE
                wa_return.AUTORIZADO = respuestaSAP.PRESULTADOS(intCount).AUTORIZADO
                wa_return.LIBERADO = respuestaSAP.PRESULTADOS(intCount).LIBERADO

                it_return.Add(wa_return)
            Next

        Catch ex As Exception
            Try
                If (TryCast(TryCast(ex, System.Net.WebException).Response, System.Net.HttpWebResponse).StatusCode = Net.HttpStatusCode.Unauthorized) Then
                    pMSG = "Credenciales incorrectas"
                Else
                    pMSG = ex.Message
                End If
            Catch ex2 As Exception
                pMSG = ex.Message
            End Try
        End Try

        Return it_return
    End Function

End Class

Public Class PedidoVenta
    Public Property MANDT As String
    Public Property KKBER As String
    Public Property CMGST As String
    Public Property SBGRP As String
    Public Property CMNGV As String
    Public Property KNKLI As String
    Public Property KUNNR As String
    Public Property NAME1 As String
    Public Property CTLPC As String
    Public Property GRUPP As String
    Public Property CMFRE As String
    Public Property CMNUP As String
    Public Property VKORG As String
    Public Property VTWEG As String
    Public Property SPART As String
    Public Property VBELN As String
    Public Property NETWR As Decimal
    Public Property WAERS As String
    Public Property KLIMK As Decimal
    Public Property ZZREV_NIV1 As String
    Public Property ZZREV_NIV2 As String
    Public Property ZZREV_NIV3 As String
    Public Property ZZREV_NIV4 As String
    Public Property ZZREV_NIV5 As String
    Public Property ZZAGOT_FUT As String
    Public Property ZZDOC_VENC As Decimal
    Public Property ZZPRC_VENC As Decimal
    Public Property ZZDEMORA As Decimal
    Public Property ZZDEMORA_HIGH As Decimal
    Public Property ZZDIAPROM_COBRO As Decimal
    Public Property ZZTENIA_AUTH As String
    Public Property MARCAR As Boolean
    Public Property LIBERADO As Boolean
    Public Property TEXTO As String
    Public Property MARCADO As Boolean
    Public Property SKFOR As Decimal
    Public Property ZTERM As String

End Class

Public Class ResultRelease
    Public Property MANDT As String
    Public Property VBELN As String
    Public Property MSG As String
    Public Property AUTORIZADO As String
    Public Property LIBERADO As String
End Class

Public Class Credenciales

    <Required, StringLength(10), Display(Name:="Usuario")>
    Public Property UsuarioSAP As String

    <Required, DataType(DataType.Password), StringLength(20), Display(Name:="Contraseña")>
    Public Property PasswordSAP As String

End Class

Partial Public Class ResumenPedidos
    Public Overridable Property Cantidad_Preventa As Integer
    Public Property Cantidad_Mayoreo As Integer
    Public Property Cantidad_Super As Integer
    Public Property Cantidad_Otros As Integer

End Class