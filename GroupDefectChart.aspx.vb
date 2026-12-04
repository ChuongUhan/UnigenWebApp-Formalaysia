
Partial Class GroupDefectChart
    Inherits System.Web.UI.Page


    Public Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load, Me.Load

        'Dim Input As String = Request.QueryString("BarID")
        'Dim m_dsDDC As System.Data.DataSet
        'Dim Myarry() As String
        'Myarry = Input.Split("^")
        'Dim SDate As String = Myarry(0)
        'Dim EDate As String = Myarry(1)
        'Dim WO As String = Myarry(2)
        'Dim ProcessID As Integer = Myarry(3)
        'Dim arrValues As New ArrayList
        'Dim arrValueNames As New ArrayList
        'Dim i As Integer


        'm_dsDDC = RPT.GetTOP10DefectByWoProcessTimeBarChart(SDate, EDate, ProcessID, WO)
        'If m_dsDDC.Tables(0).Rows.Count <> 0 Then
        '    If m_dsDDC.Tables(0).Rows.Count > 10 Then
        '        For i = 0 To 9
        '            arrValues.Add(m_dsDDC.Tables(0).Rows(i)("SubTotal"))
        '            arrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("DefectDescription"))
        '        Next
        '    Else
        '        For i = 0 To m_dsDDC.Tables(0).Rows.Count - 1
        '            arrValues.Add(m_dsDDC.Tables(0).Rows(i)("SubTotal"))
        '            arrValueNames.Add(m_dsDDC.Tables(0).Rows(i)("DefectDescription"))
        '        Next
        '    End If
        'Else
        '    arrValues.Add(1)
        '    arrValueNames.Add("nothing")
        '    DrawBarGraph("NOTHING.", arrValueNames, arrValues)
        'End If
        'DrawBarGraph("Defects", arrValueNames, arrValues)

        Dim arr(,,) As String
        Dim i As Integer
        Dim j As Integer
        Dim k As Integer
        Dim v As Object
        Dim n As Integer
        Dim m As Integer
        Dim kk As Integer
        n = 2
        m = 3
        kk = 4

        ' Initialize the array.
        ReDim arr(0 To n, 0 To m, 0 To kk)
        For i = LBound(arr, 1) To UBound(arr, 1)
            For j = LBound(arr, 2) To UBound(arr, 2)
                For k = LBound(arr, 3) To UBound(arr, 3)
                    arr(i, j, k) = i + j + k
                    Response.Write(arr(i, j, k))
                    Response.Write("<br>")
                Next k
            Next j
        Next i
        Response.Write("----")

        Response.Write("<br>")
        ' Iterate over the items in the array using For Each.
        For Each v In arr
            ''Debug.Print(v)
            Response.Write(v)
        Next v

        'Dim DefectArray(,,) As Integer
        'ReDim DefectArray(0 To 5, 0 To 7, 0 To 8)


        'Response.Write(UBound(DefectArray, 1))















    End Sub
    '''''
    'Sub DrawBarGraph(ByVal strTitle As String, ByVal aX As ArrayList, ByVal aY As ArrayList)
    '    Dim iMaxWidth As Integer = 698 ' image width
    '    Dim iMaxHeight As Integer = 120 'image height

    '    Dim NumberOfImageCols As Integer
    '    NumberOfImageCols = aY.Count
    '    Dim iColWidth As Integer = CType(((iMaxWidth - 190) / NumberOfImageCols) * 0.5, Integer)
    '    If iColWidth > 50 Then
    '        iColWidth = 50
    '    End If
    '    Dim iColSpace As Integer = CType(((iMaxWidth - 190) / NumberOfImageCols) * 0.5, Integer)
    '    Const iHeightSpace As Integer = 50 'space between original and the chart
    '    Const iXLegendSpace As Integer = 10
    '    ' Const iTitleSpace As Integer = 5
    '    '   Dim iMaxWidth As Integer = (iColWidth + iColSpace) * aX.Count + iColSpace, _
    '    Dim iMaxColHeight As Integer = 0
    '    Dim iTotalHeight As Integer = iMaxHeight + 5 'iXLegendSpace ' + iTitleSpace

    '    Dim objBitmap As Bitmap = New Bitmap(iMaxWidth, iTotalHeight)
    '    Dim objGraphics As Graphics = Graphics.FromImage(objBitmap)
    '    objGraphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias ' add
    '    objGraphics.Clear(Color.White)

    '    ' find the maximum value
    '    Dim iValue As Integer
    '    For Each iValue In aY
    '        If iValue > iMaxColHeight Then iMaxColHeight = iValue
    '    Next

    '    Dim iBarX As Integer = iColSpace, iCurrentHeight As Integer
    '    Dim objBrush As SolidBrush = New SolidBrush(Color.FromArgb(70, 20, 20))
    '    Dim fontLegend As Font = New Font("Arial", 8), _
    '     fontValues As Font = New Font("Arial", 8), _
    '     fontTitle As Font = New Font("Arial", 11)

    '    ' loop through and draw each bar
    '    Dim iLoop As Integer
    '    For iLoop = 0 To aX.Count - 1
    '        iCurrentHeight = ((Convert.ToDouble(aY(iLoop)) / Convert.ToDouble(iMaxColHeight)) * Convert.ToDouble(iMaxHeight - iHeightSpace))
    '        objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iBarX, iMaxHeight - iCurrentHeight, iColWidth, iCurrentHeight)
    '        objGraphics.FillRectangle(New SolidBrush(GetColor(iLoop)), iMaxWidth - 155, iTotalHeight - 15 - iLoop * 12, 10, 10)  'LEGEND MARKER
    '        objGraphics.DrawString(aX(iLoop), fontLegend, objBrush, iMaxWidth - 135, iTotalHeight - 15 - 2 - iLoop * 12) 'LEGEND DESCRIPTION
    '        objGraphics.DrawString(aY(iLoop), fontValues, objBrush, iBarX, iMaxHeight - iCurrentHeight - 15)
    '        iBarX += (iColSpace + iColWidth)
    '    Next


    '    objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)
    '    ' objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iXLegendSpace)

    '    ' objGraphics.DrawString(strTitle, fontTitle, objBrush, (iMaxWidth / 2) - strTitle.Length * 6, iMaxHeight + iXLegendSpace)
    '    '   objBitmap.Save("C:\inetpub\wwwroot\graph.gif", ImageFormat.Gif)
    '    ' 

    '    If strTitle = "NOTHING." Then
    '        objGraphics.Clear(System.Drawing.Color.White)
    '    End If
    '    ' Response.ContentType = "image/Gif"
    '    Response.ContentType = "image/Jpeg"
    '    objBitmap.Save(Response.OutputStream, ImageFormat.Jpeg)
    '    ' objBitmap.Save(Response.OutputStream, ImageFormat.Gif)

    '    objGraphics.Dispose()
    '    objBitmap.Dispose()
    'End Sub

    'Private Function GetColor(ByVal itemIndex As Integer) As System.Drawing.Color
    '    Dim objColor As System.Drawing.Color
    '    Select Case itemIndex
    '        Case 0
    '            objColor = System.Drawing.Color.Blue
    '        Case 1
    '            objColor = System.Drawing.Color.Red
    '        Case 2
    '            objColor = System.Drawing.Color.Yellow
    '        Case 3
    '            objColor = System.Drawing.Color.Purple
    '        Case 4
    '            objColor = System.Drawing.Color.Navy
    '        Case 5
    '            objColor = System.Drawing.Color.Brown
    '        Case 6
    '            objColor = System.Drawing.Color.Gray
    '        Case 7
    '            objColor = System.Drawing.Color.Silver
    '        Case 8
    '            objColor = System.Drawing.Color.Green
    '        Case 9
    '            objColor = System.Drawing.Color.DarkGoldenrod
    '        Case 10
    '            objColor = System.Drawing.Color.Gold
    '        Case 11
    '            objColor = System.Drawing.Color.Olive
    '        Case 12
    '            objColor = System.Drawing.Color.Aqua
    '        Case Else
    '            objColor = System.Drawing.Color.Black
    '    End Select
    '    Return objColor
    'End Function
End Class


