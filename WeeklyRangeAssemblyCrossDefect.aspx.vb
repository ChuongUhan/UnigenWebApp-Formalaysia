
Partial Class WeeklyRangeAssemblyCrossDefect
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Input As String = Request.QueryString("ID")

        Dim Myarry() As String
        Myarry = Input.Split("^")
        Dim AssemblyNO As String = Myarry(0)
        Dim Customer As String = Myarry(1)
        'Dim ProcessID As Integer = Myarry(2)
        Dim Sdate As String = Myarry(2)

        Dim Edate As String = Myarry(3)
        Dim ProcessID As Integer = Myarry(4)
        Dim PassQty As Integer = Myarry(5)
        Dim FailQty As Integer = Myarry(6)

        lblPass.Text = PassQty
        lblFail.Text = FailQty
        lblDefect.Text = "Weekly Assembly Defect Counts"
        lblCustomer.Text = Customer
        lblAssy.Text = AssemblyNO
        lblYield.Text = FormatPercent(PassQty / (PassQty + FailQty))
        ' lblStart.Text = CType(Sdate, Date).Year.ToString + "W" + Pub.GetWeekNo(Sdate).ToString

        ' lblEnd.Text = CType(Edate, Date).Year.ToString + "W" + Pub.GetWeekNo(Edate).ToString
        lblRange.Text = "From " & CType(Sdate, Date).Year.ToString + "W" + Pub.GetWeekNo(Sdate).ToString & " To " & CType(Edate, Date).Year.ToString + "W" + Pub.GetWeekNo(Edate).ToString
        '' myLink.NavigateUrl = "MonthRangeAssemblyCrossDefect.aspx?ID=" & AssemblyNO & "^" & Customer & "^"

        Dim dsAssemblyCrossDefect As System.Data.DataSet

        ''  dsAssemblyCrossDefect = RPT.GetAssemblyDefectCrossMonthRange(Sdate, Edate, ProcessID, AssemblyNO)

        dsAssemblyCrossDefect = RPT.GetAssemblyDefectCrossWeekRange(Sdate, Edate, ProcessID, AssemblyNO)

        GvAssemblyCrossDefect.DataSource = dsAssemblyCrossDefect.Tables(0)

        GvAssemblyCrossDefect.DataBind()
        Image1.ImageUrl = "DefectBarChartAssemblyWeekly.aspx?BarID=" & Sdate & "^" & Edate & "^" & ProcessID & "^" & AssemblyNO & "^"
    End Sub
End Class
