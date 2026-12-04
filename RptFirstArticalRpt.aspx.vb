Imports System.Data
Partial Class RptFirstArticalRpt
    Inherits System.Web.UI.Page
    Dim ds As DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

    

            Dim WO As String = Request.QueryString("WO")
            Dim SDate As String = Request.QueryString("SDate")
            Dim EDate As String = Request.QueryString("EDate")



            ds = FirstArticleDB.dsgetFirstArticleCheckResult(WO, SDate, EDate)
            'GridView1.DataSource = ds.Tables(0)
            'GridView1.DataBind()
            GridView2.DataSource = ds.Tables(0)
            GridView2.DataBind()

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    'Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Dim Myrepeater As System.Web.UI.WebControls.Repeater
    '        Dim lblId As System.Web.UI.WebControls.Label
    '        lblId = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
    '        Dim dsDetail As DataSet
    '        Myrepeater = CType(e.Row.FindControl("Repeater2"), System.Web.UI.WebControls.Repeater)
    '        dsDetail = FirstArticleDB.dsgetFirstArticleCheckResultDetail(Integer.Parse(lblId.Text))
    '        Myrepeater.DataSource = dsDetail.Tables(0)
    '        Myrepeater.DataBind()

    '    End If
    'End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged

    End Sub

    Protected Sub GridView2_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView2.RowDataBound
        Try

     
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim MyGV As System.Web.UI.WebControls.GridView
                Dim lblId As System.Web.UI.WebControls.Label
                lblId = CType(e.Row.FindControl("Label7"), System.Web.UI.WebControls.Label)
                Dim dsDetail As DataSet
                MyGV = CType(e.Row.FindControl("GVDetail"), System.Web.UI.WebControls.GridView)
                dsDetail = FirstArticleDB.dsgetFirstArticleCheckResultDetail(Integer.Parse(lblId.Text))
                MyGV.DataSource = dsDetail.Tables(0)
                MyGV.DataBind()

            End If

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub
End Class
