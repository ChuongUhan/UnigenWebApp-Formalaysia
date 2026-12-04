Imports System.Drawing
Imports System.Drawing.Imaging
Partial Class DailyAssyTestingYieldChart
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Sdate As String = Request.QueryString("Sdate")
        Dim Edate As String = Request.QueryString("Edate")
        Dim AssyNO As String = Request.QueryString("AssyNO")
        Dim ProcessID As Integer = Request.QueryString("ProcessID")


        'Dim Mytitles() As String
        'Dim myTotal() As Double
        'Dim MyTarget() As Double
        'Dim MyPass() As Double
        'Dim MyFail() As Double
        'Dim MyYield() As Double



        'Dim Mytitles() As ArrayList
        'Dim myTotal() As Double
        'Dim MyTarget() As Double
        'Dim MyPass() As Double
        'Dim MyFail() As Double
        'Dim MyYield() As ArrayList


        Dim m_dsDDC As System.Data.DataSet
        m_dsDDC = RPT.dsDailyAssyTestYield(Sdate, Edate, ProcessID, AssyNO)

        Dim temp As New GroupLineChart("Test Yield Chart", m_dsDDC.Tables(0))
        ' Dim temp As New GroupLineChart("Test Yield Chart", Mytitles, MyYield, MyTarget)

        ' Dim ObjBitmap As Bitmap = temp.generateBitmap(650, 300)
        Dim ObjBitmap As Bitmap = temp.generateBitmap(950, 350)



        Dim objGraphics As Graphics = Graphics.FromImage(ObjBitmap)
        Response.ContentType = "image/Jpeg"
        ObjBitmap.Save(Response.OutputStream, ImageFormat.Jpeg)
        objGraphics.Dispose()
        ObjBitmap.Dispose()

    End Sub

End Class
