
Partial Class FirstArticleBounceBack
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Response.Redirect("FirstArticle.aspx", False)
    End Sub
End Class
