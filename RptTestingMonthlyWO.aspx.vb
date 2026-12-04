Imports ExpertChart
Imports System.data
Imports System.Drawing
Partial Class RptTestingMonthlyWO
    Inherits System.Web.UI.Page
    Dim myArray() As Decimal
    Dim PerCnt() As Integer
    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then


            Dim Sdate As String = Request.QueryString("Sdate").ToString
            Dim Edate As String = Request.QueryString("Edate").ToString
            Dim ProcessID As Integer = CType(Request.QueryString("ProcessID"), Integer)
            Dim ProcessType As String = Request.QueryString("Test")
            Dim WO As String = Request.QueryString("Given")

            Dim dsRptWO As System.Data.DataSet
            dsRptWO = TestingBD.GetMonthlyTestingRptWOChart(Sdate, Edate, ProcessID, WO)
            Makrchart(dsRptWO.Tables(0), ProcessType)


            ViewState("CrossTab") = dsRptWO.Tables(1)
            Dim dataView As System.Data.DataView = New System.Data.DataView(dsRptWO.Tables(1))

            'GVWO.DataSource = dataView
            'GVWO.DataBind()



            ReDim myArray(dsRptWO.Tables(1).Columns.Count - 1)
            ReDim PerCnt(dsRptWO.Tables(1).Columns.Count - 1)
            For i As Integer = 0 To dsRptWO.Tables(1).Columns.Count - 1
                myArray(i) = 0.0
                PerCnt(i) = 0
            Next
            GridView1.DataSource = dataView
            GridView1.DataBind()
        End If
    End Sub

    Private Sub Makrchart(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)



        WebChart1.ImagesAutoClean = 1
        WebChart1.Visible = True
        'WebChart1.LicenseKey = "OHmGZgXpeK5baOsRAdOReApNkj8HRyG++my6Jic8nkwFOJPDaVKo3Z22nxMCIQwe"
        WebChart1.ChartType = ChartType.Line3D
        WebChart1.DataSource = DataTable

        WebChart1.BackColor = Color.Transparent
        WebChart1.Border.Size = 0
        WebChart1.Titles.Top.Visible = True
        WebChart1.Titles.Top.Text = "Monthly " & TestType & " WO Yield"
        WebChart1.Titles.Top.Color = Color.Blue
        WebChart1.Titles.Top.Font = New Font("Verdana", 16, FontStyle.Bold)
        WebChart1.Titles.Top.Align = Align.Center

        'WebChart1.Titles.Bottom.Font = New Font("Verdana", 8, FontStyle.Italic)
        'WebChart1.Titles.Bottom.Align = ExpertChart.Align.Right




        '' left title         
        WebChart1.Titles.Left.Visible = True
        WebChart1.Titles.Left.Text = "Yield Percentage"
        WebChart1.Titles.Left.Color = Color.Green
        WebChart1.Titles.Left.Font = New Font("Verdana", 12)

        WebChart1.Titles.Left.Height = 30



        WebChart1.LegendBox.Visible = True
        WebChart1.LegendBox.Font = New System.Drawing.Font("Verdana", 8)
        WebChart1.LegendBox.Color = Color.Black
        WebChart1.LegendBox.BorderSize = 0
        WebChart1.LegendBox.Margins.Top = 30
        WebChart1.LegendBox.Margins.Bottom = 100
        WebChart1.LegendBox.Margins.Left = 0
        WebChart1.LegendBox.Margins.Right = 30

        ' WebChart1.LegendBox.Position = LegendBoxPosition.Bottom


        '' change axis labels color and font   

        WebChart1.Axis.X.LabelsColor = Color.Chocolate
        WebChart1.Axis.Y.LabelsColor = Color.Blue
        WebChart1.Axis.Y.LabelsFont = New Font("Verdana", 9)
        WebChart1.Axis.X.Size = 1
        WebChart1.Axis.X.LabelsFont = New Font("Verdana", 8)
        WebChart1.Axis.Z.LabelsFont = New Font("Verdana", 1.5)


        ''change axis display range   
        WebChart1.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
        WebChart1.Axis.Y.ScaleRange.ValueLow = 90
        WebChart1.Axis.Y.ScaleRange.ValueHigh = 102
        WebChart1.Axis.Y.Size = 1




        WebChart1.Charts3D.RotateAxisX = 120

        WebChart1.Charts3D.RotateAxisY = 10
        WebChart1.Charts3D.RotateAxisZ = 360

        WebChart1.Charts3D.Zoom = 70



    End Sub



    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            For I As Integer = 1 To e.Row.Cells.Count - 2
                If Not String.IsNullOrEmpty(e.Row.Cells(I).Text.ToString) And Single.TryParse(e.Row.Cells(I).Text, 0) Then
                    '   If Decimal.Parse(e.Row.Cells(I).Text.ToString) > 0 Then
                    '  Response.Write(e.Row.Cells(I).Text.ToString & " " & I & "<br />")
                    Dim Percentage As Decimal = Decimal.Parse(e.Row.Cells(I).Text.ToString)
                    myArray(I) += Percentage
                    PerCnt(I) += 1
                End If
            Next

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
            e.Row.Cells(0).Text = "Yield Avg"
            For I As Integer = 1 To e.Row.Cells.Count - 2
                ' e.Row.Cells(0).Text = "Total"
                If PerCnt(I) > 0 Then
                    'Response.Write(PerCnt(I) & " " & I & "<br />")
                    e.Row.Cells(I).Text = String.Format("{0:P}", myArray(I) / (PerCnt(I)) / 100.0)
                End If
            Next
        End If
    End Sub



    'Protected Sub GVWO_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GVWO.Sorting
    '    If IsPostBack Then

    '        Dim MydataTable As System.Data.DataTable = CType(ViewState("Tab"), System.Data.DataTable)

    '        Dim dataView As System.Data.DataView = New System.Data.DataView(MydataTable)

    '        If ViewState("SortDirection") = SortDirection.Ascending Then

    '            e.SortDirection = SortDirection.Descending

    '            ViewState("SortDirection") = e.SortDirection

    '            dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)

    '        Else

    '            e.SortDirection = SortDirection.Ascending

    '            ViewState("SortDirection") = e.SortDirection

    '            dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)

    '        End If

    '        GVWO.DataSource = dataView

    '        GVWO.DataBind()

    '    End If

    'End Sub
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

 
    Protected Sub WebChart1_ChartClick(ByVal sender As Object, ByVal e As ExpertChart.ChartClickEventArgs) Handles WebChart1.ChartClick

    End Sub
End Class
