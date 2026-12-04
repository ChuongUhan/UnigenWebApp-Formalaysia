
Partial Class FABalancedSN
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Input As String = UCase(Request.QueryString("id"))

        Dim mdsFABalancedSN As System.Data.DataSet
        mdsFABalancedSN = FALabDB.dsBalancedSn(Input)

        GVlevelSN.DataSource = mdsFABalancedSN.Tables(0)
        GVlevelSN.DataBind()

        GvSubLevelSN.DataSource = mdsFABalancedSN.Tables(1)
        GvSubLevelSN.DataBind()

    End Sub

    Protected Sub GvSubLevelSN_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvSubLevelSN.RowDataBound
        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    Try
        '        Dim myLink As New System.Web.UI.WebControls.HyperLink
        '        Dim SN As String = e.Row.DataItem("SN")
        '        'Response.Write(BatchID)
        '        myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)

        '        myLink.NavigateUrl = "FASNDebuglog.aspx?ID=" & SN

        '    Catch ex As Exception
        '        Session("Exception") = ex
        '        Response.Redirect("ErrorPage.aspx", False)
        '    End Try

        'End If
    End Sub
End Class
