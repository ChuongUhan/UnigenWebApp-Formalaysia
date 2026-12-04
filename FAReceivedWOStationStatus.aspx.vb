
Partial Class FAReceivedWOStationStatus



    Inherits System.Web.UI.Page

    'Protected Sub GVFAReceivedDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVFAReceivedDetail.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Try
    '            Dim myGV As New System.Web.UI.WebControls.GridView
    '            Dim BatchID As String = e.Row.DataItem("BatchID")
    '            'Response.Write(BatchID)
    '            myGV = CType(e.Row.FindControl("GvRecd"), System.Web.UI.WebControls.GridView)
    '            Dim dsReceivingdetail As System.Data.DataSet
    '            dsReceivingdetail = FALabDB.GetdsFaReceivedDetail(BatchID)
    '            myGV.DataSource = dsReceivingdetail.Tables("ReceivedDetail")
    '            myGV.DataBind()
    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try

    '    End If
    'End Sub

 
    'Protected Sub GVFAReturnedDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVFAReturnedDetail.RowDataBound

    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Try
    '            Dim myGV As New System.Web.UI.WebControls.GridView
    '            Dim ReturnID As String = e.Row.DataItem("ReturnLogID")
    '            myGV = CType(e.Row.FindControl("GvRetn"), System.Web.UI.WebControls.GridView)
    '            Dim dsReturndetaill As System.Data.DataSet
    '            dsReturndetaill = FALabDB.GetdsFaReturnDetail(ReturnID)
    '            myGV.DataSource = dsReturndetaill.Tables(0)
    '            myGV.DataBind()
    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try

    '    End If
    'End Sub

   
    Protected Sub GVFAReceived_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles GVFAReceived.Load
        Try



            Dim Input As String = UCase(Request.QueryString("id"))
            Dim IDlist() As String

            IDlist = Input.Split("^")
       
            Dim mdsGVFAReceived As System.Data.DataSet

            mdsGVFAReceived = FALabDB.dsFASReceivedWOStationStatus(IDlist(0), IDlist(1))
            Dim myDataTable As System.Data.DataTable
            myDataTable = mdsGVFAReceived.Tables(0)
            Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
            ViewState("FASReceivedWOStationStatus") = myDataTable
            GVFAReceived.DataSource = mdsGVFAReceived.Tables("FASReceivedWOStationStatus")
            GVFAReceived.DataBind()




        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx")
        End Try

    End Sub



    Protected Sub GVFAReceived_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVFAReceived.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Try
                Dim myLink As New System.Web.UI.WebControls.HyperLink
                Dim SN As String = e.Row.DataItem("SN")
                Dim BatchID As String = e.Row.DataItem("BatchID")

                myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
                myLink.NavigateUrl = "FASNDebuglog.aspx?ID=" & SN & "^" & BatchID

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
