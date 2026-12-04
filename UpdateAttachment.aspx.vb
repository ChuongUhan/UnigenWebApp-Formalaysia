Imports System.data
Imports System.IO

Partial Class UpdateAttachment
    Inherits System.Web.UI.Page
    Dim ds As DataSet
    Protected Sub btnSearch_ServerClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.ServerClick

        If IsPostBack Then
            ds = Nothing
            ViewState("MyTable") = Nothing
            ds = ReceivingDB.GetAttachedFile(Text2.Value.Trim)
            ViewState("MyTable") = ds.Tables(0)
            If CType(ViewState("MyTable"), DataTable).Rows.Count > 0 Then
                If Not CType(ViewState("MyTable"), DataTable).Rows(0).IsNull(0) Then
                    GridViewMatrix.DataSource = ViewState("MyTable")
                    GridViewMatrix.DataBind()
                Else
                    MessageBox("Please provide correct file name to be updated")
                    Text2.Focus()
                End If
            Else
                MessageBox("No info can be found")
                Text2.Focus()
            End If
        End If
    End Sub


    Sub Update(ByVal RowIndex As Integer)


        Try

            If Not ViewState("MyTable") Is Nothing Then
                If CType(ViewState("MyTable"), DataTable).Rows.Count > 0 And RowIndex <> Nothing Then
                    Dim FileID As Integer = CType(CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(0), Integer)
                    Dim FileName As String = CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(1)
                    Dim StorDir As String = CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(2)
                    Dim SaveAsF As String = CType(CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(3), String)
                    ' UpdateAttacheFile(FileID)
                    Dim FileSize As String
                    Dim FileType As String '

                    If FileUpload1.HasFile Then
                        Dim fileExt As String = Path.GetExtension(FileUpload1.PostedFile.FileName)
                        Dim NewFileName As String = Path.GetFileNameWithoutExtension(FileUpload1.PostedFile.FileName) 'FileUpload1.FileName
                        Dim SaveAsFileName As String = NewFileName & "_" & DateTime.Now.Ticks.ToString() & fileExt ' & Common.GetUniqueKey()
                        FileUpload1.SaveAs(StorDir & SaveAsFileName)
                        FileName = FileUpload1.FileName

                        FileSize = FileUpload1.PostedFile.ContentLength
                        FileType = FileUpload1.PostedFile.ContentType
                        ReceivingDB.updateAttachedFile(StorDir, FileType, FileName, FileSize, llbuser.Text, FileID, SaveAsFileName)

                    Else
                        FileUpload1.Focus()
                        MessageBox("Please provide a new file")
                        Exit Sub
                    End If
                    DeleteFile(SaveAsF, StorDir)
                Else
                    MessageBox("Please specify file name which to be updated.")
                    Text2.Focus()
                End If
            Else
                MessageBox("Please Search files which may need to update.")
                Text2.Focus()
            End If
        Catch ex As Exception
            MessageBox(ex.Message)
        End Try
    End Sub

    'Function UpdateAttacheFile(ByVal FileID As Integer) As Boolean
    '    Dim FileName As String
    '    Dim FileSize As String
    '    Dim FileType As String
    '    Dim StorDir As String = "G:\IQCFile\"
    '    Dim SaveAsFileName As String = Common.GetUniqueKey()
    '    If FileUpload1.HasFile Then
    '        Try
    '            FileUpload1.SaveAs(StorDir & FileUpload1.FileName)
    '            '' FileName = FileUpload1.PostedFile.FileName
    '            FileName = FileUpload1.FileName
    '            FileSize = FileUpload1.PostedFile.ContentLength
    '            FileType = FileUpload1.PostedFile.ContentType
    '            ReceivingDB.updateAttachedFile(StorDir, FileType, FileName, FileSize, "PP", FileID, SaveAsFileName)
    '        Catch ex As Exception
    '            Throw
    '        End Try
    '    Else
    '        Response.Write("sdd") ' Return False
    '    End If

    'End Function





    Private Sub DeleteFile(ByVal FileName As String, ByVal Path As String)
        Try

     
            ' Dim fs As FileStream
            Dim strPath As String = Path ''"G:\testDownload\"
            Dim strFileName As String = FileName  '  "asp2excel.txt"
            ''  fs = File.Open(strPath & strFileName, FileMode.Open)
            If System.IO.File.Exists(strPath & strFileName) Then
                System.IO.File.Delete(strPath & strFileName)
            Else
                MessageBox("no file found")
            End If
        Catch ex As Exception
            MessageBox(ex.Message)
        End Try
    End Sub



    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"

        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

    End Sub
 

    'Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
    Sub Download(ByVal Rowindex As Integer)

        If IsPostBack Then
            ' Dim FileName As String = CType(ViewState("MyTable"), DataTable).Rows(0).Item(1)
            '  Dim Path As String = CType(ViewState("MyTable"), DataTable).Rows(0).Item()
            ' Dim FileID As Integer = CType(CType(ViewState("MyTable"), DataTable).Rows(0).Item(0), Integer)
            '  Dim SaveAsFileName As String = CType(CType(ViewState("MyTable"), DataTable).Rows(0).Item(7), String)

            Dim FileID As Integer = CType(CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(0), Integer)
            Dim FileName As String = CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(1)
            Dim Path As String = CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(2)
            Dim SaveAsFileName As String = CType(CType(ViewState("MyTable"), DataTable).Rows(RowIndex).Item(3), String)



            ' UpdateAttacheFile(FileID)

            Dim fs As FileStream
            Dim strPath As String = Path ''"G:\testDownload\"
            Dim strFileName As String = FileName  '  "asp2excel.txt"

            fs = File.Open(strPath & SaveAsFileName, FileMode.Open)
            Dim bytBytes(fs.Length) As Byte
            fs.Read(bytBytes, 0, fs.Length)
            fs.Close()
            Response.Clear()
            Response.AddHeader("Content-disposition", "attachment; filename=" & FileName)
            Response.ContentType = "application/octet-stream"
            ' Response.TransmitFile(MapPath("G:\TempUploadFiles\" & FileName))
            ' Response.TransmitFile(Server.MapPath("~/WordDocs/1234543.doc"))
            Response.Cache.SetCacheability(HttpCacheability.NoCache)


            Response.BinaryWrite(bytBytes)

            Response.End()
        End If
    End Sub
    Protected Sub Check_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim Rbtnlst As RadioButton = CType(sender, RadioButton)
        Dim row As GridViewRow = CType(Rbtnlst.NamingContainer, GridViewRow)
        'Dim mySelectValue As Integer = CType(Rbtnlst.Text, Integer)
        Dim RowID As Integer = row.RowIndex
        Literal2.Text = CType(RowID, String)
        Literal1.Text = "<div style='background-color:Transparent;color:Blue'>Selected File Name :" & row.Cells(2).Text & "</div>"
        For Each myGridrow As GridViewRow In GridViewMatrix.Rows
            If myGridrow.RowIndex <> RowID Then
                Dim rbtn As RadioButton = CType(myGridrow.FindControl("RadioButton1"), System.Web.UI.WebControls.RadioButton)
                rbtn.Checked = False
            End If
        Next
    End Sub
    
    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        If Literal2.Text = "" Then
            MessageBox("Please specify file name which to be updated.")
            Text2.Focus()
        Else
            Update(CType(Literal2.Text, Integer))
            Literal3.Text = "<div style='background-color:Transparent;color:Blue'>" & Literal1.Text & "has been updated.</div>"

        End If

    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        Download(CType(Literal2.Text, Integer))
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        llbuser.Text = Session("User")

    End Sub

    Protected Sub GridViewMatrix_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridViewMatrix.SelectedIndexChanged

    End Sub
End Class
