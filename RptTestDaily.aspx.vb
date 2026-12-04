
Partial Class RptTestDaily
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim Sdate As String = Request.QueryString("Sdate")

        Dim Edate As String = Request.QueryString("Edate")

        Dim WO As String = Request.QueryString("WO")

        Dim ProcessID As Integer = Request.QueryString("ProcessID")

        ViewState("Sdate") = Sdate

        ViewState("Edate") = Edate


        ViewState("WO") = WO


        ViewState("ProcessID") = ProcessID


        lblTimeRange.Text = "From " + Sdate + " To " + Edate

        lblCustomer.Text = Request.QueryString("Cust")
        lblAssy.Text = Request.QueryString("Assy")
        
        lblControlPoint.Text = Request.QueryString("Process")
        lnkWo.Text = WO
        lblQty.Text = Request.QueryString("Qty")

        lblRpt.Text = lblControlPoint.Text & " Daily Yield Report"


        Image1.ImageUrl = "TestYieldDayBarChart.aspx?Sdate=" & Sdate & "&Edate=" & Edate & "&WO=" & WO & "&ProcessID=" & ProcessID
        
        Dim m_dsDDC As System.Data.DataSet

        m_dsDDC = RPT.GetdsDailyTestYield(Sdate, Edate, WO, ProcessID)
        GDV.DataSource = m_dsDDC.Tables(0)
        GDV.DataBind()
    End Sub

    Protected Sub lnkWo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkWo.Click
        Response.Redirect("TestingDetail.aspx?Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate") & "&WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID"), False)

    End Sub
End Class
