
Partial Class MonthRangeAssemblyCrossDefect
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
        lblDefect.Text = "Assembly Defect Counts"
        lblCustomer.Text = Customer
        lblAssy.Text = AssemblyNO
        lblYield.Text = FormatPercent(PassQty / (PassQty + FailQty))

        lblRange.Text = "From " & MonthName(Month(Sdate)) + "-" + CType(Sdate, Date).Year.ToString & " To " & MonthName(Month(Edate)) + "-" + CType(Edate, Date).Year.ToString
        '' myLink.NavigateUrl = "MonthRangeAssemblyCrossDefect.aspx?ID=" & AssemblyNO & "^" & Customer & "^"

        Dim dsAssemblyCrossDefect As System.Data.DataSet

        dsAssemblyCrossDefect = RPT.GetAssemblyDefectCrossMonthRange(Sdate, Edate, ProcessID, AssemblyNO)
        GvAssemblyCrossDefect.DataSource = dsAssemblyCrossDefect.Tables(0)

        GvAssemblyCrossDefect.DataBind()
        ' Image1.ImageUrl = "DefectBarChartAssembly.aspx?BarID=" & Sdate & "^" & Edate & "^" & ProcessID & "^" & AssemblyNO & "^"
        Image1.ImageUrl = "DefectBarChartAssemblyMonthly.aspx?BarID=" & Sdate & "^" & Edate & "^" & ProcessID & "^" & AssemblyNO & "^"


    End Sub

End Class
