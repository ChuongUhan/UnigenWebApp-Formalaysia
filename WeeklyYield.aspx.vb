
Partial Class WeeklyYield
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load




        Dim SDate As String = Session("Sdate")
        Dim EDate As String = Session("Edate")
        ViewState("SDate") = SDate
        ViewState("EDate") = EDate
        ViewState("ProcessID") = Session("ProcessID")
        lblYield.Text = Session("Process") & " Weekly Yield Report"
        ViewState("Process") = Session("Process")
        ''= lblStart.Text = CType(Pub.Weeknumber_Entire4DayWeekRule(CType(SDate, Date)), String) + "-" + CType(SDate, Date).Year.ToString

        lblStart.Text = CType(SDate, Date).Year.ToString + "W" + Pub.GetWeekNo(SDate).ToString

        lblEnd.Text = CType(EDate, Date).Year.ToString + "W" + Pub.GetWeekNo(EDate).ToString





        Dim dsAssemblyYielySumWeek As System.Data.DataSet
        dsAssemblyYielySumWeek = RPT.GetAssemblyYieldSumWeek(Session("Sdate"), Session("Edate"), Session("ProcessID"))
        Dim myDataTable As System.Data.DataTable

        ViewState("dsAssemblyYielySumWeek") = dsAssemblyYielySumWeek.Tables(0)
        myDataTable = dsAssemblyYielySumWeek.Tables(0)
        Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
      




        GridView1.DataSource = myDataTable
        GridView1.DataBind()

        Dim dsWeeklyYiely As System.Data.DataSet
        dsWeeklyYiely = RPT.GetWeekYielyRow(Session("Sdate"), Session("Edate"), Session("ProcessID"))
        DataListYield.DataSource = dsWeeklyYiely.Tables("WeeklyYielyRow")
        DataListYield.DataBind()
        Image1.ImageUrl = "~/WeeklyYieldChart.aspx"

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
            myLink.NavigateUrl = "WeeklyRangeAssemblyCrossDefect.aspx?ID=" & AssemblyNO & "^" & Customer & "^" & ViewState("SDate") & "^" & ViewState("EDate") & "^" & ViewState("ProcessID") & "^" & myPqty & "^" & myFQty & "^"

        End If
    End Sub



    Protected Sub DataListYield_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataListItemEventArgs) Handles DataListYield.ItemDataBound
        If (e.Item.ItemType = ListItemType.Item) Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim WeekName As String = e.Item.DataItem("YWeek")
            myLink = CType(e.Item.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "AssemblyYieldInAWeek.aspx?ID=" & WeekName & "^" & ViewState("ProcessID") & "^" & ViewState("Process") & "^"
            ''myLink.NavigateUrl = "AssemblyYieldInAMonth.aspx?ID=" & SDate & "^" & EDate & 
        End If
    End Sub

    'Private Function ConvertSortDirectionToSql(ByVal sortDirection As SortDirection) As String
    '    Dim newSortDirection As String = String.Empty
    '    Select Case (sortDirection)
    '        Case sortDirection.Ascending
    '            newSortDirection = "ASC"
    '        Case sortDirection.Descending
    '            newSortDirection = "DESC"
    '    End Select
    '    Return newSortDirection
    'End Function

    'Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging



    '    GridView1.DataSource = CType(ViewState("dsAssemblyYielySumWeek"), System.Data.DataTable)
    '    GridView1.PageIndex = e.NewPageIndex
    '    GridView1.DataBind()
    'End Sub





    'Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
    '    If IsPostBack Then

    '        Dim MydataTable As System.Data.DataTable = CType(ViewState("dsAssemblyYielySumWeek"), System.Data.DataTable)

    '        'If (MydataTable <> NULL) Then

    '        Dim dataView As System.Data.DataView = New System.Data.DataView(MydataTable)

    '        dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)

    '        GridView1.DataSource = dataView

    '        GridView1.DataBind()

    '    End If

    'End Sub
End Class
