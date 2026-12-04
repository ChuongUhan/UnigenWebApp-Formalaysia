Imports System.Data
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing

Imports System.ComponentModel

<DataObject(True)> _
Public Class PieChart
    Private mysize As Size
    Private title As String
    Private total As Double = 0
    Private titles() As String
    Private values() As Double
    Private targets() As Double

    Private mycolors(12) As Color

    Public Sub New(ByVal mytitle As String, ByVal mytitles() As String, ByVal myvalues() As Double, ByVal mytargets() As Double)
        title = mytitle
        titles = mytitles
        values = myvalues
        targets = mytargets
        findTotal()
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

    Private Sub findTotal()
        Dim x As Integer
        For x = 0 To values.Length - 1
            total += values(x)
        Next
    End Sub

    Private Function createbitmap() As Bitmap
        Dim temp As New Bitmap(mysize.Width, mysize.Height, Imaging.PixelFormat.Format32bppArgb)

        Dim mygraphics As System.Drawing.Graphics
        mygraphics = Graphics.FromImage(temp)
        mygraphics.Clear(Color.White)
        'draw my lines
        Dim minwidth As Integer = mysize.Width / 7
        'Dim maxwidth As Integer = 6 * (mysize.Width / 7)
        'Dim stepwidth As Integer = (maxwidth - minwidth) / values.Length

        Dim minheight As Integer = mysize.Height / 5
        Dim maxheight As Integer = 4 * (mysize.Height / 5)
        Dim mystep = (maxheight - minheight) / 5
        Dim tempsize As SizeF
        Dim tempState As System.Drawing.Drawing2D.GraphicsState


        Dim radius As Integer = (1 / 3) * mysize.Height
        If radius > (1 / 4) * mysize.Width Then
            radius = (1 / 4) * mysize.Width
        End If

        Dim legendStart As Point = New Point((2 * minwidth) + (2 * radius), maxheight) ' minheight)
        Dim legendStep As Integer = 14 '(maxheight - minheight) / values.Length

        Dim x As Integer

        Dim labelsize As Integer = 12
        'If labelsize < legendStep Then
        '    labelsize = legendStep
        'End If


        'draw Pies

        Dim currentAngle As Double = 0
        Dim out As Integer = 10
        For x = 0 To values.Length - 1

            Dim sweep As Double = (values(x) / total) * 360
            Dim tempColor As Color
            If x > mycolors.Length - 1 Then
                Dim rgb(2) As Byte
                System.Security.Cryptography.RandomNumberGenerator.Create.GetBytes(rgb)

                tempColor = Color.FromArgb(255, rgb(0), rgb(1), rgb(2))
            Else
                tempColor = mycolors(x)
            End If
            mygraphics.FillPie(New SolidBrush(tempColor), New Rectangle(minwidth, minheight, radius * 2, radius * 2), currentAngle, sweep)

            'mygraphics.FillPie(New SolidBrush(tempColor), New Rectangle(minwidth + (x * (stepwidth)) + (stepwidth * 0.1), maxheight - (height), stepwidth * (0.8), height))

            'draw legend value
            '  mygraphics.FillRectangle(New SolidBrush(tempColor), New Rectangle(legendStart.X, legendStart.Y + (x * legendStep), legendStep * 0.8, legendStep * 0.8))
            ' mygraphics.FillRectangle(New SolidBrush(tempColor), New Rectangle(legendStart.X, legendStart.Y + (x * legendStep), 12, 12)) 'legendStep * 0.8, legendStep * 0.8))
            '  mygraphics.DrawString(titles(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), Brushes.Black, legendStart.X + (1.5 * legendStep), legendStart.Y + (x * legendStep))

            mygraphics.FillRectangle(New SolidBrush(tempColor), New Rectangle(legendStart.X, legendStart.Y - (x * legendStep), 12, 12)) 'legendStep * 0.8, legendStep * 0.8))
            mygraphics.DrawString(titles(x), New Font("Arial", labelsize, FontStyle.Regular, GraphicsUnit.Pixel), Brushes.Black, legendStart.X + (1.5 * legendStep), legendStart.Y - (x * legendStep))



            'draw info

            tempState = mygraphics.Save

            Dim tempstring As String = values(x).ToString + ", " + (values(x) * 100 / total).ToString("##.##") + "%"
            tempsize = mygraphics.MeasureString(tempstring, New Font("Arial", 10))

            mygraphics.TranslateTransform(minwidth + radius, minheight + radius)
            mygraphics.RotateTransform(currentAngle + (sweep / 2))
            mygraphics.TranslateTransform(radius, 0)
            mygraphics.DrawLine(Pens.Black, 0, 0, out, 0)
            mygraphics.TranslateTransform(out + 20, 0)
            mygraphics.RotateTransform(-1 * (currentAngle + (sweep / 2)))
            mygraphics.DrawString(tempstring, New Font("Arial", 10), Brushes.Black, -tempsize.Width / 2, -tempsize.Height / 2)

            mygraphics.Restore(tempState)

            If out = 10 Then
                out = 40
            Else
                out = 10
            End If
            currentAngle += sweep
        Next


        'draw text
        'title
        tempsize = mygraphics.MeasureString(title, New Font("Arial", 20))
        'mygraphics.DrawString(title, New Font("Arial", 18), Brushes.BlueViolet, (mysize.Width / 2) - (tempsize.Width / 2), 20)
        mygraphics.DrawString(title, New Font("Arial", 18), Brushes.BlueViolet, legendStart.X, 20)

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
