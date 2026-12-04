Imports System.IO
Partial Class NCRupload
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ViewState("ID") = Request.QueryString("ID")
        ViewState("User") = Request.QueryString("User")
    End Sub

    Protected Sub btmUpload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btmUpload.Click
        Dim uploadedFiles As HttpFileCollection = Request.Files


        Dim i As Integer = 0
        Dim filepath As String = "G:\NCRyAttachment\"
        Do Until i = uploadedFiles.Count
            Dim userPostedFile As HttpPostedFile = uploadedFiles(i)

            Try
                If (userPostedFile.ContentLength > 0) Then
                    Dim FileName As String
                    Dim FileSize As String
                    Dim FileType As String

                    userPostedFile.SaveAs(filepath & "\" & Path.GetFileName(userPostedFile.FileName))
                    FileName = Path.GetFileName(userPostedFile.FileName)
                    FileType = userPostedFile.ContentType
                    FileSize = userPostedFile.ContentLength
                    NCR.InsertNCRAttachment(CType(ViewState("ID"), Integer), filepath, FileType, FileName, FileSize, ViewState("User"))
                End If
            Catch ex As Exception
                Response.Write(ex.Message)
            End Try
            i += 1
        Loop
        Response.Redirect("NCRupload.aspx?ID=" & ViewState("ID") & "&User=" & ViewState("User"), False)
    End Sub

  
End Class
