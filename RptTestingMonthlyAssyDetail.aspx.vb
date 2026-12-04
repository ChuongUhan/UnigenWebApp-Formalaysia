Imports ExpertChart
Imports System.data
Imports System.Drawing
Partial Class RptTestingMonthlyAssyDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim Sdate As String = Request.QueryString("Sdate").ToString
        ViewState("Sdate") = Sdate
        Dim Edate As String = Request.QueryString("Edate").ToString
        ViewState("Edate") = Edate
        Dim ProcessID As Integer = CType(Request.QueryString("ProcessID"), Integer)
        ViewState("ProcessID") = ProcessID
        Dim ProcessType As String = Request.QueryString("TestType")

        ViewState("Test") = ProcessType


        ViewState("Assy") = Request.QueryString("Assy").ToString

        ' myLink.NavigateUrl = "RptAssemblyWeek.aspx?Assy=" & myAssyNo & "&ProcessID=" & ViewState("ProcessID") & "&Sdate=" & ViewState("Sdate") & "&Edate=" & ViewState("Edate")

        Dim ds As System.Data.DataSet
        ds = TestingBD.GetMonthlyTestingRpt2AssyChart(ViewState("Sdate"), ViewState("Edate"), ViewState("ProcessID"), ViewState("Assy"))
        Makrchart(ds.Tables(0), ViewState("Test"))

        GV.DataSource = ds.Tables(1)
        GV.DataBind()

    End Sub

    Private Sub Makrchart(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)
        WebChart1.ImagesAutoClean = 1
        WebChart1.Visible = True
        WebChart1.ChartType = ChartType.Line
        WebChart1.DataSource = DataTable

        WebChart1.BackColor = Color.Transparent

        WebChart1.Titles.Top.Visible = True
        WebChart1.Titles.Top.Text = "Monthly " & TestType & " Assembly Yield"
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
        WebChart1.LegendBox.BorderSize = 1
        WebChart1.LegendBox.Margins.Top = 30
        WebChart1.LegendBox.Margins.Bottom = 200
        WebChart1.LegendBox.Margins.Left = 0
        WebChart1.LegendBox.Margins.Right = 30

        ' WebChart1.LegendBox.Position = LegendBoxPosition.Bottom


        '' change axis labels color and font   


        WebChart1.Axis.X.LabelsColor = Color.Chocolate
        WebChart1.Axis.Y.LabelsColor = Color.Blue
        WebChart1.Axis.Y.LabelsFont = New Font("Verdana", 9)
        WebChart1.Axis.X.LabelsFont = New Font("Verdana", 9)
        WebChart1.Axis.X.Size = 1
        WebChart1.Axis.Y.Size = 1



        ''change axis display range   
        WebChart1.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
        WebChart1.Axis.Y.ScaleRange.ValueLow = 40
        WebChart1.Axis.Y.ScaleRange.ValueHigh = 102


    End Sub
End Class
