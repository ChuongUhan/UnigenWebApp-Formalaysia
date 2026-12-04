Imports System.data
Imports ExpertChart
Imports System.Drawing
Partial Class QcInquryAssyHistory
    Inherits System.Web.UI.Page
    Dim myArray() As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim ProcessID As Integer = Request.QueryString("ProcessID")
        Dim WO As String = Request.QueryString("WO")
        ViewState("ProcessID") = ProcessID
        ViewState("WO") = WO

        Dim ds As DataSet = QCData.dsAssyHistoryCrossTab(WO, ProcessID)
        ReDim myArray(ds.Tables(1).Columns.Count - 1)
        MakrchartTB(ds.Tables(0), "Assembly History")
      
        GVCrosstab.DataSource = ds.Tables(1)

        GVCrosstab.DataBind()
    End Sub
    Private Sub MakrchartTB(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)
        If DataTable.Rows.Count > 0 Then

            WebChartTB.Visible = True
            WebChartTB.ImagesAutoClean = 1
            WebChartTB.ChartType = ChartType.Line
            WebChartTB.DataSource = DataTable
            WebChartTB.DataBind()
            WebChartTB.BackColor = Color.Transparent

            WebChartTB.Titles.Top.Visible = True
            WebChartTB.Titles.Top.Text = TestType
            WebChartTB.Titles.Top.Color = Color.Blue
            WebChartTB.Titles.Top.Font = New Font("Verdana", 16, FontStyle.Bold)
            WebChartTB.Titles.Top.Align = Align.Center

            'WebChartTB.Titles.Bottom.Font = New Font("Verdana", 8, FontStyle.Italic)
            'WebChartTB.Titles.Bottom.Align = ExpertChart.Align.Right


            '' left title         
            WebChartTB.Titles.Left.Visible = True
            WebChartTB.Titles.Left.Text = "Yield Percentage"
            WebChartTB.Titles.Left.Color = Color.Green
            WebChartTB.Titles.Left.Font = New Font("Verdana", 12)

            WebChartTB.Titles.Left.Height = 30



            WebChartTB.LegendBox.Visible = True
            WebChartTB.LegendBox.Font = New System.Drawing.Font("Verdana", 8)
            WebChartTB.LegendBox.Color = Color.Black
            WebChartTB.LegendBox.BorderSize = 0
            WebChartTB.LegendBox.Margins.Top = 100
            WebChartTB.LegendBox.Margins.Bottom = 200
            WebChartTB.LegendBox.Margins.Left = 0
            WebChartTB.LegendBox.Margins.Right = 30

            ' WebChartTB.LegendBox.Position = LegendBoxPosition.Bottom


            '' change axis labels color and font   

            WebChartTB.Axis.Z.LabelsFont = New Font("Verdana", 1)

            WebChartTB.Axis.X.LabelsColor = Color.Chocolate
            WebChartTB.Axis.Y.LabelsColor = Color.Blue
            WebChartTB.Axis.Y.LabelsFont = New Font("Verdana", 9)
            WebChartTB.Axis.X.LabelsFont = New Font("Verdana", 7)
            WebChartTB.Axis.X.Size = 1
            WebChartTB.Axis.Y.Size = 1



            ''change axis display range   
            WebChartTB.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
            WebChartTB.Axis.Y.ScaleRange.ValueLow = 50
            WebChartTB.Axis.Y.ScaleRange.ValueHigh = 102


            WebChartTB.Charts3D.RotateAxisX = 110

            WebChartTB.Charts3D.RotateAxisY = 0
            WebChartTB.Charts3D.RotateAxisZ = 360

            WebChartTB.Charts3D.Zoom = 80
        Else
            WebChartTB.Visible = False
        End If




    End Sub

    Protected Sub GVCrosstab_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVCrosstab.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            For I As Integer = 1 To e.Row.Cells.Count - 1
                If Not String.IsNullOrEmpty(e.Row.Cells(I).Text.ToString) And Integer.TryParse(e.Row.Cells(I).Text, 0) Then
                    Dim Cnt As Integer = Integer.Parse(e.Row.Cells(I).Text.ToString)
                    myArray(I) += Cnt
                End If
            Next

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
            e.Row.Cells(0).Text = "Total:"
            For I As Integer = 1 To e.Row.Cells.Count - 1
                If myArray(I) > 0 Then
                    e.Row.Cells(I).Text = myArray(I)
                End If
            Next
        End If
    End Sub


  
   
End Class
