Imports System.Drawing
Imports System.Drawing.Imaging
Partial Class DefectMonthSummaryChart
    Inherits System.Web.UI.Page

    Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load
        Dim Input As String = Request.QueryString("BarID")
        Dim m_dsDDC As System.Data.DataSet

        Dim SDate As String = Session("Sdate")
        Dim EDate As String = Session("Edate")
        Dim ProcessID As Integer = Session("ProcessID")
        Dim arrValues As New ArrayList
        Dim arrValueNames As New ArrayList
        Dim i As Integer
        m_dsDDC = RPT.GetDefectMonthChartSummary(SDate, EDate, ProcessID)

        If m_dsDDC.Tables(0).Rows.Count <> 0 Then
            If m_dsDDC.Tables(0).Rows.Count > 10 Then
                For i = 0 To 9
                    arrValues.Add(m_dsDDC.Tables(0).Rows(i)("SubTotal"))
                    arrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("DefectDescription"))
                Next
            Else
                For i = 0 To m_dsDDC.Tables(0).Rows.Count - 1
                    arrValues.Add(m_dsDDC.Tables(0).Rows(i)("SubTotal"))
                    arrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("DefectDescription"))
                Next
            End If
        Else
            arrValues.Add(1)
            arrValueNames.Add("No Data")
            DrawBarGraph("No Data", arrValueNames, arrValues)
        End If



        DrawBarGraph("TOP 10 DEFECT COUNTS", arrValueNames, arrValues)
    End Sub


    '''''
    Sub DrawBarGraph(ByVal strTitle As String, ByVal aX As ArrayList, ByVal aY As ArrayList)
        Dim iMaxWidth As Integer = 800 ' image width
        Dim iMaxHeight As Integer = 300 'image height

        Dim NumberOfImageCols As Integer
        NumberOfImageCols = aY.Count
        Dim iColWidth As Integer = CType(((iMaxWidth - 190) / NumberOfImageCols) * 0.5, Integer)
        If iColWidth > 50 Then
            iColWidth = 50
        End If
        Dim iColSpace As Integer = CType(((iMaxWidth - 190) / NumberOfImageCols) * 0.5, Integer)
        Const iHeightSpace As Integer = 50 'space between original and the chart
        Const iXLegendSpace As Integer = 10
        ' Const iTitleSpace As Integer = 5
        '   Dim iMaxWidth As Integer = (iColWidth + iColSpace) * aX.Count + iColSpace, _
        Dim iMaxColHeight As Integer = 0
        Dim iTotalHeight As Integer = iMaxHeight + 5 'iXLegendSpace ' + iTitleSpace

        Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iTotalHeight)
        Dim objGraphics As Graphics = Graphics.FromImage(objBitmap)
        objGraphics.Clear(Color.White)

        ' find the maximum value
        Dim iValue As Integer
        For Each iValue In aY
            If iValue > iMaxColHeight Then iMaxColHeight = iValue
        Next

        Dim iBarX As Integer = iColSpace, iCurrentHeight As Integer
        Dim objBrush As SolidBrush = New SolidBrush(Color.Navy) '(Color.FromArgb(70, 20, 20))
        ' Dim fontLegend As Font = New Font("Times New Roman", 9), _
        ' fontValues As Font = New Font("Times New Roman", 9), _

        Dim fontLegend As Font = New System.Drawing.Font("Times New Roman", 9, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Dim fontValues As Font = New System.Drawing.Font("Times New Roman", 9, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)
        Dim fontTitle As Font = New System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte), True)


        'fontTitle As Font=New Font("Arial", 11)

        ' loop through and draw each bar
        Dim iLoop As Integer
        For iLoop = 0 To aX.Count - 1
            iCurrentHeight = ((Convert.ToDouble(aY(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxHeight - iHeightSpace))

            objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iBarX, iMaxHeight - iCurrentHeight, iColWidth, iCurrentHeight)
            objGraphics.DrawString(aY(iLoop), fontValues, objBrush, iBarX + iColWidth / 2 - 10, iMaxHeight - iCurrentHeight - 15)

            objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iMaxWidth - 155, iTotalHeight - 15 - 5 - iLoop * 20, 10, 15)  'LEGEND MARKER
            objGraphics.DrawString(aX(iLoop), fontLegend, objBrush, iMaxWidth - 135, iTotalHeight - 15 - 5 - iLoop * 20) 'LEGEND DESCRIPTION

            iBarX += (iColSpace + iColWidth)
        Next
        Dim blackPen As New Pen(Color.Green, 1)
        objGraphics.DrawLine(blackPen, New Point(0, iMaxHeight), New Point(iMaxWidth, iMaxHeight))   ' x axial

        objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)
        ' objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)

        ' objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iMaxHeight + iXLegendSpace)
        '   objBitmap.Save("C:\inetpub\wwwroot\graph.gif", ImageFormat.Gif)
        ' 

        If strTitle = "No Data" Then
            objGraphics.Clear(System.Drawing.Color.White)
        End If
        ' Response.ContentType = "image/Gif"
        Response.ContentType = "image/Jpeg"
        objBitmap.Save(Response.OutputStream, ImageFormat.Jpeg)
        ' objBitmap.Save(Response.OutputStream, ImageFormat.Gif)

        objGraphics.Dispose()
        objBitmap.Dispose()
    End Sub

    ''Sub DrawBarGraph(ByVal strTitle As String, ByVal aX As ArrayList, ByVal aY As ArrayList)

    ''    Dim NumberOfImageCols As Integer
    ''    NumberOfImageCols = aY.Count
    ''    Dim iMaxWidth As Integer = 800  ' image width
    ''    Dim iMaxHeight As Integer = 300 'image height

    ''    'If NumberOfImageCols < 5 Then
    ''    '    iMaxWidth = 400
    ''    'End If


    ''    If NumberOfImageCols > 12 Then
    ''        iMaxWidth = 53 * NumberOfImageCols
    ''    End If


    ''    Dim iColWidth As Integer = CType(((iMaxWidth - 60) / NumberOfImageCols) * 0.5, Integer)
    ''    If iColWidth > 50 Then
    ''        iColWidth = 40
    ''    End If

    ''    Dim iColSpace As Integer = CType(((iMaxWidth - 50) / NumberOfImageCols) * 0.5, Integer)
    ''    Const iHeightSpace As Integer = 50 'space between original and the chart 50
    ''    Const iXLegendSpace As Integer = 20
    ''    Const ifontLegendSpace As Integer = 20

    ''    '   Dim iMaxWidth As Integer = (iColWidth + iColSpace) * aX.Count + iColSpace, _

    ''    Dim iMaxColHeight As Integer = 40
    ''    Dim iTotalHeight As Integer = iMaxHeight + 10 'iXLegendSpace + iTitleSpace   '


    ''    Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iTotalHeight)
    ''    Dim objGraphics As Graphics = Graphics.FromImage(objBitmap)
    ''    Dim objGraphic1 As Graphics = Graphics.FromImage(objBitmap)

    ''    objGraphics.Clear(Color.White)


    ''    ' objGraphics.FillRectangle(New SolidBrush(Color.White), 0, 0, iMaxWidth, iTotalHeight)
    ''    ' objGraphics.FillRectangle(New SolidBrush(Color.White), 0, 0, iMaxWidth, iMaxHeight)


    ''    Dim blackPen As New Pen(Color.Chartreuse, 1)
    ''    objGraphics.DrawLine(blackPen, New Point(0, iMaxHeight - ifontLegendSpace), New Point(iMaxWidth, iMaxHeight - ifontLegendSpace))   ' x axial


    ''    '   objGraphics.DrawLine(blackPen, New Point(0, 5), New Point(0, iMaxHeight))  ' y axia


    ''    ' find the maximum value
    ''    Dim iValue As Integer
    ''    For Each iValue In aY
    ''        If iValue > iMaxColHeight Then iMaxColHeight = iValue
    ''    Next

    ''    Dim iBarX As Integer = iColSpace, iCurrentHeight As Integer
    ''    Dim objBrush As SolidBrush = New SolidBrush(Color.FromArgb(70, 20, 20))
    ''    ' Dim fontLegend As Font = New System.Drawing.Font("Times New Roman", 6, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    ''    'Dim fontValues As Font = New System.Drawing.Font("Times New Roman", 6, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
    ''    Dim fontLegend As Font = New Font("Arial", 9)
    ''    Dim fontValues As Font = New Font("Arial", 9)


    ''    Dim fontTitle As Font = New System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))



    ''    ' loop through and draw each bar
    ''    Dim iLoop As Integer
    ''    For iLoop = 0 To aX.Count - 1
    ''        iCurrentHeight = ((Convert.ToDouble(aY(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxHeight - iHeightSpace))




    ''        objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iBarX, iMaxHeight - iCurrentHeight - ifontLegendSpace, iColWidth, iCurrentHeight)
    ''        '  objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iBarX, iMaxHeight - iCurrentHeight, iColWidth, iCurrentHeight)


    ''        '    objGraphics.FillRectangle(New SolidBrush(BarColor.GetColor(iLoop)), iMaxWidth - 155, iTotalHeight - 15 - iLoop * 12, 10, 10)  'LEGEND MARKER
    ''        ' objGraphics.DrawString(aX(iLoop), fontLegend, objBrush, iMaxWidth - 135, iTotalHeight - 15 - 2 - iLoop * 12) 'LEGEND DESCRIPTION
    ''        '@ objGraphics.DrawString(aY(iLoop), fontValues, objBrush, iBarX, iMaxHeight - iCurrentHeight - ifontLegendSpace - 20)

    ''        '
    ''        '@ objGraphics.DrawString(aX(iLoop), fontLegend, objBrush, iBarX, iMaxHeight - ifontLegendSpace)

    ''        
    ''        objGraphic1.DrawString(aX(iLoop), fontValues, objBrush, iBarX - 15, iMaxHeight - iCurrentHeight - ifontLegendSpace - 20)
    ''      



    ''        objGraphics.DrawString(aY(iLoop), fontLegend, objBrush, iBarX + 5, iMaxHeight - ifontLegendSpace)


    ''        ' objGraphics.DrawString(Format(aY(iLoop), "#,###"), fontValues, objBrush, iBarX, iMaxHeight - iCurrentHeight - 15)

    ''        iBarX += (iColSpace + iColWidth)



    ''    Next


    ''    objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)
    ''    ' objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)

    ''    ' objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iMaxHeight + iXLegendSpace)
    ''    '  objBitmap.Save("C:\inetpub\wwwroot\graph.gif", ImageFormat.Gif)


    ''    Response.ContentType = "image/Gif"
    ''    objBitmap.Save(Response.OutputStream, ImageFormat.Gif)
    ''    objGraphics.Dispose()
    ''    objBitmap.Dispose()
    ''End Sub

    Private Function GetColor(ByVal itemIndex As Integer) As System.Drawing.Color
        Dim objColor As System.Drawing.Color
        Select Case itemIndex
            Case 0
                objColor = System.Drawing.Color.Blue
            Case 1
                objColor = System.Drawing.Color.Red
            Case 2
                objColor = System.Drawing.Color.Yellow
            Case 3
                objColor = System.Drawing.Color.Purple
            Case 4
                objColor = System.Drawing.Color.Navy
            Case 5
                objColor = System.Drawing.Color.Brown
            Case 6
                objColor = System.Drawing.Color.Gray
            Case 7
                objColor = System.Drawing.Color.Silver
            Case 8
                objColor = System.Drawing.Color.Green
            Case 9
                objColor = System.Drawing.Color.DarkGoldenrod
            Case 10
                objColor = System.Drawing.Color.Gold
            Case 11
                objColor = System.Drawing.Color.Olive
            Case 12
                objColor = System.Drawing.Color.Aqua
            Case Else
                objColor = System.Drawing.Color.Black
        End Select
        Return objColor
    End Function
End Class
