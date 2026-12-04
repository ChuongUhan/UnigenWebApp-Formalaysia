Imports Microsoft.VisualBasic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Collections
Imports System.Web.UI.Page

Public Class LineChart




    Public Bitmapb As Bitmap
    Public strTitle As String = "Default Title"
    Public ArrayListchartValues As ArrayList = New ArrayList()
    Public ftXorigin As Single = 0
    Public ftYorigin As Single = 0

    Public ftScaleX, ftScaleY As Single
    Public ftXdivs As Single = 2
    Public ftYdivs As Single = 2
    Private intWidth, intHeight As Integer
    Private Graphicsg As Graphics
    Private Pagep As System.Web.UI.Page

    Structure datapoint

        Public ftx As Single
        Public fty As Single
        Public bolvalid As Boolean
    End Structure
    ''nitialize

    Public Sub New(ByVal intmyWidth As Integer, ByVal intmyHeight As Integer, ByVal myPage As System.Web.UI.Page)

        intWidth = intmyWidth
        intHeight = intmyHeight
        ftScaleX = intmyWidth
        ftScaleY = intmyHeight
        Bitmapb = New Bitmap(intmyWidth, intmyHeight)
        Graphicsg = Graphics.FromImage(Bitmapb)
        Pagep = myPage
    End Sub


    Public Sub AddValue(ByVal intx As Integer, ByVal inty As Integer)

        Dim myPoint As datapoint
        myPoint.ftx = intx
        myPoint.fty = inty
        myPoint.bolvalid = True
        ArrayListchartValues.Add(myPoint)

    End Sub
    Public Sub Draw()
        Dim inti
        Dim ftx, fty, ftx0, fty0 As Single
        Dim strmyLabel As String
        Dim penblackPen As Pen = New Pen(Color.Black, 1)
        Dim BrushblackBrush As Brush = New SolidBrush(Color.Black)
        Dim FontaxesFont As Font = New Font("arial", 10)
        'Dim tempState As System.Drawing.Drawing2D.GraphicsState
        ''first establish working area

        Pagep.Response.ContentType = "image/jpeg"
        Graphicsg.FillRectangle(New SolidBrush(Color.LightYellow), 0, 0, intWidth, intHeight)
        Dim intChartInset As Integer = 50
        Dim intChartWidth As Integer = intWidth - (2 * intChartInset)
        Dim intChartHeight As Integer = intHeight - (2 * intChartInset)
        Graphicsg.DrawRectangle(New Pen(Color.Black, 1), intChartInset, intChartInset, intChartWidth, intChartHeight)
        ''must draw all text items before doing the rotate below
        Graphicsg.DrawString(strTitle, New Font("arial", 14), BrushblackBrush, intWidth / 3, 10)
        ''draw X axis labels
        For inti = 0 To ftXdivs
            ftx = intChartInset + (inti * intChartWidth) / ftXdivs
            fty = intChartHeight + intChartInset
            strmyLabel = (ftXorigin + (ftScaleX * inti / ftXdivs)).ToString()
            ' Graphicsg.DrawString(strmyLabel, FontaxesFont, BrushblackBrush, ftx - 4, fty + 10)


            'tempState = Graphicsg.Save
            'Graphicsg.RotateTransform(-45)
            'Graphicsg.Restore(tempState)


            Graphicsg.DrawLine(penblackPen, ftx, fty + 2, ftx, fty - 2)

        Next

        ''draw Y axis labels
        For inti = 0 To ftYdivs
            ftx = intChartInset
            fty = intChartHeight + intChartInset - (inti * intChartHeight / ftYdivs)
            strmyLabel = (ftYorigin + (ftScaleY * inti / ftYdivs)).ToString()
            Graphicsg.DrawString(strmyLabel, FontaxesFont, BrushblackBrush, 5, fty - 6)
            Graphicsg.DrawLine(penblackPen, ftx + 2, fty, ftx - 2, fty)
        Next

        ''transform drawing coords to lower-left (0,0)

        Graphicsg.RotateTransform(180)
        Graphicsg.TranslateTransform(0, -intHeight)
        Graphicsg.TranslateTransform(-intChartInset, intChartInset)
        Graphicsg.ScaleTransform(-1, 1)



        'draw chart data

        Dim datapointprevPoint As datapoint = New datapoint()
        datapointprevPoint.bolvalid = False

        For Each myPoint As datapoint In ArrayListchartValues

            If datapointprevPoint.bolvalid = True Then
                ftx0 = intChartWidth * (datapointprevPoint.ftx - ftXorigin) / ftScaleX
                fty0 = intChartHeight * (datapointprevPoint.fty - ftYorigin) / ftScaleY
                ftx = intChartWidth * (myPoint.ftx - ftXorigin) / ftScaleX
                fty = intChartHeight * (myPoint.fty - ftYorigin) / ftScaleY
                Graphicsg.DrawLine(penblackPen, ftx0, fty0, ftx, fty)
                Graphicsg.FillEllipse(BrushblackBrush, ftx0 - 2, fty0 - 2, 4, 4)
                Graphicsg.FillEllipse(BrushblackBrush, ftx - 2, fty - 2, 4, 4)
            End If

            datapointprevPoint = myPoint

        Next

        ''finally send graphics to browser
        Bitmapb.Save(Pagep.Response.OutputStream, ImageFormat.Jpeg)

    End Sub
       sub  LineChart()
        Graphicsg.Dispose()
        Bitmapb.Dispose()
    End Sub


End Class
