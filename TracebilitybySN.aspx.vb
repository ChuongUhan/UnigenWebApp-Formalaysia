
Partial Class TracebilitybySN
    Inherits System.Web.UI.Page

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then

            Dim dsAssemblyYielySumWeek As System.Data.DataSet
            Dim dsrework As System.Data.DataSet
            dsAssemblyYielySumWeek = RPT.GetdsSnHistory(Me.txtSN.Text.Trim)
            dsrework = RPT.UHAN_GetSNDebugReworkHistory(Me.txtSN.Text.Trim)
            Dim myDataTable As System.Data.DataTable
            Dim myDataTable1 As System.Data.DataTable

            myDataTable = dsAssemblyYielySumWeek.Tables(0)
            myDataTable1 = dsrework.Tables(0)
            Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
            Dim mydataView1 As System.Data.DataView = New System.Data.DataView(myDataTable1)

            GridView1.DataSource = myDataTable
            GridView1.DataBind()

            GridView2.DataSource = myDataTable1
            GridView2.DataBind()

        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
