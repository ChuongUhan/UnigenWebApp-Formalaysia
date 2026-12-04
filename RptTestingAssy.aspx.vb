Imports ExpertChart
Imports System.data
Imports System.Drawing
Partial Class RptTestingAssy
    Inherits System.Web.UI.Page

    Dim ds As System.Data.DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim Sdate As String = Request.QueryString("Sdate")
        Dim Edate As String = Request.QueryString("Edate")
        Dim AssyNO As String = Request.QueryString("AssyNO")
        Dim ProcessID As Integer = Request.QueryString("ProcessID")

        ViewState("Sdate") = Sdate
        ViewState("Edate") = Edate
        ViewState("AssyNO") = AssyNO
        ViewState("ProcessID") = ProcessID


        lblTimeRange.Text = "From " + Sdate + " To " + Edate
        lblAssy.Text = AssyNO
        lblControlPoint.Text = Request.QueryString("Process")
        lblRpt.Text = lblControlPoint.Text & " Daily Yield"

        '  Image1.ImageUrl = "DailyAssyTestingYieldChart.aspx?Sdate=" & Sdate & "&Edate=" & Edate & "&AssyNO=" & AssyNO & "&ProcessID=" & ProcessID


        ds = RPT.dsDailyAssyTestYield(Sdate, Edate, ProcessID, AssyNO)
        Dim min As Double = FindMin(ds.Tables(0))
        Makrchart(ds.Tables(0), "Daily Assembly Testing Yield", min - 10)


        GDV.DataSource = ds.Tables(1)
        GDV.DataBind()

    End Sub
    Private Function FindMin(ByVal DataTable As System.Data.DataTable) As Double
        Dim Min As Double = 100

        For I As Integer = 1 To DataTable.Columns.Count - 1
            For J As Integer = 0 To DataTable.Rows.Count - 1
                If DataTable.Rows(J).Item(I) < Min Then
                    Min = DataTable.Rows(J).Item(I)
                End If
            Next
        Next
        Return Min
    End Function
    Private Sub Makrchart(ByVal DataTable As System.Data.DataTable, ByVal Title As String, ByVal MinVal As Integer)
        If DataTable.Rows.Count > 0 Then

            WebChart1.Visible = True
            WebChart1.ImagesAutoClean = 1
            WebChart1.ChartType = ChartType.Line
            WebChart1.DataSource = DataTable
            WebChart1.BackColor = Color.Transparent

            WebChart1.Titles.Top.Visible = False
            ' WebChart1.Titles.Top.Text = Title
            ' WebChart1.Titles.Top.Color = Color.Blue
            ' WebChart1.Titles.Top.Font = New Font("Verdana", 16, FontStyle.Bold)
            ' WebChart1.Titles.Top.Align = Align.Center

            'WebChart1.Titles.Bottom.Font = New Font("Verdana", 8, FontStyle.Italic)
            'WebChart1.Titles.Bottom.Align = ExpertChart.Align.Right


            '' left title         
            WebChart1.Titles.Left.Visible = True
            WebChart1.Titles.Left.Text = "Yield Percentage"
            WebChart1.Titles.Left.Color = Color.Green
            WebChart1.Titles.Left.Font = New Font("Verdana", 12)
            WebChart1.Titles.Left.Color = Color.Transparent

            WebChart1.Titles.Left.Height = 30



            WebChart1.LegendBox.Visible = True
            WebChart1.LegendBox.Font = New System.Drawing.Font("Verdana", 8)
            WebChart1.LegendBox.Color = Color.Black
            WebChart1.LegendBox.BorderSize = 0
            WebChart1.LegendBox.Margins.Top = 100
            WebChart1.LegendBox.Margins.Bottom = 200
            WebChart1.LegendBox.Margins.Left = 0
            WebChart1.LegendBox.Margins.Right = 30

            ' WebChart1.LegendBox.Position = LegendBoxPosition.Bottom


            '' change axis labels color and font   


            WebChart1.Axis.X.LabelsColor = Color.Chocolate
            WebChart1.Axis.Y.LabelsColor = Color.Blue
            WebChart1.Axis.Y.LabelsFont = New Font("Verdana", 9)
            WebChart1.Axis.X.LabelsFont = New Font("Verdana", 7)
            WebChart1.Axis.X.Size = 1
            WebChart1.Axis.Y.Size = 1



            ''change axis display range   
            WebChart1.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
            WebChart1.Axis.Y.ScaleRange.ValueLow = MinVal
            WebChart1.Axis.Y.ScaleRange.ValueHigh = 102


            WebChart1.Charts3D.RotateAxisX = 110

            WebChart1.Charts3D.RotateAxisY = 35
            WebChart1.Charts3D.RotateAxisZ = 360

            WebChart1.Charts3D.Zoom = 80
        Else
            WebChart1.Visible = False
        End If




    End Sub



  


End Class
