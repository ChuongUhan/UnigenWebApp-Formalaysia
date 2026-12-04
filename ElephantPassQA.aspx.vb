
Partial Class ElephantPassQA
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            FillGVElephantPassQA(txtWO.Text)
        End If

    End Sub

    Private Sub FillGVElephantPassQA(ByVal WO As String)
        Try


            Dim dsCurrentElephantFamilyStatus As System.Data.DataSet
            dsCurrentElephantFamilyStatus = WOWIP.GetdsElephantPassQA(WO)
            GVElephantPassQA.DataSource = dsCurrentElephantFamilyStatus.Tables("ElephantPassQA")
            GVElephantPassQA.DataBind()
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then
            FillGVElephantPassQA(txtWO.Text)
        End If
    End Sub
   

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
