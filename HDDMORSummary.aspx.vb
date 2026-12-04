Imports System.data

Partial Class HDDMORSummary
    Inherits System.Web.UI.Page
    Protected Sub btnSHow_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSHow.Click
        If IsPostBack Then
            Try
                Dim dsMORSummary As DataSet
                dsMORSummary = HDDSN.dsMORSummarybySo(txtSO.Text.Trim)
                DGV.DataSource = dsMORSummary.Tables(0)
                DGV.DataBind()

                Dim dsMORModelSummary As DataSet
                dsMORModelSummary = HDDSN.dsMORModelSummarybySo(txtSO.Text.Trim)
                DGVModel.DataSource = dsMORModelSummary.Tables(0)
                DGVModel.DataBind()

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
