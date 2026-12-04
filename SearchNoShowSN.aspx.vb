Imports System.data
Partial Class SearchNoShowSN
    Inherits System.Web.UI.Page

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        If IsPostBack Then
            GridView1.DataSource = Nothing
            GridView1.DataBind()
            Dim ds As DataSet
            ds = WOWIP.SelectNoShowSNByWo(TextBox1.Text)
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
