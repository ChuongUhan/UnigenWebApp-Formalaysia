Imports System.data
Partial Class SerialBoardSelectedSubProcessWIPDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try


            ViewState("WO") = Request.QueryString("WO").Trim
            ViewState("ProcessID") = Request.QueryString("ProcessID").Trim
            ViewState("SubProcess") = Request.QueryString("SubProcess").Trim
            Dim dsWIPMain As DataSet
            dsWIPMain = BoardSNBarcode.dsSNWIPSubDetail(ViewState("WO"), ViewState("ProcessID"), ViewState("SubProcess").ToString.Trim)
            GV.DataSource = dsWIPMain.Tables(0)
            GV.DataBind()
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub GV_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GV.RowDataBound



        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myHlkSubSN As New System.Web.UI.WebControls.HyperLink
            Dim mySubtransID As Integer = e.Row.DataItem("SubTransactionID")

            myHlkSubSN = CType(e.Row.FindControl("HlkSubSN"), System.Web.UI.WebControls.HyperLink)
            myHlkSubSN.NavigateUrl = "SerialBoardSubTransHistory.aspx?SubTransID=" & mySubtransID

            '   mylnkBatchID = CType(e.Row.FindControl("lnkBatchID"), System.Web.UI.WebControls.LinkButton)
            ' mylnkBatchID.PostBackUrl = "SNDebugRpt3.aspx?BatchID=" & myBatchID

        End If
    End Sub
End Class
