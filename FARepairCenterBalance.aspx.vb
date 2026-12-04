Imports System.data
Partial Class FARepairCenterBalance
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Dim dsBalance As DataSet
            dsBalance = FALabDB.dsRepairCenterBalance
            Dim dataView As System.Data.DataView = New System.Data.DataView(dsBalance.Tables(0))
            ViewState("dsBalanceTable") = dsBalance.Tables(0)
            GVBalance.DataSource = dataView
            GVBalance.DataBind()
        End If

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

    Protected Sub LinkButtonClick(ByVal sender As Object, ByVal e As EventArgs)
        Dim Mylink As LinkButton = CType(sender, LinkButton)
        Dim myRow As GridViewRow = CType(Mylink.Parent.Parent, GridViewRow)
        Dim mywo As LinkButton = myRow.FindControl("LinkButton1")
        Dim wo As String = mywo.Text
        ''        Response.Redirect("customer_detail.aspx")
        Dim DS As DataSet = FALabDB.dsRepairCenterRecvReturn(wo)
        GVBalanceDetail.DataSource = DS.Tables(0)
        GVBalanceDetail.DataBind()

    End Sub



    Protected Sub GVBalance_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVBalance.RowDataBound
        If Not e.Row.RowType = DataControlRowType.Footer _
           And Not e.Row.RowType = DataControlRowType.Header _
           And Not e.Row.RowType = DataControlRowType.Pager Then
            e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
        End If

        If Not e.Row.RowType = DataControlRowType.Footer _
           And Not e.Row.RowType = DataControlRowType.Header _
           And Not e.Row.RowType = DataControlRowType.Pager Then
            If e.Row.RowState = DataControlRowState.Normal Then
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
            ElseIf e.Row.RowState = DataControlRowState.Alternate Then
                e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
            End If
        End If

    End Sub


    Protected Sub GVBalance_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GVBalance.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("dsBalanceTable"), System.Data.DataTable)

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
            '   ViewState("dsBalanceTableView") = MydataTableView
            GVBalance.DataSource = dataView
            GVBalance.DataBind()
        End If
    End Sub
End Class
