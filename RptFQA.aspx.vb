
Partial Class RptFQA
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim Input As String = Request.QueryString("ID")
            Dim dsFQA As System.Data.DataSet
            dsFQA = RPT.GetdsFQADefectbyID(Input)

            DetailsView1.DataSource = dsFQA.Tables(0)
            DetailsView1.DataBind()



            Dim dsFQACrossTab As System.Data.DataSet
            dsFQACrossTab = RPT.GetdsFQADefectCrossTabByID(Input)
            If dsFQACrossTab.Tables(0).Rows.Count > 0 Then
                gvFQACrossTab.DataSource = dsFQACrossTab.Tables(0)
                gvFQACrossTab.DataBind()
            End If
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub
End Class
