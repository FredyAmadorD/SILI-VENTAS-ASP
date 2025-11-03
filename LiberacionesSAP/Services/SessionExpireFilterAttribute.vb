Public Class SessionExpireFilterAttribute
    Inherits ActionFilterAttribute

    Public Overrides Sub OnActionExecuting(ByVal filterContext As ActionExecutingContext)

        If HttpContext.Current.Session("SAPUser") Is Nothing Then
            _Credenciales = Nothing
            listadoPEDIDOS.Clear()
            listadoPEDIDOS = Nothing
            filterContext.Result = New RedirectToRouteResult(New RouteValueDictionary From {
                {"Controller", "LogIn"},
                {"Action", "Show"}
            })
        End If

        MyBase.OnActionExecuting(filterContext)
    End Sub

End Class
