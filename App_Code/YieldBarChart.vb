Imports System.Drawing.Imaging
Imports System.Drawing
Imports System.ComponentModel

<DataObject(True)> _
Public Class YieldBarChart

    Private mysize As Size
    Private title As String
    Private max As Double = 0
    Private titles() As String
    Private values() As Double 'total =pass+Fail
    Private Pass() As Double
    Private Fail() As Double
    Private targets() As Double
    Private YieldValue() As Double


    Public Sub New(ByVal mytitle As String, ByVal mytitles() As String, ByVal myvalues() As Double, ByVal mytargets() As Double, ByVal MyYield() As Double, ByVal MyPass() As Double, ByVal MyFail() As Double)
        title = mytitle
        titles = mytitles
        values = myvalues
        targets = mytargets
        YieldValue = MyYield
        Pass = MyPass
        Fail = MyFail
        findMax()
    End Sub

    Private Function Scale2Fit(ByVal x As Double) As Double

        'If x - CType(x / 100, Integer) * 100 < 50 Then
        '    Return CType(x / 100, Integer) * 100 + 50
        'Else
        Return CType(x / 100, Integer) * 100 + 100

        ' End If



    End Function
    Public Function generateBitmap(ByVal length, ByVal width) As Bitmap
        mysize = New Size(length, width)
        Return createbitmap()
    End Function

    Public Function generateBitmap() As Bitmap
        mysize = New Size(800, 600)
        Return createbitmap()
    End Function

    Private Sub findMax()
        Dim x As Integer
        For x = 0 To values.Length - 1
            If values(x) > max Then
                max = Scale2Fit(values(x))
            End If
        Next
    End Sub

    Private Function createbitmap() As Bitmap
        Dim temp As New Bitmap(mysize.Width, mysize.Height, Imaging.PixelFormat.Format32bppArgb)

        If values.Length = 0 Then

            Dim mygraphics As System.Drawing.Graphics
            mygraphics = Graphics.FromImage(temp)
            mygraphics.Clear(Color.White)
            mygraphics.DrawString("No DATA", New Font("Arial", 18), Brushes.Red, 50, 20)
        Else
            Dim mygraphics As System.Drawing.Graphics
            mygraphics = Graphics.FromImage(temp)
            mygraphics.Clear(Color.White)
            'draw my lines
            Dim minwidth As Integer = CType((mysize.Width / 7), Integer)
            Dim maxwidth As Integer = CType(6 * (mysize.Width / 7), Integer)

            Dim stepwidth As Integer = CType((maxwidth - minwidth) / values.Length, Integer)

            Dim minheight As Integer = mysize.Height / 5
            Dim maxheight As Integer = 4 * (mysize.Height / 6)
            Dim mystep = (maxheight - minheight) / 5
            Dim tempsize As SizeF
            Dim tempState As System.Drawing.Drawing2D.GraphicsState
            Dim labelsize As Integer = 12
            If stepwidth / 2 < labelsize Then
                labelsize = stepwidth / 2
            End If

            mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(minheight, Integer), CType(minwidth, Integer), CType(maxheight, Integer))
            mygraphics.DrawLine(Pens.Black, CType(maxwidth, Integer), CType(minheight, Integer), CType(maxwidth, Integer), CType(maxheight, Integer))
            mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(maxheight, Integer), CType(maxwidth, Integer), CType(maxheight, Integer))

            Dim x As Integer

            'draw steps

            For x = 0 To 5
                tempsize = mygraphics.MeasureString((max - (x * max / 5)).ToString, New Font("Arial", 12))

                mygraphics.DrawString((max - (x * max / 5)).ToString, New Font("Arial", 10), Brushes.Black, minwidth - tempsize.Width - 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2))

                mygraphics.DrawLine(Pens.Black, minwidth - 5, CType(minheight + (x * mystep), Integer), minwidth, CType(minheight + (x * mystep), Integer))

                tempsize = mygraphics.MeasureString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10))
                mygraphics.DrawString((100 - (x * 100 / 5)).ToString & "%", New Font("Arial", 10), Brushes.Black, maxwidth + 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2))

                mygraphics.DrawLine(Pens.Black, maxwidth + 5, CType(minheight + (x * mystep), Integer), maxwidth, CType(minheight + (x * mystep), Integer))
            Next


            'draw bars

            Dim myBrush1, myBrush2 As System.Drawing.Drawing2D.LinearGradientBrush
            'create a rectangle object
            Dim myRectangle1 As Rectangle
            Dim myRectangle2 As Rectangle





            For x = 0 To values.Length - 1

                Dim Passheight As Integer = (Pass(x) / max) * (maxheight - minheight)
                Dim Failheight As Integer = (Fail(x) / max) * (maxheight - minheight)


                myRectangle1 = New Rectangle
                myRectangle2 = New Rectangle
                'create a rectangle objec0.05


                'fill the rectangle using the gradient brush


                If Passheight > 0 Then
                    myRectangle1 = New Rectangle(minwidth + (x * (stepwidth)) + (stepwidth * 0.1), maxheight - (Passheight), stepwidth * (0.4), Passheight)

                    myBrush1 = New System.Drawing.Drawing2D.LinearGradientBrush(rect:=myRectangle1, color1:=Color.White, color2:=Color.Green, _
                                 LinearGradientMode:=System.Drawing.Drawing2D.LinearGradientMode.Horizontal)
                    mygraphics.FillRectangle(brush:=myBrush1, rect:=myRectangle1)

                End If





                If Failheight > 0 Then
                    myRectangle2 = New Rectangle(minwidth + (x * (stepwidth)) + (stepwidth * 0.5), maxheight - (Failheight), stepwidth * (0.4), Failheight)



                    myBrush2 = New System.Drawing.Drawing2D.LinearGradientBrush(rect:=myRectangle2, color1:=Color.White, color2:=Color.Red, _
                                   LinearGradientMode:=System.Drawing.Drawing2D.LinearGradientMode.Horizontal)

                    mygraphics.FillRectangle(brush:=myBrush2, rect:=myRectangle2)


                End If




            Next

            'draw targets
            For x = 0 To values.Length - 1
                mygraphics.DrawLine(New Pen(Color.FromArgb(200, 150, 30, 255), 1), minwidth + (x * stepwidth), CType(minheight + ((1 - targets(x)) * (maxheight - minheight)), Integer), minwidth + ((x + 1) * stepwidth), CType(minheight + ((1 - targets(x)) * (maxheight - minheight)), Integer))
            Next


            'draw yield point

            For x = 0 To values.Length - 1
                ' mygraphics.DrawPie(Pens.Blue, 10, 10, 10, 10, 10, 10)
                '   mygraphics.DrawEllipse(New Pen(Color.Blue), New Rectangle(minwidth + (x * (stepwidth)) + (stepwidth * 0.5), CType(minheight + ((1 - YieldValue(x)) * (maxheight - minheight)), Integer), 4, 4))
                'link line between yield point
                If x > 0 Then
                    ' mygraphics.DrawLine(New Pen(Color.FromArgb(128, 255, 128, 128), 2), CType(minwidth + ((x - 1) * stepwidth) + (stepwidth * 0.5), Integer), CType(minheight + ((1 - YieldValue(x - 1)) * (maxheight - minheight)), Integer), CType(minwidth + ((x) * stepwidth + stepwidth * 0.5), Integer), CType(minheight + ((1 - YieldValue(x)) * (maxheight - minheight)), Integer))
                    mygraphics.DrawLine(New Pen(Color.Blue, 1), CType(minwidth + ((x - 1) * stepwidth) + (stepwidth * 0.5), Integer), CType(minheight + ((1 - YieldValue(x - 1)) * (maxheight - minheight)), Integer), CType(minwidth + ((x) * stepwidth + stepwidth * 0.5), Integer), CType(minheight + ((1 - YieldValue(x)) * (maxheight - minheight)), Integer))

                End If
            Next


            'draw text
            'title
            tempsize = mygraphics.MeasureString(title, New Font("Arial", 18))
            mygraphics.DrawString(title, New Font("Arial", 18), Brushes.Black, (mysize.Width / 2) - (tempsize.Width / 2), 20)


            For x = 0 To values.Length - 1
                tempsize = mygraphics.MeasureString(titles(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel))
                tempState = mygraphics.Save
                mygraphics.TranslateTransform((minwidth + (stepwidth / 2)) + (x * stepwidth), maxheight)
                mygraphics.RotateTransform(-45)
                mygraphics.TranslateTransform(-tempsize.Width, 0)
                mygraphics.DrawString(titles(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), Brushes.Black, 0, 0)
                mygraphics.Restore(tempState)
            Next

            tempsize = mygraphics.MeasureString("Yield Percentage", New Font("Arial", 12))
            tempState = mygraphics.Save

            mygraphics.TranslateTransform(mysize.Width - 15, 0)
            mygraphics.RotateTransform(90)
            mygraphics.TranslateTransform((mysize.Height / 2) - (tempsize.Width / 2), 0)

            mygraphics.DrawString("Yield Percentage", New Font("Arial", 12), Brushes.Black, -50, 0)
            mygraphics.Restore(tempState)

            tempsize = mygraphics.MeasureString("QTY", New Font("Arial", 12))
            tempState = mygraphics.Save

            mygraphics.TranslateTransform(15, 0)
            mygraphics.RotateTransform(-90)
            mygraphics.TranslateTransform(-(mysize.Height / 2) - (tempsize.Width / 2), 0)

            mygraphics.DrawString("QTY", New Font("Arial", 12), Brushes.Black, 50, -10)
            mygraphics.Restore(tempState)
        End If

        Return temp
       

    End Function

   
End Class


