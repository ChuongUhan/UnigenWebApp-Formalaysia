Imports System.Drawing
Imports System.Drawing.Imaging
Partial Class WeeklyYieldChart
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        Dim m_dsDDC As System.Data.DataSet

        Dim SDate As String = Session("Sdate")
        Dim EDate As String = Session("Edate")
        Dim ProcessID As Integer = Session("ProcessID")
        ' Dim RptType As String = Session("RptType")


        'Dim SDate As String = "11/10/2009"
        'Dim EDate As String = "1/10/2010"
        'Dim ProcessID As Integer = 48





        Dim arrValues As New ArrayList
        Dim arrValueNames As New ArrayList
        Dim ArrDisplayValue As New ArrayList
        Dim i As Integer

        m_dsDDC = RPT.GetWeekYielyRow(SDate, EDate, ProcessID)



        If m_dsDDC.Tables(0).Rows.Count <> 0 Then
            Dim Intyield As Integer
            Dim Percenttage As String


            If m_dsDDC.Tables(0).Rows.Count > 10 Then
                For i = 0 To 9
                    Intyield = CInt(100 * m_dsDDC.Tables(0).Rows(i)("TPass") / (m_dsDDC.Tables(0).Rows(i)("TPass") + m_dsDDC.Tables(0).Rows(i)("TFail")))
                    '   arrValues.Add(m_dsDDC.Tables(0).Rows(i)("TPass"))
                    Percenttage = FormatPercent((m_dsDDC.Tables(0).Rows(i)("TPass") / (m_dsDDC.Tables(0).Rows(i)("TPass") + m_dsDDC.Tables(0).Rows(i)("TFail"))))

                    ArrDisplayValue.Add(Percenttage)

                    arrValues.Add(Intyield)


                    arrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("YWeek"))
                Next
            ElseIf m_dsDDC.Tables(0).Rows.Count <= 10 Then
                For i = 0 To m_dsDDC.Tables(0).Rows.Count - 1
                    '  arrValues.Add(m_dsDDC.Tables(0).Rows(i)("TPass"))

                    Intyield = CInt(100 * m_dsDDC.Tables(0).Rows(i)("TPass") / (m_dsDDC.Tables(0).Rows(i)("TPass") + m_dsDDC.Tables(0).Rows(i)("TFail")))
                    '   arrValues.Add(m_dsDDC.Tables(0).Rows(i)("TPass"))

                    Percenttage = FormatPercent((m_dsDDC.Tables(0).Rows(i)("TPass") / (m_dsDDC.Tables(0).Rows(i)("TPass") + m_dsDDC.Tables(0).Rows(i)("TFail"))))
                    'Response.Write(Percenttage)
                    ArrDisplayValue.Add(Percenttage)

                    arrValues.Add(Intyield)


                    arrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("YWeek"))
                Next
            End If
        Else
            arrValues.Add(1)
            arrValueNames.Add("No Data")
            ArrDisplayValue.Add(0)
            DrawBarGraph("No Data", arrValueNames, arrValues, ArrDisplayValue)
        End If



        DrawBarGraph("", arrValueNames, arrValues, ArrDisplayValue)










    End Sub
    ''''
    Sub DrawBarGraph(ByVal strTitle As String, ByVal aX As ArrayList, ByVal aY As ArrayList, ByVal Display As ArrayList)
        Dim iMaxWidth As Integer = 750 ' image width
        Dim iMaxHeight As Integer = 400 'image height


        Dim iMaxGrapphHeight As Integer = iMaxHeight  'image height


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
        Dim iMaxColHeight As Integer = 20 ' iMaxHeight / 6
        Dim iTotalHeight As Integer = iMaxGrapphHeight ' + 5 'iXLegendSpace ' + iTitleSpace +5

        ' Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iTotalHeight)
        Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iMaxHeight)



        Dim objGraphics As Graphics = Graphics.FromImage(objBitmap)
        objGraphics.Clear(Color.White)

        ' find the maximum value
        Dim iValue As Integer
        For Each iValue In aY
            If iValue > iMaxColHeight Then iMaxColHeight = iValue
        Next

        Dim iBarX As Integer = iColSpace, iCurrentHeight As Integer
        Dim objBrush As SolidBrush = New SolidBrush(Color.FromArgb(70, 20, 20))
        Dim fontLegend As Font = New Font("Arial", 9, FontStyle.Bold)
        Dim fontValues As Font = New Font("Arial", 9, FontStyle.Bold)



        Dim fontTitle As Font = New System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))


        'fontTitle As Font=New Font("Arial", 11)

        ' loop through and draw each bar
        Dim iLoop As Integer
        For iLoop = 0 To aX.Count - 1
            iCurrentHeight = ((Convert.ToDouble(aY(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxGrapphHeight - iHeightSpace))

            objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iBarX, iMaxGrapphHeight - iCurrentHeight, iColWidth, iCurrentHeight)
            objGraphics.DrawString(Display(iLoop), fontValues, objBrush, iBarX + iColWidth / 2 - 20, iMaxGrapphHeight - iCurrentHeight - 15)

            objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iMaxWidth - 155, iTotalHeight - 15 - 5 - iLoop * 20, 10, 15)  'LEGEND MARKER
            objGraphics.DrawString(aX(iLoop), fontLegend, objBrush, iMaxWidth - 135, iTotalHeight - 15 - 5 - iLoop * 20) 'LEGEND DESCRIPTION

            iBarX += (iColSpace + iColWidth)
        Next
        Dim blackPen As New Pen(Color.Chartreuse, 3)







        'objGraphics.DrawLine(blackPen, New Point(5, 0), New Point(10, 0))



        'objGraphics.DrawLine(blackPen, New Point(5, iMaxHeight / 6), New Point(10, iMaxHeight / 6))



        'objGraphics.DrawLine(blackPen, New Point(5, iMaxHeight / 3), New Point(10, iMaxHeight / 3))


        'objGraphics.DrawLine(blackPen, New Point(5, iMaxHeight / 2), New Point(10, iMaxHeight / 2))


        'objGraphics.DrawLine(blackPen, New Point(5, 2 * iMaxHeight / 3), New Point(10, 2 * iMaxHeight / 3))
        'objGraphics.DrawString("20%", fontLegend, objBrush, 0, 2 * iMaxHeight / 3) 'LEGEND DESCRIPTION

        'objGraphics.DrawLine(blackPen, New Point(5, 5 * iMaxHeight / 6), New Point(10, 5 * iMaxHeight / 6))
        'objGraphics.DrawLine(blackPen, New Point(10, 0), New Point(10, iMaxGrapphHeight))   ' y axial


        'objGraphics.FillRectangle(New SolidBrush(Color.Teal), 5, iMaxGrapphHeight, 5, iMaxHeight)
        'objGraphics.DrawLine(Pens.Green, New Point(0, 0.05 * iMaxGrapphHeight), New Point(iMaxWidth, 0.05 * iMaxGrapphHeight))   ' x axial



        objGraphics.DrawLine(blackPen, New Point(0, iMaxGrapphHeight), New Point(iMaxWidth, iMaxGrapphHeight))   ' x axial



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
