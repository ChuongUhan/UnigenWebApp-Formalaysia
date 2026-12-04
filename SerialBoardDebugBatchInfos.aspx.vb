Imports System.data
Partial Class SerialBoardDebugBatchInfos
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

       
            Dim BatchID As String = Request.QueryString("BatchID").Trim
            Dim ds As DataSet
            ds = FALabDB.dsSerialBoardBatchInfos(BatchID)

            GVReceivedinfo.DataSource = ds.Tables(0)
            GVReceivedinfo.DataBind()



            GVReceivedDetails.DataSource = ds.Tables(1)
            GVReceivedDetails.DataBind()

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
