Imports System.Data

Partial Class SNDebugRpt2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            Dim WO As String = Request("WO")
            Dim ds As DataSet
            ds = FALabDB.dsSNDebugRecvCloseStatus(WO, "")
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound


        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim MySN As String = e.Row.DataItem("SN")




            myLink = CType(e.Row.FindControl("HLnkSN"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "SerialBoardDebugHistory.aspx?SN=" & MySN
        End If

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
