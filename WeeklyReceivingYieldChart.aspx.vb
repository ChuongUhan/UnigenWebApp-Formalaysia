
Imports System.Drawing
Imports System.Drawing.Imaging

Partial Class WeeklyReceivingYieldChart
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim Input As String = Request.QueryString("ID")
        Dim Myarry() As String
        Myarry = Input.Split("^")

        Dim SDate As String = Myarry(0)
        Dim EDate As String = Myarry(1)
        Dim m_dsDDC As System.Data.DataSet

        'Dim SDate As String = "10/20/2008"
        'Dim EDate As String = "5/27/2010"  'Myarry(1)



        Dim ArrFValues As New ArrayList
        Dim ArrPValues As New ArrayList
        Dim ArrValueNames As New ArrayList
        Dim ArrDisplayPercentage As New ArrayList

        Dim i As Integer
        Dim Intyield As Integer
        Dim Percenttage As String
        m_dsDDC = RPT.GetWeeklyReceivingSummaryRptChart(SDate, EDate)

        If m_dsDDC.Tables(0).Rows.Count > 0 Then

            'If m_dsDDC.Tables(0).Rows.Count < 10 Then
            For i = 0 To m_dsDDC.Tables(0).Rows.Count - 1
                ArrPValues.Add(m_dsDDC.Tables(0).Rows(i)("PCount"))
                ArrFValues.Add(m_dsDDC.Tables(0).Rows(i)("FCount"))
                ArrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("YWEEK"))
                Intyield = CInt(100 * m_dsDDC.Tables(0).Rows(i)("PCount") / (m_dsDDC.Tables(0).Rows(i)("PCount") + m_dsDDC.Tables(0).Rows(i)("FCount")))
                Percenttage = CType(Intyield, String) & "%"
                ArrDisplayPercentage.Add(Percenttage)
            Next
            DrawBarGraph("", ArrPValues, ArrFValues, ArrValueNames, ArrDisplayPercentage)

            'Else
            '    Dim J As Integer
            '    J = m_dsDDC.Tables(0).Rows.Count - 10

            '    For i = J To m_dsDDC.Tables(0).Rows.Count - 1
            '        ArrPValues.Add(m_dsDDC.Tables(0).Rows(i)("PCount"))
            '        ArrFValues.Add(m_dsDDC.Tables(0).Rows(i)("FCount"))
            '        ArrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("YWEEK"))
            '        Intyield = CInt(100 * m_dsDDC.Tables(0).Rows(i)("PCount") / (m_dsDDC.Tables(0).Rows(i)("PCount") + m_dsDDC.Tables(0).Rows(i)("FCount")))
            '        Percenttage = CType(Intyield, String) & "%"
            '        ArrDisplayPercentage.Add(Percenttage)
            '    Next

            '    DrawBarGraph("Weekly Incomming Inspection", ArrPValues, ArrFValues, ArrValueNames, ArrDisplayPercentage)

            'End If
        Else
            ArrPValues.Add(0)
            ArrFValues.Add(0)
            ArrValueNames.Add("No data")
            ArrDisplayPercentage.Add(0)
            DrawBarGraph("No Data", ArrPValues, ArrFValues, ArrValueNames, ArrDisplayPercentage)
        End If













    End Sub
    ''''
    Sub DrawBarGraph(ByVal strTitle As String, ByVal aX As ArrayList, ByVal aY As ArrayList, ByVal Display As ArrayList, ByVal PerventageArr As ArrayList)
        Dim iMaxWidth As Integer = 700 ' image width

        Dim IYDatum As Integer = 25
        Dim iMaxHeight As Integer = 300 'image height

        Dim iMaxGrapphHeight As Integer = iMaxHeight ''image height


        Dim NumberOfImageCols As Integer
        NumberOfImageCols = aX.Count

        Dim iColWidth As Integer = CType(((iMaxWidth - 100) / NumberOfImageCols) * 0.9, Integer)


        If iColWidth > 50 Then
            iColWidth = 50
        End If
        Dim iColSpace As Integer = CType(((iMaxWidth - 100) / NumberOfImageCols) * 0.1, Integer)
        Dim iColSpace1 As Integer = iColSpace


        Const iHeightSpace As Integer = 10 'space between original and the chart 50
        Const iXLegendSpace As Integer = 10
        ' Const iTitleSpace As Integer = 5
        '   Dim iMaxWidth As Integer = (iColWidth + iColSpace) * aX.Count + iColSpace, _
        Dim iMaxColHeight As Integer = iMaxHeight / 5
        Dim iTotalHeight As Integer = iMaxGrapphHeight ' + 5 'iXLegendSpace ' + iTitleSpace +5

        ' Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iTotalHeight)
        Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iMaxHeight)



        Dim objGraphics As Graphics = Graphics.FromImage(objBitmap)
        objGraphics.Clear(Color.White)

        ' find the maximum value
        '  Dim iValue As Integer
        Dim II As Integer


        For II = 0 To aX.Count - 1

            If aX(II) + aY(II) > iMaxColHeight Then iMaxColHeight = (aX(II) + aY(II)) * 1.5
        Next

    


        Dim iBarX As Integer = iColSpace, iPCurrentHeight, iFCurrentHeight As Integer
        Dim iBarX1 As Integer = iBarX
        Dim objBrush As SolidBrush = New SolidBrush(Color.FromArgb(70, 20, 20))
        Dim fontLegend As Font = New Font("Arial", 9, FontStyle.Bold)
        Dim fontValues As Font = New Font("Arial", 8, FontStyle.Bold)



        Dim fontTitle As Font = New System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))


        'fontTitle As Font=New Font("Arial", 11)

        ' loop through and draw each bar
        Dim iLoop As Integer
        For iLoop = 0 To aX.Count - 1
            iPCurrentHeight = ((Convert.ToDouble(aX(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxGrapphHeight - iHeightSpace))
            iFCurrentHeight = ((Convert.ToDouble(aY(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxGrapphHeight - iHeightSpace))



            objGraphics.FillRectangle(Brushes.RosyBrown, iBarX, iMaxGrapphHeight - iPCurrentHeight - IYDatum, CType(iColWidth / 2, Integer), iPCurrentHeight)
            '    objGraphics.DrawString(Display(iLoop), fontValues, objBrush, iBarX + iColWidth / 2 - 20, iMaxGrapphHeight - iPCurrentHeight - 15)

            objGraphics.FillRectangle(Brushes.BlueViolet, iBarX + CType(iColWidth / 2, Integer), iMaxGrapphHeight - iFCurrentHeight - IYDatum, CType(iColWidth / 2, Integer), iFCurrentHeight)




            objGraphics.DrawString(aX(iLoop), fontValues, objBrush, iBarX + iColWidth / 4 - 4, iMaxGrapphHeight - (iPCurrentHeight * 0.5 + IYDatum + 10))
            objGraphics.DrawString(aY(iLoop), fontValues, objBrush, iBarX + 3 * iColWidth / 4 - 4, iMaxGrapphHeight - (iFCurrentHeight * 0.5 + IYDatum + 10))



            'objGraphics.RotateTransform(45)
            'objGraphics.TranslateTransform(0, 20)
            'objGraphics.TranslateTransform(-10, 20)
            'objGraphics.ScaleTransform(-1, 1)

            objGraphics.DrawString(Display(iLoop), fontValues, objBrush, iBarX, iMaxGrapphHeight - 15) 'week font

           


            '



            '    objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iMaxWidth - 155, iTotalHeight - 15 - 5 - iLoop * 20, 10, 15)  'LEGEND MARKER
            '  objGraphics.DrawString(aX(iLoop), fontLegend, objBrush, iMaxWidth - 135, iTotalHeight - 15 - 5 - iLoop * 20) 'LEGEND DESCRIPTION

            iBarX += (iColSpace + iColWidth)
        Next
        Dim blackPen As New Pen(Color.Black, 1)

        objGraphics.DrawLine(blackPen, New Point(0, iMaxGrapphHeight - IYDatum), New Point(iMaxWidth, iMaxGrapphHeight - IYDatum))   ' x axial

        '   objGraphics.DrawLine(blackPen, New Point(0, 0), New Point(0, iMaxGrapphHeight))   ' Y1 axial

        '   objGraphics.DrawLine(blackPen, New Point(iMaxWidth - 30, 0), New Point(iMaxWidth - 30, iMaxGrapphHeight))   ' Y2 axial


        Dim X1, X2, Y1, Y2 As Integer



        For iLoop = 0 To aX.Count - 1
            iPCurrentHeight = ((Convert.ToDouble(aX(iLoop) - aY(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxGrapphHeight - iHeightSpace))
            X1 = iBarX1 + iColWidth / 2 - 4
            Y1 = iMaxGrapphHeight - iPCurrentHeight - IYDatum

            objGraphics.DrawString(PerventageArr(iLoop), fontValues, objBrush, iBarX1 + iColWidth / 2 - 20, iMaxGrapphHeight - iPCurrentHeight - IYDatum - 20)

            If iLoop > 0 Then
                objGraphics.DrawLine(Pens.YellowGreen, New Point(X1, Y1), New Point(X2, Y2))   ' Y2 axial
            End If
            X2 = X1
            Y2 = Y1
            iBarX1 += (iColSpace1 + iColWidth)
        Next







        objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)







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
