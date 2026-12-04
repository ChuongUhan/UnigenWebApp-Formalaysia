
Partial Class frmFASummaryDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try


       

            'Dim Input As String = Session("WO").ToString
            Dim Input As String = UCase(Request.QueryString("id"))

            Dim mdsFAInventorySummaryDetail As System.Data.DataSet
            ' mdsFAInventorySummaryDetail = FALabDB.dsFAInventorySummaryDetail(Input)



            mdsFAInventorySummaryDetail = FALabDB.dsFALevel1InventoryDetail(Input)
            Dim myDataTable As System.Data.DataTable
            myDataTable = mdsFAInventorySummaryDetail.Tables(0)
            Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
            ViewState("FAReturnDetails") = myDataTable
            GVFAReturnedDetail.DataSource = mydataView
            GVFAReturnedDetail.DataBind()



            Dim myDataTable2 As System.Data.DataTable
            myDataTable2 = mdsFAInventorySummaryDetail.Tables(1)
            Dim mydataView2 As System.Data.DataView = New System.Data.DataView(myDataTable2)
            ViewState("FAReceivedDetails") = myDataTable2
            GVFAReceivedDetail.DataSource = mydataView2
            GVFAReceivedDetail.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try

    End Sub

    Protected Sub GVFAReceivedDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVFAReceivedDetail.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try
                Dim myGV As New System.Web.UI.WebControls.GridView
                Dim BatchID As String = e.Row.DataItem("BatchID")
                'Response.Write(BatchID)
                myGV = CType(e.Row.FindControl("GvRecd"), System.Web.UI.WebControls.GridView)
                Dim dsReceivingdetail As System.Data.DataSet
                dsReceivingdetail = FALabDB.GetdsFaReceivedDetail(BatchID)
                myGV.DataSource = dsReceivingdetail.Tables("ReceivedDetail")
                myGV.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Protected Sub GVFAReturnedDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVFAReturnedDetail.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            Try
                Dim myGV As New System.Web.UI.WebControls.GridView
                Dim ReturnID As String = e.Row.DataItem("ReturnLogID")
                myGV = CType(e.Row.FindControl("GvRetn"), System.Web.UI.WebControls.GridView)
                Dim dsReturndetaill As System.Data.DataSet
                dsReturndetaill = FALabDB.GetdsFaReturnDetail(ReturnID)
                myGV.DataSource = dsReturndetaill.Tables(0)
                myGV.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub
End Class
