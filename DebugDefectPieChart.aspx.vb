Imports System.Data
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing
Partial Class DebugDefectPieChart
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load


        Dim Sdate As String = Request.QueryString("Sdate")

        Dim Edate As String = Request.QueryString("Edate")

        Dim WO As String = Request.QueryString("WO")

        Dim From As String = Request.QueryString("From")


        'Dim Sdate As String = "7/8/2010"

        'Dim Edate As String = "9/5/2010"

        'Dim WO As String = "430363"

        'Dim From As String = "Functional Test"


        Dim mytitles() As String

        Dim myValues() As Double
        Dim mytargets() As Double
        Dim m_dsDDC As System.Data.DataSet

        m_dsDDC = RPT.DsTop10SNDebugDefects(WO, Sdate, Edate, From)


        ReDim mytitles(m_dsDDC.Tables(0).Rows.Count - 1)

        ReDim myValues(m_dsDDC.Tables(0).Rows.Count - 1)

        ReDim mytargets(m_dsDDC.Tables(0).Rows.Count - 1)

        For I As Integer = 0 To m_dsDDC.Tables(0).Rows.Count - 1

            mytitles(I) = m_dsDDC.Tables(0).Rows(I)("Defect")

            myValues(I) = m_dsDDC.Tables(0).Rows(I)("Cnt")

            mytargets(I) = 0.95

            ' Response.Write(mytitles(I) & "," & myValues(I) & "," & mytargets(I) & "</br>")


        Next






        'Dim mytitles(5) As String
        'mytitles(0) = "TESTING 0"
        'mytitles(1) = "TEST1"
        'mytitles(2) = "TEST2"
        'mytitles(3) = "TEST3"
        'mytitles(4) = "TEST4"
        ''mytitles(5) = "TEST5"
        ''mytitles(6) = "TEST6"
        ''mytitles(7) = "TEST7"
        ''mytitles(8) = "TEST80"
        ''mytitles(9) = "TEST9"
        ''mytitles(10) = "TEST5"
        ''mytitles(11) = "TEST6"
        ''mytitles(12) = "TEST7"
        ''mytitles(13) = "TEST80"
        ''mytitles(14) = "TEST9"
        ' '' mytitles(15) = "TEST9"

        'Dim myValues(5) As Double
        'myValues(0) = 1
        'myValues(1) = 18
        'myValues(2) = 2
        'myValues(3) = 4
        'myValues(4) = 12
        ''myValues(5) = 6
        ''myValues(6) = 18
        ''myValues(7) = 5
        ''myValues(8) = 9
        ''myValues(9) = 50
        ''myValues(10) = 18
        ''myValues(11) = 5
        ''myValues(12) = 9
        ''myValues(13) = 50
        ''myValues(14) = 9
        ' '' myValues(15) = 50

        'Dim mytargets(5) As Double
        'mytargets(0) = 0.9
        'mytargets(1) = 0.9
        'mytargets(2) = 0.9
        'mytargets(3) = 0.9
        'mytargets(4) = 0.9
        ''mytargets(5) = 0.9
        ''mytargets(6) = 0.9
        ''mytargets(7) = 0.9
        ''mytargets(8) = 0.9
        ''mytargets(9) = 0.9
        ''mytargets(10) = 0.9
        ''mytargets(11) = 0.9
        ''mytargets(12) = 0.9
        ''mytargets(13) = 0.9
        ''mytargets(14) = 0.9
        '' mytargets(15) = 0.9

        Dim temp As New PieChart("Defect Distribution", mytitles, myValues, mytargets)

        ' temp.sortValues("ASC")
        Dim ObjBitmap As Bitmap = temp.generateBitmap(650, 300)
        Dim objGraphics As Graphics = Graphics.FromImage(ObjBitmap)
        Response.ContentType = "image/Jpeg"
        ObjBitmap.Save(Response.OutputStream, ImageFormat.Jpeg)
        objGraphics.Dispose()
        ObjBitmap.Dispose()

    End Sub

End Class
