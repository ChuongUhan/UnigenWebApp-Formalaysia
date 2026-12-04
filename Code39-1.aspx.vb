Imports System.Data
Imports System.IO
Imports System.Drawing.Imaging

Partial Class Code39_1
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            'Dim Input As String = Session("WO").ToString
            Dim Input As String = UCase(Request.QueryString("id"))
            ' Dim Input As String = "543543534"
            Dim ValidInput As String = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%*"
            Dim ValidCodes As String = "4191459566472786097041902596264733841710595784729059950476626106644590602984801043246599624767444602600464775861090446866032248034439186013047842447705803036526582823575858090365863556658042365383495434978353624150635770"
            Dim i As Integer
            For i = 1 To Input.Length
                If InStr(1, ValidInput, Mid(Input, i, 1)) = 0 Then
                    Response.Write("Invalid input")
                    Response.End()
                End If
            Next
            Input = UCase(IIf(Left(Input, 1) = "*", "", "*") & Input & IIf(Right(Input, 1) = "*", "", "*"))
            Dim bmp As System.Drawing.Bitmap = New System.Drawing.Bitmap(Input.Length * 16, 25)
            Dim g As System.Drawing.Graphics = System.Drawing.Graphics.FromImage(bmp)
            ' g.FillRectangle(New SolidBrush(Color.White), 0, 0, Input.Length * 16, 50)
            g.FillRectangle(New System.Drawing.SolidBrush(System.Drawing.Color.White), 0, 0, Input.Length * 16, 25)
            Dim p As New System.Drawing.Pen(System.Drawing.Color.Black, 1)
            Dim BarValue, BarX As Integer
            Dim BarSlice As Short
            For i = 1 To Input.Length
                Try
                    BarValue = Val(Mid(ValidCodes, ((InStr(1, ValidInput, Mid(Input, i, 1)) - 1) * 5) + 1, 5))
                    BarValue = IIf(BarValue = 0, 36538, BarValue)
                    For BarSlice = 15 To 0 Step -1
                        If BarValue >= 2 ^ BarSlice Then
                            g.DrawLine(p, BarX, 0, BarX, 50)
                            BarValue = BarValue - (2 ^ BarSlice)
                        End If
                        BarX += 1
                    Next
                Catch
                End Try
            Next
            bmp.Save(Response.OutputStream, System.Drawing.Imaging.ImageFormat.Gif)
            g.Dispose()
            bmp.Dispose()
        Catch ER As Exception
            Response.Write(ER.Message)
        End Try
    End Sub
End Class
