Imports System.Data
Partial Class SerialBoardDebugHistory
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Sn As String = Request.QueryString("SN").Trim
        Try

            Dim ds As DataSet = FALabDB.dsSerialBoardDebugInfos(Sn)
            GVReceivedinfo.DataSource = ds.Tables(0)
            GVReceivedinfo.DataBind()
            GvDebugInfo.DataSource = ds.Tables(1)
            GvDebugInfo.DataBind()


        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub
End Class
