Imports Microsoft.VisualBasic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Collections
Imports System.Web.UI.Page
Imports System.Data


'Public Sub New(ByVal mytitle As String, ByVal mytable As DataTable):
'       Column(0) is names of categories  values (x)
'       Column(1+) is are values for each series, with columnname as series name
'    
Public Class GroupLineChart

    Private Mysize As Size
    Private Title As String
    Private max As Double = 0
    Private Categories As New ArrayList 'String  --HEADING OF EACH TABLE FIELD
    Private Values(,) As Double  ''---Y number of rows
    'Private Values2(,) As Double  ''---Y number of rows

    Private Legends As New ArrayList ''String   ---X
    'Private target s As New ArrayList
    'Private percents As New ArrayList

    Private myValues As New ArrayList
    ' Private myValues2 As New ArrayList
    Private ColCount, RowCount As Integer
    Private mycolors(12) As Color

    Private MyPencolor(12) As Pen








    Public Sub New(ByVal mytitle As String, ByVal mytable As DataTable)
        Title = mytitle
        setDataSource(mytable)

    End Sub

    Public Sub setDataSource(ByVal myTable As DataTable)
        ColCount = myTable.Columns.Count - 1
        RowCount = myTable.Rows.Count

        ReDim Values(RowCount, ColCount)
        Categories.Clear()
        Legends.Clear()

        myValues.Clear()

        'Categor()
        'Categories.Clear()


        For J As Integer = 1 To myTable.Columns.Count - 1
            Legends.Add(myTable.Columns(J).ColumnName)
        Next


        For Each row As DataRow In myTable.Rows
            Categories.Add(row.Item(0).ToString)
        Next

        For x As Integer = 0 To RowCount - 1
            For y As Integer = 1 To ColCount  ' colcount does not include  1st col
                Values(x, y - 1) = myTable.Rows(x).Item(y)
            Next
        Next


        FindMax()
        ' setupcolors()
        'calcPoints()

    End Sub

    Public Sub addSeries(ByVal mvalues() As Double)
        myValues.Add(mvalues)
    End Sub
    Private Function MyPen(ByVal I As Integer) As System.Drawing.Pen
        Select Case I
            Case 0
                Return New Pen(Color.Red, 2)
            Case 1
                Return New Pen(Color.Green, 2)
            Case 2
                Return New Pen(Color.DarkOrchid, 2)

            Case 3
                Return New Pen(Color.DarkViolet, 2)
            Case 4
                Return New Pen(Color.DeepSkyBlue, 2)
            Case 5
                Return New Pen(Color.DarkBlue, 2)
            Case 6
                Return New Pen(Color.Red, 2)
            Case 7
                Return New Pen(Color.Red, 2)
            Case 8
                Return New Pen(Color.Red, 2)
            Case 9
                Return New Pen(Color.Red, 2)
            Case 10
                Return New Pen(Color.Red, 2)
            Case 11
                Return New Pen(Color.Red, 2)
            Case 12
                Return New Pen(Color.Red, 2)
            Case Else
                Return New Pen(Color.Red, 2)

        End Select



    End Function

    Public Function generateBitmap(ByVal length, ByVal width) As Bitmap
        Mysize = New Size(length, width)
        Return createbitmap()
    End Function

    Public Function generateBitmap() As Bitmap
        Mysize = New Size(800, 600)
        Return createbitmap()
    End Function

    Private Sub FindMax()
        For x As Integer = 0 To RowCount - 1
            For y As Integer = 0 To ColCount - 1
                If Values(x, y) > max Then
                    max = Values(x, y)
                End If
            Next
        Next
        If max = 0 Then
            max = 10
        End If
    End Sub


    Private Function createbitmap() As Bitmap
        Dim temp As New Bitmap(Mysize.Width, Mysize.Height, Imaging.PixelFormat.Format32bppArgb)

        Dim mygraphics As System.Drawing.Graphics
        mygraphics = Graphics.FromImage(temp)
        mygraphics.Clear(Color.White)
        'draw my lines
        Dim minwidth As Integer = CType(Mysize.Width / 10, Integer)
        Dim maxwidth As Integer = CType((0.8 * Mysize.Width), Integer)
        Dim stepwidth As Integer

        If Categories.Count = 1 Then

            stepwidth = (maxwidth - minwidth)

        Else
            stepwidth = CType((maxwidth - minwidth) / (Categories.Count - 1), Integer)

        End If

        Dim minheight As Integer = Mysize.Height / 5
        Dim maxheight As Integer = 5 * (Mysize.Height / 6)
        Dim mystep = CType((maxheight - minheight) / 5, Integer)
        Dim tempsize As SizeF
        Dim tempState As System.Drawing.Drawing2D.GraphicsState
        Dim labelsize As Integer = 12
        If stepwidth / 2 < labelsize Then
            labelsize = stepwidth / 2
        End If



        Dim legendStep As Integer = (maxheight - minheight) / 15
        Dim legendStart As Point

        If RowCount = 1 Then
            legendStart = New Point(maxwidth + 2 * legendStep, minheight)
        Else
            legendStart = New Point(minwidth + (RowCount - 1) * stepwidth + 28, minheight)
        End If



        ''drawinf axial 
        mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(minheight, Integer), CType(minwidth, Integer), CType(maxheight, Integer)) 'y1



        If RowCount > 1 Then
            mygraphics.DrawLine(Pens.Black, minwidth + (RowCount - 1) * stepwidth, minheight, minwidth + (RowCount - 1) * stepwidth, maxheight) ''y2
            mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(maxheight, Integer), minwidth + (RowCount - 1) * stepwidth, CType(maxheight, Integer))   'x

        Else
            mygraphics.DrawLine(Pens.Black, CType(maxwidth, Integer), CType(minheight, Integer), CType(maxwidth, Integer), CType(maxheight, Integer))  ''y2
            mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(maxheight, Integer), CType(maxwidth, Integer), CType(maxheight, Integer))   'x

        End If

        Dim x As Integer



        'draw steps

        For x = 0 To 5
            tempsize = mygraphics.MeasureString((max - (x * max / 5)).ToString, New Font("Arial", 10))

            mygraphics.DrawString((max - (x * max / 5)).ToString, New Font("Arial", 10), Brushes.Black, minwidth - tempsize.Width - 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2))

            mygraphics.DrawLine(Pens.Black, minwidth - 5, CType(minheight + (x * mystep), Integer), minwidth, CType(minheight + (x * mystep), Integer))

            tempsize = mygraphics.MeasureString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10))


            '  mygraphics.DrawString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10), Brushes.Black, maxwidth + 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2))

            If RowCount > 1 Then
                mygraphics.DrawLine(Pens.Black, minwidth + ((RowCount - 1) * stepwidth) + 5, CType(minheight + (x * mystep), Integer), minwidth + ((RowCount - 1) * stepwidth), CType(minheight + (x * mystep), Integer)) '' y2 marker


                mygraphics.DrawString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10), Brushes.Black, minwidth + ((RowCount - 1) * stepwidth) + 15, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2)) ''y2 marker string

            Else
                mygraphics.DrawString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10), Brushes.Black, maxwidth + 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2)) ''y2 marker string

                mygraphics.DrawLine(Pens.Black, maxwidth + 5, CType(minheight + (x * mystep), Integer), maxwidth, CType(minheight + (x * mystep), Integer))

            End If

        Next

        For x = 1 To Categories.Count - 1
            mygraphics.DrawLine(Pens.LightGray, minwidth + x * stepwidth, minheight, minwidth + x * stepwidth, maxheight)
        Next


        'draw bars



        ' drawing Lines
        For J As Integer = 0 To ColCount - 1
            If RowCount = 1 Then
                Dim Hight1 As Integer = (Values(0, J) / max) * (maxheight - minheight)
                Dim Hight2 As Integer = (Values(0, J) / max) * (maxheight - minheight)
                mygraphics.DrawLine(MyPen(J), minwidth + (0 * stepwidth), CType(maxheight - (Hight1), Integer), minwidth + ((1) * stepwidth), CType(maxheight - (Hight2), Integer))
            Else
                For I As Integer = 0 To RowCount - 2
                    Dim Hight1 As Integer = (Values(I, J) / max) * (maxheight - minheight)

                    Dim Hight2 As Integer = (Values(I + 1, J) / max) * (maxheight - minheight)

                    ' mygraphics.DrawArc(Pens.Black, 1, 1, minwidth + (i * stepwidth), CType(maxheight - (Hight1), Integer), 0, 360)
                    ' mygraphics.DrawLine(New Pen(Color.FromArgb(200, 150, 150, 255), 2), minwidth + (i * stepwidth), CType(maxheight - (Hight1), Integer), minwidth + ((i + 1) * stepwidth), CType(maxheight - (Hight2), Integer))
                    mygraphics.DrawLine(MyPen(J), minwidth + (I * stepwidth), CType(maxheight - (Hight1), Integer), minwidth + ((I + 1) * stepwidth), CType(maxheight - (Hight2), Integer))
                Next
            End If
        Next



        'draw legend value

        For I As Integer = 0 To ColCount - 1
            mygraphics.FillRectangle(New SolidBrush(MyPen(I).Color), New Rectangle(legendStart.X + legendStep * 3, legendStart.Y + I * legendStep, legendStep * 0.8, legendStep * 0.8))


            mygraphics.DrawString(Legends(I), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), New SolidBrush(MyPen(I).Color), legendStart.X + ((4) * legendStep), legendStart.Y + (I * legendStep) - 2)

        Next







        ''draw text
        ''title
        tempsize = mygraphics.MeasureString(Title, New Font("Arial", 20))
        mygraphics.DrawString(Title, New Font("Arial", 20), Brushes.Black, (Mysize.Width / 2) - (tempsize.Width / 2), 20)

        'make categories as bottom
        If Categories.Count = 1 Then
            tempsize = mygraphics.MeasureString(Categories(0), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel))
            tempState = mygraphics.Save
            mygraphics.TranslateTransform((minwidth) + (0.5 * stepwidth), maxheight)
            mygraphics.RotateTransform(-45)
            mygraphics.TranslateTransform(-tempsize.Width, 0)
            mygraphics.DrawString(Categories(0), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), Brushes.Black, 0, 0)
            mygraphics.Restore(tempState)
        Else
            For x = 0 To Categories.Count - 1
                tempsize = mygraphics.MeasureString(Categories(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel))
                tempState = mygraphics.Save
                mygraphics.TranslateTransform((minwidth) + (x * stepwidth), maxheight)
                mygraphics.RotateTransform(-45)
                mygraphics.TranslateTransform(-tempsize.Width, 0)
                mygraphics.DrawString(Categories(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), Brushes.Black, 0, 0)
                mygraphics.Restore(tempState)
            Next
        End If








        tempsize = mygraphics.MeasureString("Percentage", New Font("Arial", 12))
        tempState = mygraphics.Save

        If RowCount = 1 Then
            mygraphics.TranslateTransform(Mysize.Width - 90, 0)

        Else
            mygraphics.TranslateTransform(minwidth + (RowCount - 1) * stepwidth + 60, 0)
        End If






        mygraphics.RotateTransform(90)
        mygraphics.TranslateTransform((Mysize.Height / 2) - (tempsize.Width), 0)




        mygraphics.DrawString("Percentage", New Font("Arial", 12), Brushes.Black, 0, 0)
        mygraphics.Restore(tempState)

        tempsize = mygraphics.MeasureString("Value", New Font("Arial", 12))
        tempState = mygraphics.Save
        mygraphics.TranslateTransform(15, 0)
        mygraphics.RotateTransform(-90)
        mygraphics.TranslateTransform(-(Mysize.Height / 3) - (tempsize.Width / 10), 0)

        mygraphics.DrawString("Value", New Font("Arial", 12), Brushes.Black, 0, 0)
        mygraphics.Restore(tempState)

        Return temp

    End Function

End Class
