Imports System.IO
Imports System.Data
Partial Class NCRDownload
    Inherits System.Web.UI.Page


    Private Sub Download(ByVal FileName As String, ByVal Path As String)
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

        If IsPostBack Then
            If (e.CommandName = "Download") Then
                Dim index As Integer = Convert.ToInt32(e.CommandArgument)
                Dim dt As System.Data.DataTable = CType(ViewState("Attachement"), System.Data.DataTable)
                Dim FileName, Path As String
                FileName = dt.Rows(index)("FileName")
                Path = dt.Rows(index)("StoreDirectory")
                Download(FileName, Path)
            End If
        End If

    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            ViewState("ID") = Request.QueryString("ID")
            Dim dsAttachement As DataSet
            Try
                dsAttachement = NCR.dsNCRAttachment(CType(ViewState("ID"), Integer))
                Dim dt As System.Data.DataTable
                dt = dsAttachement.Tables(0)
                Dim dtvAttachedment As New DataView(dt)
                ViewState("Attachement") = dt
                '  dtvAttachedment.RowFilter = "FileName NOT IS NULL"
                GVSo.DataSource = dtvAttachedment
                GVSo.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub
End Class
