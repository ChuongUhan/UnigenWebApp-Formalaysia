'Imports System.Data
'Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing
Imports System.ComponentModel

<DataObject(True)> _
Public Class BarChart
    Private mysize As Size
    Private title As String
    Private max As Double = 0
    Private titles() As String
    Private values() As Double
    Private targets() As Double

    Private mycolors(12) As Color

    Public Sub New(ByVal mytitle As String, ByVal mytitles() As String, ByVal myvalues() As Double, ByVal mytargets() As Double)
        title = mytitle
        titles = mytitles
        values = myvalues
        targets = mytargets
        findMax()
        setupcolors()

    End Sub
    Private Sub setupcolors()
        mycolors(0) = Color.Red
        mycolors(1) = Color.Blue
        mycolors(2) = Color.Orange
        mycolors(3) = Color.Indigo
        mycolors(4) = Color.Yellow
        mycolors(5) = Color.Green
        mycolors(6) = Color.Cyan
        mycolors(7) = Color.Pink
        mycolors(8) = Color.Brown
        mycolors(9) = Color.Lime
        mycolors(10) = Color.Fuchsia
        mycolors(11) = Color.Gold
        mycolors(12) = Color.LightGray

    End Sub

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
                max = values(x)
            End If
        Next
    End Sub

    Private Function createbitmap() As Bitmap
        Dim temp As New Bitmap(mysize.Width, mysize.Height, Imaging.PixelFormat.Format32bppArgb)

        Dim mygraphics As System.Drawing.Graphics
        mygraphics = Graphics.FromImage(temp)
        mygraphics.Clear(Color.White)
        'draw my lines
        Dim minwidth As Integer = mysize.Width / 7
        Dim maxwidth As Integer = 6 * (mysize.Width / 7)
        Dim stepwidth As Integer = (maxwidth - minwidth) / values.Length

        Dim minheight As Integer = mysize.Height / 5
        Dim maxheight As Integer = 4 * (mysize.Height / 6)
        Dim mystep = (maxheight - minheight) / 5
        Dim tempsize As SizeF
        Dim tempState As System.Drawing.Drawing2D.GraphicsState
        Dim labelsize As Integer = 10
        If stepwidth / 2 < labelsize Then
            labelsize = stepwidth / 2
        End If

        mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(minheight, Integer), CType(minwidth, Integer), CType(maxheight, Integer))
        mygraphics.DrawLine(Pens.Black, CType(maxwidth, Integer), CType(minheight, Integer), CType(maxwidth, Integer), CType(maxheight, Integer))
        mygraphics.DrawLine(Pens.Black, CType(minwidth, Integer), CType(maxheight, Integer), CType(maxwidth, Integer), CType(maxheight, Integer))

        Dim x As Integer

        'draw steps

        For x = 0 To 5
            tempsize = mygraphics.MeasureString((max - (x * max / 5)).ToString, New Font("Arial", 10))

            mygraphics.DrawString((max - (x * max / 5)).ToString, New Font("Arial", 10), Brushes.Black, minwidth - tempsize.Width - 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2))

            mygraphics.DrawLine(Pens.Black, minwidth - 5, CType(minheight + (x * mystep), Integer), minwidth, CType(minheight + (x * mystep), Integer))

            tempsize = mygraphics.MeasureString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10))
            mygraphics.DrawString((100 - (x * 100 / 5)).ToString, New Font("Arial", 10), Brushes.Black, maxwidth + 10, CType(minheight + (x * mystep), Integer) - (tempsize.Height / 2))

            mygraphics.DrawLine(Pens.Black, maxwidth + 5, CType(minheight + (x * mystep), Integer), maxwidth, CType(minheight + (x * mystep), Integer))
        Next


        'draw bars
        For x = 0 To values.Length - 1

            Dim height As Integer = (values(x) / max) * (maxheight - minheight)
            Dim tempColor As Color
            If x > mycolors.Length - 1 Then
                Dim rgb(2) As Byte
                System.Security.Cryptography.RandomNumberGenerator.Create.GetBytes(rgb)

                tempColor = Color.FromArgb(255, rgb(0), rgb(1), rgb(2))
            Else
                tempColor = mycolors(x)
            End If
            mygraphics.FillRectangle(New SolidBrush(tempColor), New Rectangle(minwidth + (x * (stepwidth)) + (stepwidth * 0.1), maxheight - (height), stepwidth * (0.8), height))
        Next

        'draw targets
        For x = 0 To targets.Length - 1
            mygraphics.DrawLine(New Pen(Color.FromArgb(200, 150, 150, 255), 2), minwidth + (x * stepwidth), CType(minheight + ((1 - targets(x)) * (maxheight - minheight)), Integer), minwidth + ((x + 1) * stepwidth), CType(minheight + ((1 - targets(x)) * (maxheight - minheight)), Integer))
        Next


        'draw text
        'title
        tempsize = mygraphics.MeasureString(title, New Font("Arial", 20))
        mygraphics.DrawString(title, New Font("Arial", 20), Brushes.Black, (mysize.Width / 2) - (tempsize.Width / 2), 20)


        For x = 0 To titles.Length - 1
            tempsize = mygraphics.MeasureString(titles(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel))
            tempState = mygraphics.Save
            mygraphics.TranslateTransform((minwidth + (stepwidth / 2)) + (x * stepwidth), maxheight)
            mygraphics.RotateTransform(-45)
            mygraphics.TranslateTransform(-tempsize.Width, 0)
            mygraphics.DrawString(titles(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), Brushes.Black, 0, 0)
            mygraphics.Restore(tempState)
        Next

        tempsize = mygraphics.MeasureString("Target Percentage", New Font("Arial", 15))
        tempState = mygraphics.Save
        mygraphics.TranslateTransform(mysize.Width - 15, 0)
        mygraphics.RotateTransform(90)
        mygraphics.TranslateTransform((mysize.Height / 2) - (tempsize.Width / 2), 0)

        mygraphics.DrawString("Target Percentage", New Font("Arial", 15), Brushes.Black, 0, 0)
        mygraphics.Restore(tempState)

        tempsize = mygraphics.MeasureString("Value", New Font("Arial", 15))
        tempState = mygraphics.Save
        mygraphics.TranslateTransform(15, 0)
        mygraphics.RotateTransform(-90)
        mygraphics.TranslateTransform(-(mysize.Height / 2) - (tempsize.Width / 2), 0)

        mygraphics.DrawString("Value", New Font("Arial", 15), Brushes.Black, 0, 0)
        mygraphics.Restore(tempState)




        Return temp

    End Function

    Public Sub sortValues(ByVal direction As String)
        Dim done As Boolean
        Select Case direction

            Case "ASC"
                done = False

                While Not done
                    done = True
                    Dim tempDouble As Double
                    Dim tempString As String

                    Dim x As Integer
                    For x = 0 To values.Length - 2
                        If values(x) > values(x + 1) Then
                            'swap two values
                            tempDouble = values(x)
                            values(x) = values(x + 1)
                            values(x + 1) = tempDouble

                            tempDouble = targets(x)
                            targets(x) = targets(x + 1)
                            targets(x + 1) = tempDouble

                            tempString = titles(x)
                            titles(x) = titles(x + 1)
                            titles(x + 1) = tempString
                            done = False
                        End If
                    Next
                End While
            Case "DESC"
                done = False
                While Not done
                    done = True
                    Dim tempDouble As Double
                    Dim tempString As String

                    Dim x As Integer
                    For x = 0 To values.Length - 2
                        If values(x) < values(x + 1) Then
                            'swap two values
                            tempDouble = values(x)
                            values(x) = values(x + 1)
                            values(x + 1) = tempDouble

                            tempDouble = targets(x)
                            targets(x) = targets(x + 1)
                            targets(x + 1) = tempDouble

                            tempString = titles(x)
                            titles(x) = titles(x + 1)
                            titles(x + 1) = tempString
                            done = False
                        End If
                    Next
                End While
        End Select
    End Sub
End Class
