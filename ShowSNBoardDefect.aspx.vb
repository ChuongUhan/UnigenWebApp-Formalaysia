
Partial Class ShowSNBoardDefect
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Input As String = Request.QueryString("ID")



        FillGV(Input)
    End Sub
    Private Sub FillGV(ByVal SN As String)
        Try
            Dim dsCurrentBoardPassFailStatus As System.Data.DataSet
            dsCurrentBoardPassFailStatus = BoardSNBarcode.GetdsBoardPassFailStatus(SN)
            GV.DataSource = dsCurrentBoardPassFailStatus.Tables(0)
            GV.DataBind()
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub
End Class
