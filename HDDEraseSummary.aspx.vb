Imports System.data
Partial Class HDDEraseSummary
    Inherits System.Web.UI.Page

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then


            Try



                Dim dsHDDSO As DataSet
                dsHDDSO = HDDSN.DsHDDSO(txtSO.Text.Trim)
                Dim dt As System.Data.DataTable
                dt = dsHDDSO.Tables(0)
                ViewState("SO") = dt
                GVSo.DataSource = dsHDDSO.Tables(0)
                GVSo.DataBind()
                GridView1.DataSource = Nothing

                GridView1.DataBind()
            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub

    Protected Sub GVSo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GVSo.RowCommand
        Dim drwCurrentRow As System.Data.DataRow
        Dim TableReceivingRecordSession As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    TableReceivingRecordSession = CType(ViewState("SO"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
                    Dim dsReceivingDetail As System.Data.DataSet
                    dsReceivingDetail = HDDSN.GetdsHDDProcessDetailSummary(drwCurrentRow.Item("SO#"))
                    GridView1.DataSource = dsReceivingDetail.Tables(0)
                    GridView1.DataBind()
                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            End If
        End If
    End Sub

    Protected Sub GVSo_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVSo.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim SO As String = e.Row.DataItem("SO#")

            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "HDDEraseDetail.aspx?ID=" & SO
        End If
    End Sub

   
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub GVSo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GVSo.SelectedIndexChanged

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("HDDHome.aspx")
    End Sub
End Class
