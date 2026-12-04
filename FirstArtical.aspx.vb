
Partial Class FirstArtical
    Inherits System.Web.UI.Page
    Dim dsFirstArticleKitting As System.Data.DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        'If Not IsPostBack Then
        '    Try



        '        dsFirstArticleKitting = FirstArticleDB.dsFirstArticleKittingList


        '        gvKittinig.DataSource = dsFirstArticleKitting 'dsFirstArticalKitting.Tables(0)
        '        gvKittinig.DataBind()


        '    Catch ex As Exception
        '        Session("Exception") = ex
        '        Response.Redirect("ErrorPage.aspx", False)
        '    End Try
        'End If

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Dim Status As String
        Dim Comment As String
        Dim ID As Integer

        For Each row As GridViewRow In gvKittinig.Rows
            ID = CType(CType(row.FindControl("Label2"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.Trim()
            Response.Write("<Br>" & ID & "</Br>")
            'PK = CType(CType(CType(row.FindControl("Label1"), System.Web.UI.WebControls.Label), System.Web.UI.WebControls.Label).Text.ToString, Integer)
            Status = CType(CType(row.FindControl("RadioButtonList1"), System.Web.UI.WebControls.RadioButtonList), System.Web.UI.WebControls.RadioButtonList).SelectedItem.Text.Trim
            Response.Write(Status)
        Next

        Comment = (CType(CType(gvKittinig.FooterRow.FindControl("TextBox1"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

    End Sub
End Class
