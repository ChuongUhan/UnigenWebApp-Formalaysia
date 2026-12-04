
Partial Class ElephantTrunkEarSO
    Inherits System.Web.UI.Page



    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("Elephant.aspx", False)
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click

        If IsPostBack Then
            Try

                GDV.DataSource = Nothing
                GDV.DataBind()
                If Len(txtWO.Text.Trim) <> 0 Then
                    Dim dsElephantTrunk As System.Data.DataSet
                    dsElephantTrunk = RPT.GetdsTrunkEarsByTrunkWO(txtWO.Text.Trim)
                    GDV.DataSource = dsElephantTrunk.Tables("TrunkEarsElephant")
                    GDV.DataBind()
                    txtWO.Text = ""
                End If

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
