
Partial Class once
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Response.Redirect("TestKeyBoardPress.aspx", False)
    End Sub
End Class
