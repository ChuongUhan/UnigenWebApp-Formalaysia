Imports System.Data
Partial Class SearchSNRange
    Inherits System.Web.UI.Page

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        If IsPostBack Then



            GridView1.DataSource = Nothing
            GridView1.DataBind()
            GridView2.DataSource = Nothing
            GridView2.DataBind()
            Dim ds As DataSet
            ds = WOWIP.dsSnRange(TxtWO.Value)
            GridView1.DataSource = ds.Tables(0)
            GridView1.DataBind()
        End If
    End Sub

   

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        If IsPostBack Then


            GridView1.DataSource = Nothing
            GridView1.DataBind()
            GridView2.DataSource = Nothing
            GridView2.DataBind()

            Dim ds As DataSet
            ds = WOWIP.dsSNWO(TextSN.Value)
            If ds.Tables.Count > 1 Then
                GridView1.DataSource = ds.Tables(0)
                GridView1.DataBind()

                GridView2.DataSource = ds.Tables(1)
                GridView2.DataBind()
            Else
                GridView1.DataSource = ds.Tables(0)
                GridView1.DataBind()
            End If

       
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub
End Class
