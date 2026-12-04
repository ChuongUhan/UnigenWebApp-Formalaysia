
Partial Class UploadHDDSnFile
    Inherits System.Web.UI.Page
 
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click



        If FileUpload1.HasFile Then
            Try
                Dim FileName As String
                Dim FileSize As String
                Dim FileType As String
                Dim SONumber() As String

                ' Dim StorDir As String = "\\192.168.1.70\D:\Uploads\"
                Dim StorDir As String = "G:\HDDSN\"
                If FileUpload1.HasFile Then
                    Try
                        Dim RootFileName() As String

                        FileUpload1.SaveAs(StorDir & FileUpload1.FileName)

                        FileName = FileUpload1.PostedFile.FileName
                        RootFileName = FileName.Split("\")
                        FileName = RootFileName(UBound(RootFileName))
                        FileSize = FileUpload1.PostedFile.ContentLength
                        FileType = FileUpload1.PostedFile.ContentType
                        SONumber = FileName.Split(".")
                        HDDSN.InsertHDDSO(StorDir, FileType, FileName, FileSize, SONumber(0))
                        Response.Redirect("DataHome.aspx")

                    Catch ex As Exception
                        lblErr2.Text = "ERROR: " & ex.Message.ToString()
                        lblErr2.ForeColor = Drawing.Color.Red

                        Exit Sub
                    End Try
                Else
                    lblErr2.Text = "You have not specified a file."
                    lblErr2.ForeColor = Drawing.Color.Red

                    Exit Sub
                End If
            Catch ex As Exception
                lblErr2.Text = "ERROR: " & ex.Message.ToString()
                lblErr2.ForeColor = Drawing.Color.Red

                Exit Sub
            End Try
        Else
            lblErr2.Text = "You have not specified the upload file."
            lblErr2.ForeColor = Drawing.Color.Red

            Exit Sub
        End If

    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
