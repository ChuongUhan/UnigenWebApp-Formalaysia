
Partial Class RptFADebuglog
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Try



            Dim dsFaLabDebuglog As System.Data.DataSet
            dsFaLabDebuglog = TestingBD.GetFaLabDebuglog(txtWO.Text.Trim, txtBatchID.Text.Trim, ddlLogic.SelectedItem.Text)
            gvlog.DataSource = dsFaLabDebuglog.Tables(0)
            gvlog.DataBind()


        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub gvlog_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvlog.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myBatchID As String = e.Row.DataItem("BatchID")
            Dim myAssy As String = e.Row.DataItem("AssemblyNumber")
            Dim MyWo As String = e.Row.DataItem("WO")
            ''  myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & MyWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "RptFADebugLogDetail.aspx?ID=" & myBatchID & "^" & MyWo & "^" & myAssy & "^"


        End If
    End Sub
End Class
