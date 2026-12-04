
Partial Class CustomerList
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim mdsCustomer As System.Data.DataSet
        mdsCustomer = CustomerDB.dsAllCustomer
        Dim myDataTable As System.Data.DataTable
        myDataTable = mdsCustomer.Tables(0)
        Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
        ViewState("dsCusomer") = myDataTable
        gvCustomerList.DataSource = mydataView
        gvCustomerList.DataBind()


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

    Protected Sub gvCustomerList_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvCustomerList.PageIndexChanging
        gvCustomerList.DataSource = CType(ViewState("dsCusomer"), System.Data.DataTable)
        gvCustomerList.PageIndex = e.NewPageIndex
        gvCustomerList.DataBind()
    End Sub





    Protected Sub gvCustomerList_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvCustomerList.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("dsCusomer"), System.Data.DataTable)

            'If (MydataTable <> NULL) Then

            Dim dataView As System.Data.DataView = New System.Data.DataView(MydataTable)

            dataView.Sort = e.SortExpression + " " + ConvertSortDirectionToSql(e.SortDirection)

            gvCustomerList.DataSource = dataView

            gvCustomerList.DataBind()

        End If

    End Sub
End Class
