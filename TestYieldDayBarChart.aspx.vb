Imports System.Data
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing
Partial Class TestYieldDayBarChart
    Inherits System.Web.UI.Page

 

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Sdate As String = Request.QueryString("Sdate")
        Dim Edate As String = Request.QueryString("Edate")
        Dim WO As String = Request.QueryString("WO")
        Dim ProcessID As Integer = Request.QueryString("ProcessID")
        'Dim Sdate As String = "7/8/2010"
        'Dim Edate As String = "9/16/2010"
        'Dim WO As String = "430363"
        'Dim ProcessID As Integer = 13
        Dim Mytitles() As String
        Dim myTotal() As Double
        Dim MyTarget() As Double
        Dim MyPass() As Double
        Dim MyFail() As Double
        Dim MyYield() As Double

        Dim m_dsDDC As System.Data.DataSet
        m_dsDDC = RPT.GetdsDailyTestYield(Sdate, Edate, WO, ProcessID)

        ReDim Mytitles(m_dsDDC.Tables(0).Rows.Count - 1)
        ReDim myTotal(m_dsDDC.Tables(0).Rows.Count - 1)
        ReDim MyTarget(m_dsDDC.Tables(0).Rows.Count - 1)

        ReDim MyPass(m_dsDDC.Tables(0).Rows.Count - 1)
        ReDim MyFail(m_dsDDC.Tables(0).Rows.Count - 1)
        ReDim MyYield(m_dsDDC.Tables(0).Rows.Count - 1)


        'Dim DailyYield As Double = 0


        For I As Integer = 0 To m_dsDDC.Tables(0).Rows.Count - 1


            Mytitles(I) = m_dsDDC.Tables(0).Rows(I)("Date1")
            myTotal(I) = m_dsDDC.Tables(0).Rows(I)("TalRevcQty")

            MyPass(I) = m_dsDDC.Tables(0).Rows(I)("TPassQty")
            MyFail(I) = m_dsDDC.Tables(0).Rows(I)("TfailQty")
            MyYield(I) = m_dsDDC.Tables(0).Rows(I)("AccPassQty") / m_dsDDC.Tables(0).Rows(I)("KitQty")
            

            MyTarget(I) = 0.98


           

        Next

        Dim temp As New YieldBarChart("Test Yield Chart", Mytitles, myTotal, MyTarget, MyYield, MyPass, MyFail)


        ' Dim ObjBitmap As Bitmap = temp.generateBitmap(650, 300)

        Dim ObjBitmap As Bitmap = temp.generateBitmap(700, 330)



        Dim objGraphics As Graphics = Graphics.FromImage(ObjBitmap)
        Response.ContentType = "image/Jpeg"
        ObjBitmap.Save(Response.OutputStream, ImageFormat.Jpeg)
        objGraphics.Dispose()
        ObjBitmap.Dispose()

    End Sub

End Class

