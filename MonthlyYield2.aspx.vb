
Partial Class MonthlyYield2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim SDate As String = Session("Sdate")
        Dim EDate As String = Session("Edate")
        ViewState("SDate") = SDate
        ViewState("EDate") = EDate
        ViewState("ProcessID") = Session("ProcessID")
        lblYield.Text = Session("Process") & " Monthly Yield Report"
        ViewState("Process") = Session("Process")
        lblStart.Text = MonthName(Month(SDate)) + "-" + CType(SDate, Date).Year.ToString
        lblEnd.Text = MonthName(Month(EDate)) + "-" + CType(EDate, Date).Year.ToString

        Dim dsAssemblyYielySumMonth As System.Data.DataSet
        dsAssemblyYielySumMonth = RPT.GeAssemblyYieldSumMonth(Session("Sdate"), Session("Edate"), Session("ProcessID"))
        GridView1.DataSource = dsAssemblyYielySumMonth.Tables(0)
        GridView1.DataBind()

        Dim dsMonthlyYiely As System.Data.DataSet
        dsMonthlyYiely = RPT.GetMonthlyYielyRow(Session("Sdate"), Session("Edate"), Session("ProcessID"))
        DataListYield.DataSource = dsMonthlyYiely.Tables("MonthlyYielyRow")
        DataListYield.DataBind()
        Image1.ImageUrl = "~/YieldChart.aspx"

    End Sub

    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        'If e.Row.RowType = DataControlRowType.Header Then
        '    Dim i As Integer
        '    For i = 0 To e.Row.Cells.Count - 1
        '        Response.Write(e.Row.Cells(i).Text)
        '    Next
        'End If

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            ' Dim myMonth As String = e.Row.DataItem("YMonth")
            Dim Customer As String = e.Row.DataItem("CustomerName")
            Dim myPqty As Integer = e.Row.DataItem("TPass")
            Dim myFQty As Integer = e.Row.DataItem("TFail")
            Dim AssemblyNO As String = e.Row.DataItem("AssemblyNO")

            Dim Mylabel As System.Web.UI.WebControls.Label
            Mylabel = CType(e.Row.FindControl("Label1"), System.Web.UI.WebControls.Label)
            Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


            myLink = CType(e.Row.FindControl("HyperLink2"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "MonthRangeAssemblyCrossDefect.aspx?ID=" & AssemblyNO & "^" & Customer & "^" & ViewState("SDate") & "^" & ViewState("EDate") & "^" & ViewState("ProcessID") & "^" & myPqty & "^" & myFQty & "^"

        End If
    End Sub

   

    Protected Sub DataListYield_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles DataListYield.ItemDataBound
        If (e.Item.ItemType = ListItemType.Item) Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim MonthName As String = e.Item.DataItem("YMONTH")
            myLink = CType(e.Item.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "AssemblyYieldInAMonth.aspx?ID=" & MonthName & "^" & ViewState("ProcessID") & "^" & ViewState("Process") & "^"
            ''myLink.NavigateUrl = "AssemblyYieldInAMonth.aspx?ID=" & SDate & "^" & EDate & 
        End If
    End Sub

 
End Class
