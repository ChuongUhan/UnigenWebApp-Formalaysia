
'Partial Class ErrorPage
'    Inherits System.Web.UI.Page

'    Protected Sub Page_Load(ByVal sender As Object,
'            ByVal e As System.EventArgs) Handles Me.Load
'        'If Not IsPostBack Then
'        '    Dim ex As Exception = Session("Exception")
'        '    lblError.Text = ex.Message
'        'End If

'        Dim ex As Exception = Server.GetLastError()
'        Session("Exception") = ex
'        Response.Redirect("ErrorPage.aspx")

'    End Sub
'    Protected Sub Page_Error(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Error
'        Response.Clear()
'        Response.Write("<pre>Error inside ErrorPage.aspx</pre>")
'        Server.ClearError()
'    End Sub
'    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
'        Dim ex As Exception = Server.GetLastError()

'        If Request.Url.AbsolutePath.ToLower().Contains("errorpage.aspx") Then
'            Server.ClearError()
'            Response.Write("<pre>ErrorPage.aspx itself failed.</pre>")
'            Return
'        End If

'        Session("Exception") = ex
'        Server.ClearError()
'        Response.Redirect("~/ErrorPage.aspx", False)
'        Context.ApplicationInstance.CompleteRequest()
'    End Sub

'End Class
Partial Class ErrorPage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object,
                            ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim ex As Exception = TryCast(Session("Exception"), Exception)

            Response.Write("<pre style='color:red'>")

            If ex IsNot Nothing Then
                Response.Write(Server.HtmlEncode(ex.ToString()))
            Else
                Response.Write("No exception found in Session.")
            End If

            Response.Write("</pre>")
        End If

    End Sub

End Class