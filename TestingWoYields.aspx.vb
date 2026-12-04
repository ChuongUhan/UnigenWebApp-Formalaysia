Imports System.Data
Imports ExpertChart

Imports System.Drawing
Partial Class TestingWoYields
    Inherits System.Web.UI.Page

Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then




                Dim WO As String = Request.QueryString("WO").ToString
                Dim ProcessID As Integer = CType(Request.QueryString("ProcessID"), Integer)
                Dim Process As String = Request.QueryString("Process").ToString
                ViewState("WO") = WO
                ViewState("ProcessID") = ProcessID
                Dim dsDailyYields As DataSet = RPT.GetdsWoTestingYileds(WO, ProcessID)
                Dim acct As Single = 0
                For i As Integer = 0 To dsDailyYields.Tables(0).Rows.Count - 1
                    dsDailyYields.Tables(0).Rows(i)("WO Yield") = dsDailyYields.Tables(0).Rows(i)("WO Yield") + acct
                    acct = dsDailyYields.Tables(0).Rows(i)("WO Yield")
                Next

                '  Response.Write(dsDailyYields.Tables(0).Rows.Count)
                ViewState("T") = dsDailyYields.Tables(0)

                Makrchart(dsDailyYields.Tables(0), Process)

            End If

        Catch ex As Exception
            Response.Write(ex.Message)
        End Try



    End Sub

    Public Function RandomNumber(ByVal MaxNumber As Integer, _
        Optional ByVal MinNumber As Integer = 0) As Integer

        'initialize random number generator
        Dim r As New Random(System.DateTime.Now.Millisecond)

        'if passed incorrect arguments, swap them
        'can also throw exception or return 0

        If MinNumber > MaxNumber Then
            Dim t As Integer = MinNumber
            MinNumber = MaxNumber
            MaxNumber = t
        End If

        Return r.Next(MinNumber, MaxNumber)

    End Function





    Private Sub Makrchart(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)
        If DataTable.Rows.Count > 0 Then





            WebTestingYildChart.Visible = True
            WebTestingYildChart.ImagesAutoClean = 1
            If DataTable.Rows.Count = 1 Then
                WebTestingYildChart.ChartType = ChartType.Line
            Else
                If RandomNumber(5, 0) > 2 Then
                    WebTestingYildChart.ChartType = ChartType.Line
                Else
                    WebTestingYildChart.ChartType = ChartType.Line3D
                End If
            End If




            WebTestingYildChart.DataSource = DataTable
            WebTestingYildChart.BackColor = Color.Transparent

            WebTestingYildChart.Titles.Top.Visible = True
            WebTestingYildChart.Titles.Top.Text = TestType & " Yield"
            WebTestingYildChart.Titles.Top.Color = Color.Blue
            WebTestingYildChart.Titles.Top.Font = New Font("Verdana", 16, FontStyle.Bold)
            WebTestingYildChart.Titles.Top.Align = Align.Center

            'WebTestingYildChart.Titles.Bottom.Font = New Font("Verdana", 8, FontStyle.Italic)
            'WebTestingYildChart.Titles.Bottom.Align = ExpertChart.Align.Right


            '' left title         
            WebTestingYildChart.Titles.Left.Visible = True
            WebTestingYildChart.Titles.Left.Text = "Yield Percentage"
            WebTestingYildChart.Titles.Left.Color = Color.Green
            WebTestingYildChart.Titles.Left.Font = New Font("Verdana", 12)

            WebTestingYildChart.Titles.Left.Height = 30



            WebTestingYildChart.LegendBox.Visible = True
            WebTestingYildChart.LegendBox.Font = New System.Drawing.Font("Verdana", 8)
            WebTestingYildChart.LegendBox.Color = Color.Black
            WebTestingYildChart.LegendBox.BorderSize = 0
            WebTestingYildChart.LegendBox.Margins.Top = 100
            WebTestingYildChart.LegendBox.Margins.Bottom = 200
            WebTestingYildChart.LegendBox.Margins.Left = 0
            WebTestingYildChart.LegendBox.Margins.Right = 30

            ' WebTestingYildChart.LegendBox.Position = LegendBoxPosition.Bottom


            '' change axis labels color and font   


            WebTestingYildChart.Axis.X.LabelsColor = Color.Chocolate
            WebTestingYildChart.Axis.Y.LabelsColor = Color.Blue
            WebTestingYildChart.Axis.Y.LabelsFont = New Font("Verdana", 9)
            WebTestingYildChart.Axis.X.LabelsFont = New Font("Verdana", 7)
            WebTestingYildChart.Axis.X.Size = 1
            WebTestingYildChart.Axis.Y.Size = 1



            ''change axis display range   
            WebTestingYildChart.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
            WebTestingYildChart.Axis.Y.ScaleRange.ValueLow = 0
            WebTestingYildChart.Axis.Y.ScaleRange.ValueHigh = 102


            WebTestingYildChart.Charts3D.RotateAxisX = 120

            WebTestingYildChart.Charts3D.RotateAxisY = 35
            WebTestingYildChart.Charts3D.RotateAxisZ = 350

            WebTestingYildChart.Charts3D.Zoom = 60
        Else
            WebTestingYildChart.Visible = False
        End If




    End Sub



    Protected Sub WebTestingYildChart_ChartClick(ByVal sender As Object, ByVal e As ExpertChart.ChartClickEventArgs) Handles WebTestingYildChart.ChartClick

        Dim dt As DataTable = CType(ViewState("T"), DataTable)
        'Dim msg As String = "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() & _
        '     " Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString()
        'MessageBox(msg)
        ' Response.Write("Record index: " & e.RecordIndex & "<br>" & "Column index: " & e.ColumnIndex & "<br>" & "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() + "<br>" & _
        '"Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString())

        If e.ColumnIndex = 0 Then
            Dim SelectedDate As String = dt.Rows(e.RecordIndex)("Time").ToString()
            Response.Redirect("TestingInqury.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID") & "&SeleteDate=" & SelectedDate, False)
        Else
            Response.Write("Record index: " & e.RecordIndex & "<br>" & "Column index: " & e.ColumnIndex & "<br>" & "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() + "<br>" & _
           "Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString())

        End If

    End Sub

End Class
