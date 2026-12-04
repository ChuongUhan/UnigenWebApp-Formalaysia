
Partial Class FAReceivedSnStatus
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            fillGv(txtWO.Text)
        End If


    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then
            fillGv(txtWO.Text)
        End If
    End Sub
    Private Sub fillGv(ByVal WO As String)
        Try


            Dim dsCurrentElephantFamilyStatus As System.Data.DataSet
            dsCurrentElephantFamilyStatus = FALabDB.dsSnReceivedWOStationStatus(WO)
            GdvSN.DataSource = dsCurrentElephantFamilyStatus.Tables("SnReceivedWOStationStatus")
            GdvSN.DataBind()
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub GdvSN_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GdvSN.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myWO As String = e.Row.DataItem("WO")
            Dim MyProcessID As String = e.Row.DataItem("FromProcessID")
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "FAReceivedWOStationStatus.aspx?ID=" & myWO & "^" & MyProcessID
        End If
    End Sub
End Class
