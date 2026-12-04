
Partial Class frmFaWO
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim MdsFAInventorySummary As System.Data.DataSet
        MdsFAInventorySummary = FALabDB.dsFAInventorySummary(txtWO.Text)
        Dim myDataTable As System.Data.DataTable
        myDataTable = MdsFAInventorySummary.Tables(0)
        Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
        ViewState("FAInventorySummary") = myDataTable
        GVFaSummary.DataSource = mydataView
        GVFaSummary.DataBind()
    End Sub

    Protected Sub GVFaSummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVFaSummary.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myWO As String = e.Row.DataItem("WO")
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "frmFASummaryDetail.aspx?ID=" & myWO



            Dim myBalance As String = e.Row.DataItem("Balance")

            If myBalance <> 0 Then

                Dim myLink2 As New System.Web.UI.WebControls.HyperLink

                myLink2 = CType(e.Row.FindControl("HyperLink2"), System.Web.UI.WebControls.HyperLink)
                myLink2.NavigateUrl = "FABalancedSN.aspx?ID=" & myWO

            End If

        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click

    End Sub
End Class
