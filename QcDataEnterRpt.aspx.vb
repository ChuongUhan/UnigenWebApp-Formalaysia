Imports ExpertChart
Imports System.data
Imports System.Drawing
Partial Class QcDataEnterRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If Not IsPostBack Then


                Dim WO As String = Request.QueryString("WO").ToString
                Dim ProcessID As Integer = CType(Request.QueryString("ProcessID"), Integer)
                Dim Process As String = Request.QueryString("Process").ToString
                ViewState("WO") = WO
                ViewState("ProcessID") = ProcessID

                Dim dsDailyYields As DataSet = RPT.GetdsWoDailyYields(WO, ProcessID)
                Dim acct As Single = 0
                For i As Integer = 0 To dsDailyYields.Tables(1).Rows.Count - 1
                    dsDailyYields.Tables(1).Rows(i)("WO Yield") = dsDailyYields.Tables(1).Rows(i)("WO Yield") + acct
                    acct = dsDailyYields.Tables(1).Rows(i)("WO Yield")
                Next
                Dim accb As Single = 0
                For i As Integer = 0 To dsDailyYields.Tables(2).Rows.Count - 1
                    dsDailyYields.Tables(2).Rows(i)("WO Yield") = dsDailyYields.Tables(2).Rows(i)("WO Yield") + accb
                    accb = dsDailyYields.Tables(2).Rows(i)("WO Yield")
                Next

                Dim acctb As Single = 0
                If accb = 0 Or acct = 0 Then
                    For i As Integer = 0 To dsDailyYields.Tables(0).Rows.Count - 1
                        dsDailyYields.Tables(0).Rows(i)("WO Yield") = dsDailyYields.Tables(0).Rows(i)("WO Yield") + acctb
                        acctb = dsDailyYields.Tables(0).Rows(i)("WO Yield")
                    Next
                Else
                    For i As Integer = 0 To dsDailyYields.Tables(0).Rows.Count - 1
                        dsDailyYields.Tables(0).Rows(i)("WO Yield") = dsDailyYields.Tables(0).Rows(i)("WO Yield") / 2 + acctb
                        acctb = dsDailyYields.Tables(0).Rows(i)("WO Yield")
                    Next
                End If
                
                ViewState("TB") = dsDailyYields.Tables(0)
                ViewState("T") = dsDailyYields.Tables(1)
                ViewState("B") = dsDailyYields.Tables(2)

                MakrchartTB(dsDailyYields.Tables(0), "WO#: " & WO & " " & Process)
                MakrchartT(dsDailyYields.Tables(1), "WO#: " & WO & " " & Process & " Top")
                MakrchartB(dsDailyYields.Tables(2), "WO#: " & WO & " " & Process & " Bottom")
            End If
        Catch ex As Exception
            Response.Write(ex.Message)
        End Try
    End Sub

    Private Sub MakrchartTB(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)
        If DataTable.Rows.Count > 0 Then

            WebChartTB.Visible = True
            WebChartTB.ImagesAutoClean = 1
            WebChartTB.ChartType = ChartType.Line
            WebChartTB.DataSource = DataTable
            WebChartTB.BackColor = Color.Transparent

            WebChartTB.Titles.Top.Visible = True
            WebChartTB.Titles.Top.Text = TestType & " Yield"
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


            WebChartTB.Axis.X.LabelsColor = Color.Chocolate
            WebChartTB.Axis.Y.LabelsColor = Color.Blue
            WebChartTB.Axis.Y.LabelsFont = New Font("Verdana", 9)
            WebChartTB.Axis.X.LabelsFont = New Font("Verdana", 7)
            WebChartTB.Axis.X.Size = 1
            WebChartTB.Axis.Y.Size = 1



            ''change axis display range   
            WebChartTB.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
            WebChartTB.Axis.Y.ScaleRange.ValueLow = 0
            WebChartTB.Axis.Y.ScaleRange.ValueHigh = 102


            WebChartTB.Charts3D.RotateAxisX = 110

            WebChartTB.Charts3D.RotateAxisY = 0
            WebChartTB.Charts3D.RotateAxisZ = 360

            WebChartTB.Charts3D.Zoom = 80
        Else
            WebChartTB.Visible = False
        End If


        

    End Sub

    Private Sub MakrchartB(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)
        If DataTable.Rows.Count > 0 Then
            WebChartB.Visible = True

            WebChartB.ImagesAutoClean = 1
            WebChartB.ChartType = ChartType.Line
            WebChartB.DataSource = DataTable

            WebChartB.BackColor = Color.Transparent

            WebChartB.Titles.Top.Visible = True
            WebChartB.Titles.Top.Text = TestType & " Yield"
            WebChartB.Titles.Top.Color = Color.Blue
            WebChartB.Titles.Top.Font = New Font("Verdana", 16, FontStyle.Bold)
            WebChartB.Titles.Top.Align = Align.Center

            'WebChartB.Titles.Bottom.Font = New Font("Verdana", 8, FontStyle.Italic)
            'WebChartB.Titles.Bottom.Align = ExpertChart.Align.Right


            '' left title         
            WebChartB.Titles.Left.Visible = True
            WebChartB.Titles.Left.Text = "Yield Percentage"
            WebChartB.Titles.Left.Color = Color.Green
            WebChartB.Titles.Left.Font = New Font("Verdana", 12)

            WebChartB.Titles.Left.Height = 30



            WebChartB.LegendBox.Visible = True
            WebChartB.LegendBox.Font = New System.Drawing.Font("Verdana", 8)
            WebChartB.LegendBox.Color = Color.Black
            WebChartB.LegendBox.BorderSize = 0
            WebChartB.LegendBox.Margins.Top = 100
            WebChartB.LegendBox.Margins.Bottom = 200
            WebChartB.LegendBox.Margins.Left = 0
            WebChartB.LegendBox.Margins.Right = 30

            ' WebChartB.LegendBox.Position = LegendBoxPosition.Bottom


            '' change axis labels color and font   


            WebChartB.Axis.X.LabelsColor = Color.Chocolate
            WebChartB.Axis.Y.LabelsColor = Color.Blue
            WebChartB.Axis.Y.LabelsFont = New Font("Verdana", 9)
            WebChartB.Axis.X.LabelsFont = New Font("Verdana", 7)
            WebChartB.Axis.X.Size = 1
            WebChartB.Axis.Y.Size = 1



            ''change axis display range   
            WebChartB.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
            WebChartB.Axis.Y.ScaleRange.ValueLow = 0
            WebChartB.Axis.Y.ScaleRange.ValueHigh = 102


            WebChartB.Charts3D.RotateAxisX = 110

            WebChartB.Charts3D.RotateAxisY = 0
            WebChartB.Charts3D.RotateAxisZ = 360

            WebChartB.Charts3D.Zoom = 80
        Else
            WebChartB.Visible = False

        End If



    End Sub


    Private Sub MakrchartT(ByVal DataTable As System.Data.DataTable, ByVal TestType As String)


        If DataTable.Rows.Count > 0 Then
            WebChartT.Visible = True
            WebChartT.ImagesAutoClean = 1
            WebChartT.ChartType = ChartType.Line
            WebChartT.DataSource = DataTable

            WebChartT.BackColor = Color.Transparent

            WebChartT.Titles.Top.Visible = True
            WebChartT.Titles.Top.Text = TestType & " Yield"
            WebChartT.Titles.Top.Color = Color.Blue
            WebChartT.Titles.Top.Font = New Font("Verdana", 16, FontStyle.Bold)
            WebChartT.Titles.Top.Align = Align.Center

            'WebChartT.Titles.Bottom.Font = New Font("Verdana", 8, FontStyle.Italic)
            'WebChartT.Titles.Bottom.Align = ExpertChart.Align.Right


            '' left title         
            WebChartT.Titles.Left.Visible = True
            WebChartT.Titles.Left.Text = "Yield Percentage"
            WebChartT.Titles.Left.Color = Color.Green
            WebChartT.Titles.Left.Font = New Font("Verdana", 12)

            WebChartT.Titles.Left.Height = 30



            WebChartT.LegendBox.Visible = True
            WebChartT.LegendBox.Font = New System.Drawing.Font("Verdana", 8)
            WebChartT.LegendBox.Color = Color.Black
            WebChartT.LegendBox.BorderSize = 0
            WebChartT.LegendBox.Margins.Top = 100
            WebChartT.LegendBox.Margins.Bottom = 200
            WebChartT.LegendBox.Margins.Left = 0
            WebChartT.LegendBox.Margins.Right = 30

            ' WebChartT.LegendBox.Position = LegendBoxPosition.Bottom


            '' change axis labels color and font   


            WebChartT.Axis.X.LabelsColor = Color.Chocolate
            WebChartT.Axis.Y.LabelsColor = Color.Blue
            WebChartT.Axis.Y.LabelsFont = New Font("Verdana", 9)
            WebChartT.Axis.X.LabelsFont = New Font("Verdana", 7)
            WebChartT.Axis.X.Size = 1
            WebChartT.Axis.Y.Size = 1



            ''change axis display range   
            WebChartT.Axis.Y.ScaleRange.Type = ExpertChart.ScaleRangeType.UserDefined
            WebChartT.Axis.Y.ScaleRange.ValueLow = 0
            WebChartT.Axis.Y.ScaleRange.ValueHigh = 102


            WebChartT.Charts3D.RotateAxisX = 110

            WebChartT.Charts3D.RotateAxisY = 0
            WebChartT.Charts3D.RotateAxisZ = 360

            WebChartT.Charts3D.Zoom = 80


        Else
            WebChartT.Visible = False

        End If


        


    End Sub





    Protected Sub WebChartTB_ChartClick(ByVal sender As Object, ByVal e As ExpertChart.ChartClickEventArgs) Handles WebChartTB.ChartClick
        Dim dt As DataTable = CType(ViewState("TB"), DataTable)
        If e.ColumnIndex = 0 Then
            Dim SelectedDate As String = dt.Rows(e.RecordIndex)("Time").ToString()
            Response.Redirect("QcInquiry.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID") & "&SeleteDate=" & SelectedDate, False)
        Else
            Response.Write("Record index: " & e.RecordIndex & "<br>" & "Column index: " & e.ColumnIndex & "<br>" & "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() + "<br>" & _
           "Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString())

        End If
    End Sub

    Protected Sub WebChartB_ChartClick(ByVal sender As Object, ByVal e As ExpertChart.ChartClickEventArgs) Handles WebChartB.ChartClick
        Dim dt As DataTable = CType(ViewState("B"), DataTable)
        If e.ColumnIndex = 0 Then
            Dim SelectedDate As String = dt.Rows(e.RecordIndex)("Time").ToString()
            Response.Redirect("QcInquiry.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID") & "&SeleteDate=" & SelectedDate, False)
        Else
            Response.Write("Record index: " & e.RecordIndex & "<br>" & "Column index: " & e.ColumnIndex & "<br>" & "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() + "<br>" & _
           "Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString())

        End If

    End Sub

    Protected Sub WebChartT_ChartClick(ByVal sender As Object, ByVal e As ExpertChart.ChartClickEventArgs) Handles WebChartT.ChartClick
        Dim dt As DataTable = CType(ViewState("T"), DataTable)
        'Dim msg As String = "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() & _
        '     " Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString()
        'MessageBox(msg)
        ' Response.Write("Record index: " & e.RecordIndex & "<br>" & "Column index: " & e.ColumnIndex & "<br>" & "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() + "<br>" & _
        '"Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString())

        If e.ColumnIndex = 0 Then
            Dim SelectedDate As String = dt.Rows(e.RecordIndex)("Time").ToString()
            Response.Redirect("QcInquiry.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID") & "&SeleteDate=" & SelectedDate, False)
        Else
            Response.Write("Record index: " & e.RecordIndex & "<br>" & "Column index: " & e.ColumnIndex & "<br>" & "X Axis label: " & dt.Rows(e.RecordIndex)("Time").ToString() + "<br>" & _
           "Y value clicked: " & dt.Rows(e.RecordIndex)(e.ColumnIndex + 1).ToString())

        End If
        
    End Sub


    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"

        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

    End Sub

 

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
