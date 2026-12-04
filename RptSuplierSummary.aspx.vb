
Partial Class RptSuplierSummary
    Inherits System.Web.UI.Page




  

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try

            Dim Myarry() As String
            Dim Input As String = Request.QueryString("ID")


            Myarry = Input.Split("^")

            Dim SupplierID As String = Myarry(0)
            Dim Supplier As String = Myarry(1)

            lblFrom.Text = "From " & Session("Sdate") & " To " & Session("Edate")
            '   lblTo.Text = Session("Edate")
            lblSupplier.Text = Supplier

            Dim mdsIncomingSuplierYield As System.Data.DataSet
            mdsIncomingSuplierYield = ReceivingDB.dsIncomingSuplierYield(Session("Sdate"), Session("Edate"), SupplierID)


            lblReceived.Text = mdsIncomingSuplierYield.Tables(0).Rows(0)("TReceivedCnt")
            lblRejected.Text = mdsIncomingSuplierYield.Tables(0).Rows(0)("TRejectedCnt")
            lblSupplierYield.Text = mdsIncomingSuplierYield.Tables(0).Rows(0)("SupplerYield")
            lblAllSupplierYield.Text = mdsIncomingSuplierYield.Tables(0).Rows(0)("OverAllYield")



            Dim mdsIncomingSuplierInfoSummary As System.Data.DataSet
            mdsIncomingSuplierInfoSummary = ReceivingDB.dsIncomingSuplierInfoSummary(Session("Sdate"), Session("Edate"), SupplierID)

            gvSupplierSummaryInfo.DataSource = mdsIncomingSuplierInfoSummary.Tables(0)
            gvSupplierSummaryInfo.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try



    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click

        Response.Redirect("DataHome.aspx", False)


    End Sub

    Protected Sub gvSupplierSummaryInfo_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSupplierSummaryInfo.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            'Dim myProcessID As String = e.Row.DataItem("ProcessID")
            'Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            ''  Dim myPqty As Integer = e.Row.DataItem("TotalPass")
            'Dim myFQty As Integer = e.Row.DataItem("TotalFail")
            'Dim myCustCode As String = e.Row.DataItem("CustomerCode")
            'Dim mySDate As String = Session("Sdate")
            'Dim myEDate As String = Session("EDate")
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            If Not e.Row.DataItem("NCR") Is DBNull.Value Then
                Dim NCR As String = e.Row.DataItem("NCR")


                myLink.NavigateUrl = "http://192.168.1.241/intranet/DCC/ncr/ncrform.cfm?ncrno=" & NCR
            End If



        End If

    End Sub
End Class
