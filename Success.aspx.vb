
Partial Class Success
    Inherits System.Web.UI.Page

   

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Input As String = Request.QueryString("ID")
        Dim Buffer() As String
        Buffer = Input.Split("^")
        Response.Redirect(Buffer(1) & "?user=" & Buffer(0), False)
    End Sub

    Protected Sub ImageButton1_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImageButton1.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
