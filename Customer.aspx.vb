
Partial Class Customer_Customer
    Inherits System.Web.UI.Page

   

    Protected Sub gvCustomer_RowDeleted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeletedEventArgs) Handles gvCustomer.RowDeleted
        If e.Exception IsNot Nothing Then
            lblerr.Text = "An exception occurred. " _
                & e.Exception.Message
            e.ExceptionHandled = True
        ElseIf e.AffectedRows = 0 Then
            lblerr.Text = "The row was not deleted. " _
                & "Another user may have updated or deleted those Customers. " _
                & "Please try again."
        End If
    End Sub



    Protected Sub gvCustomer_RowUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdatedEventArgs) Handles gvCustomer.RowUpdated
        If e.Exception IsNot Nothing Then
            lblErr.Text = "An exception occurred. " _
                & e.Exception.Message
            e.ExceptionHandled = True
            e.KeepInEditMode = True
        ElseIf e.AffectedRows = 0 Then
            lblErr.Text = "The row was not updated. " _
                & "Another user may have updated or deleted those users. " _
                & "Please try again."
        End If

    End Sub

   

    Protected Sub DetailsView1_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DetailsViewInsertedEventArgs) Handles DetailsView1.ItemInserted
        If e.Exception IsNot Nothing Then
            lblErr.Text = "An exception occurred. " _
                & e.Exception.Message
            e.ExceptionHandled = True
        End If
    End Sub




    'Protected Sub Page_Error(ByVal sender As Object, _
    '  ByVal e As System.EventArgs) Handles Me.Error
    '    Dim ex As Exception
    '    ex = Server.GetLastError
    '    Session("Exception") = ex
    '    Response.Redirect("ErrorPage.aspx")
    'End Sub


    'Protected Sub DetailsView1_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DetailsViewInsertedEventArgs) Handles DetailsView1.ItemInserted
    '    If e.Exception IsNot Nothing Then
    '        lblErr.Text = "An exception occurred. " _
    '            & e.Exception.Message
    '        e.ExceptionHandled = True
    '    End If
    'End Sub

    'Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    'End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub


    Protected Sub ObjectDataSource1_Deleted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs) Handles ObjectDataSource1.Deleted

        e.AffectedRows = CInt(e.ReturnValue)
    End Sub

    Protected Sub ObjectDataSource1_Updated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceStatusEventArgs) Handles ObjectDataSource1.Updated
        e.AffectedRows = CInt(e.ReturnValue)
    End Sub

   

    Protected Sub Page_Error(ByVal sender As Object, _
      ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

      
            Dim mdsCustomer As System.Data.DataSet
            mdsCustomer = CustomerDB.dsAllCustomer
            Dim myDataTable As System.Data.DataTable
            myDataTable = mdsCustomer.Tables(0)
            Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
            ViewState("dsCusomer") = myDataTable
            gvCustomerList.DataSource = mydataView
            gvCustomerList.DataBind()

            Dim dsCustomerCode As System.Data.DataSet

            dsCustomerCode = CustomerDB.GetLastCustomerCode()
            lbllastCustomerCode.Text = dsCustomerCode.Tables(0).Rows(0)("CustomerCode")

        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try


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

            gvCustomerList.DataSource = dataView

            gvCustomerList.DataBind()


        End If


    End Sub
End Class
