
Partial Class RptFADebugLogDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            Dim Myarry() As String
            Dim Input As String = Request.QueryString("ID")


            Myarry = Input.Split("^")

            Dim BatchID As String = Myarry(0)
            Dim WO As String = Myarry(1)
            Dim AssyNo As String = Myarry(2)

            Dim dsFaLabDebuglog As System.Data.DataSet
            dsFaLabDebuglog = TestingBD.GetFaLabDebuglog("", BatchID, "OR")
            lblWo.Text = dsFaLabDebuglog.Tables(0).Rows(0)("WO")

            lblBatchID.Text = dsFaLabDebuglog.Tables(0).Rows(0)("BatchID")
            lblAssy.Text = dsFaLabDebuglog.Tables(0).Rows(0)("AssemblyNumber")
            lblQty.Text = dsFaLabDebuglog.Tables(0).Rows(0)("Qty")
            lblReceived.Text = dsFaLabDebuglog.Tables(0).Rows(0)("ReceivedFrom")
            lblReceivedDate.Text = dsFaLabDebuglog.Tables(0).Rows(0)("ReceivedDate")
            lblClosedDate.Text = dsFaLabDebuglog.Tables(0).Rows(0)("ClosedDate")
            lblStatus.Text = dsFaLabDebuglog.Tables(0).Rows(0)("Status")
            lblComments.Text = dsFaLabDebuglog.Tables(0).Rows(0)("Comment")


            Dim dslogDetail As System.Data.DataSet
            dslogDetail = FALabDB.dsFADebugLofDetail(BatchID)
            gvFALogDetail.DataSource = dslogDetail.Tables(0)
            gvFALogDetail.DataBind()


        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub
End Class
