Imports System.IO
Imports System.Data

Partial Class HDDFileDownload
    Inherits System.Web.UI.Page

    Dim dsHDDSO As dataset
    Private Sub Download(ByVal FileName As String, ByVal Path As String)
        'Dim fs As FileStream
        '' Dim strContentType As String
        'Dim strPath As String = Path ''"G:\testDownload\"
        'Dim strFileName As String = FileName  '  "asp2excel.txt"

        'fs = File.Open(strPath & strFileName, FileMode.Open)
        'Dim bytBytes(fs.Length) As Byte
        'fs.Read(bytBytes, 0, fs.Length)
        'fs.Close()
        'Response.AddHeader("Content-disposition", "attachment; filename=" & strFileName)
        'Response.ContentType = "application/octet-stream"
        'Response.BinaryWrite(bytBytes)
        'Response.End()

        If IsPostBack Then
            Dim fs As FileStream
            Dim strPath As String = Path ''"G:\testDownload\"
            Dim strFileName As String = FileName  '  "asp2excel.txt"

            fs = File.Open(strPath & strFileName, FileMode.Open)
            Dim bytBytes(fs.Length) As Byte
            fs.Read(bytBytes, 0, fs.Length)
            fs.Close()
            Response.AddHeader("Content-disposition", "attachment; filename=" & strFileName)
            Response.ContentType = "application/octet-stream"
            Response.BinaryWrite(bytBytes)
            Response.End()
        End If


    End Sub

   

    Protected Sub GVSo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GVSo.RowCommand


        If (e.CommandName = "Download") Then
            'Dim index As Integer = Convert.ToInt32(e.CommandArgument)
            'Dim dt As System.Data.DataTable = CType(ViewState("Attachement"), System.Data.DataTable)
            'Dim row As GridViewRow = GVSo.Rows(index)
            'Dim FileName, Path As String
            'FileName = row.Cells(1).Text
            'Path = row.Cells(2).Text
            'Download(FileName, Path)


            Dim index As Integer = Convert.ToInt32(e.CommandArgument)
            Dim dt As System.Data.DataTable = CType(ViewState("Attachement"), System.Data.DataTable)
            Dim FileName, Path As String
            FileName = dt.Rows(index)("FileName")
            Path = dt.Rows(index)("StoreDirectory")
            Download(FileName, Path)
        End If
    End Sub



    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then
            Try

                Dim dsHDDSO As DataSet
                dsHDDSO = HDDSN.DsHDDSO(txtSO.Text.Trim)
                Dim dt As System.Data.DataTable
                dt = dsHDDSO.Tables(0)
                ViewState("Attachement") = dt
                Dim dtvHDD As New DataView(dt)
                dtvHDD.RowFilter = "FileName NOT IS NULL"
                GVSo.DataSource = dtvHDD
                GVSo.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("HDDHome.aspx")
    End Sub
End Class
