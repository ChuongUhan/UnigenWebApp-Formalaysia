Imports System.data
Imports System.IO
Imports System.Drawing.Imaging
Imports System.Drawing



Partial Class PopUpImage
    Inherits System.Web.UI.Page

    'Protected Sub btnUpload_Click(ByVal sender As Object, ByVal e As EventArgs)

    '    Dim strImageName As String = txtName.Text.ToString()

    '    If FileUpload1.PostedFile IsNot Nothing AndAlso FileUpload1.PostedFile.FileName <> "" Then

    '        Dim strExtension As String = System.IO.Path.GetExtension(FileUpload1.FileName)

    '        If (strExtension.ToUpper() = ".JPG") Or (strExtension.ToUpper() = ".GIF") Then
    '            ' Resize Image Before Uploading to DataBase 

    '            Dim imageToBeResized As System.Drawing.Image = System.Drawing.Image.FromStream(FileUpload1.PostedFile.InputStream)

    '            Dim imageHeight As Integer = imageToBeResized.Height
    '            Dim imageWidth As Integer = imageToBeResized.Width
    '            Dim maxHeight As Integer = 240
    '            Dim maxWidth As Integer = 320

    '            imageHeight = (imageHeight * maxWidth) / imageWidth

    '            imageWidth = maxWidth

    '            If imageHeight > maxHeight Then
    '                imageWidth = (imageWidth * maxHeight) / imageHeight
    '                imageHeight = maxHeight
    '            End If

    '            Dim bitmap As New Bitmap(imageToBeResized, imageWidth, imageHeight)



    '            Dim stream As System.IO.MemoryStream = New MemoryStream()
    '            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg)
    '            stream.Position = 0
    '            Dim image As Byte() = New Byte(stream.Length) {}
    '            stream.Read(image, 0, image.Length)




    '            ' Create SQL Connection  
    '            Dim con As New SqlConnection()
    '            con.ConnectionString = ConfigurationManager.ConnectionStrings("ConnectionString").ConnectionString

    '            ' Create SQL Command  
    '            Dim cmd As New SqlCommand()
    '            cmd.CommandText = "INSERT INTO Images(ImageName,Image) VALUES (@ImageName,@Image)"
    '            cmd.CommandType = CommandType.Text
    '            cmd.Connection = con
    '            Dim ImageName As New SqlParameter("@ImageName", SqlDbType.VarChar, 50)
    '            ImageName.Value = strImageName.ToString()
    '            cmd.Parameters.Add(ImageName)
    '            Dim UploadedImage As New SqlParameter("@Image", SqlDbType.Image, image.Length)
    '            UploadedImage.Value = image
    '            cmd.Parameters.Add(UploadedImage)
    '            con.Open()
    '            Dim result As Integer = cmd.ExecuteNonQuery()
    '            con.Close()

    '            If result > 0 Then
    '                lblMessage.Text = "File Uploaded"
    '            End If
    '            GridView1.DataBind()
    '        End If
    '    End If
    'End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim ID As String = Request.QueryString("ID")
        Dim ds As DataSet = RPT.GetdsAttachement(ID)
        If ds.Tables(0).Rows.Count > 0 Then

            Dim FileID As Integer = CType(ds.Tables(0).Rows(0).Item(0), Integer)
            Dim FileName As String = CType(ds.Tables(0).Rows(0).Item(1), String)
            Dim Path As String = CType(ds.Tables(0).Rows(0).Item(2), String)
            Dim SaveAsFileName As String = CType(ds.Tables(0).Rows(0).Item(3), String)


            If SaveAsFileName.Contains(".jpg") Or SaveAsFileName.Contains(".gif") Or SaveAsFileName.Contains(".bmp") Then
                Dim fs As FileStream
                Dim strPath As String = Path ''"G:\testDownload\"

                fs = File.Open(strPath & SaveAsFileName, FileMode.Open)
                Dim bytBytes(fs.Length) As Byte
                fs.Read(bytBytes, 0, fs.Length)
                fs.Close()

                Dim IC As ImageConverter = New ImageConverter
                Dim img As System.Drawing.Image = CType(IC.ConvertFrom(bytBytes), System.Drawing.Image)

                Dim bitmap1 As Bitmap = New Bitmap(img)

                'resize image
                Dim imageHeight As Integer = bitmap1.Height
                Dim imageWidth As Integer = bitmap1.Width
                Dim maxHeight As Integer = 120 ' 240
                Dim maxWidth As Integer = 160 ' 320
                If imageHeight > maxHeight And imageWidth > maxWidth Then
                    imageWidth = (imageWidth * maxHeight) / imageHeight
                    ' imageHeight = maxHeight
                    imageHeight = (imageHeight * maxWidth) / imageWidth
                End If

                Dim bitmap2 As Bitmap = New Bitmap(bitmap1, imageWidth, imageHeight)




                Dim g As Graphics = Graphics.FromImage(bitmap2)
                Response.ContentType = "image/Jpeg"
                bitmap1.Save(Response.OutputStream, Imaging.ImageFormat.Jpeg)
                fs.Dispose()
                g.Dispose()
                bitmap1.Dispose()
                bitmap2.Dispose()
            Else
                Dim bitmap1 As Bitmap = New Bitmap(40, 60)
                Dim objGraphics As Graphics = Graphics.FromImage(bitmap1)
                objGraphics.Clear(Color.White)

                Dim objBrush As SolidBrush = New SolidBrush(Color.FromArgb(70, 20, 20))
                Dim FontTitle As Font = New System.Drawing.Font("Times New Roman", 12, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))

                objGraphics.DrawString("lotCode picture is not image file", fontTitle, objBrush, 10, 20)
                Response.ContentType = "image/Jpeg"
                bitmap1.Save(Response.OutputStream, ImageFormat.Jpeg)
                objGraphics.Dispose()
                bitmap1.Dispose()

            End If

        End If

    End Sub
End Class


