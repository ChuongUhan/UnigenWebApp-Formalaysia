
Partial Class BounceCloseSNDebug
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ViewState("UserID") = Request.QueryString("UserID").Trim
        ViewState("User") = Request.QueryString("User").Trim
        Response.Redirect("CloseSerialBoardDebug.aspx?UserID=" & ViewState("UserID") & "&User=" & ViewState("User"), False)
    End Sub
End Class
