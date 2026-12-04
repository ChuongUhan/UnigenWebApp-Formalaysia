
Partial Class OrderList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
       
    End Sub

    Protected Sub gvOrderList_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvOrderList.PageIndexChanging
        gvOrderList.DataSource = CType(ViewState("Order"), System.Data.DataSet).Tables(0)
        gvOrderList.PageIndex = e.NewPageIndex
        gvOrderList.DataBind()

    End Sub


    Private Function ConvertSortDirectionToSql(ByVal sortDirection As SortDirection) As String
        Dim newSortDirection As String = String.Empty
        Select Case (sortDirection)
            Case sortDirection.Ascending
                newSortDirection = "ASC"
            Case sortDirection.Descending
                newSortDirection = "DESC"
        End Select
        Return newSortDirection
    End Function



   

    Protected Sub gvOrderList_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvOrderList.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("Order"), System.Data.DataSet).Tables(0)

            Dim dataView As System.Data.DataView = New System.Data.DataView(MydataTable)

            If ViewState("SortDirection") = SortDirection.Ascending Then

                e.SortDirection = SortDirection.Descending

                ViewState("SortDirection") = e.SortDirection

                dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)
            Else
                e.SortDirection = SortDirection.Ascending
                ViewState("SortDirection") = e.SortDirection
                dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)
            End If
            gvOrderList.DataSource = dataView
            gvOrderList.DataBind()

        End If
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim m_dsWo As System.Data.DataSet = WOWIP.dsAllWo(txtWo.text.trim)
        ViewState("Order") = m_dsWo
        gvOrderList.DataSource = m_dsWo.Tables(0)
        gvOrderList.DataBind()
    End Sub
End Class
