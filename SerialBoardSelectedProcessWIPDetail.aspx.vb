Imports System.data
Partial Class SerialBoardSelectedProcessWIPDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

     
            ViewState("WO") = Request.QueryString("WO").Trim
            ViewState("ProcessID") = Request.QueryString("ProcessID").Trim
            Dim dsWIPMain As DataSet
            dsWIPMain = BoardSNBarcode.dsSNWIPDetail(ViewState("WO"), ViewState("ProcessID"))
            GV.DataSource = dsWIPMain.Tables(0)
            GV.DataBind()
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub
End Class
