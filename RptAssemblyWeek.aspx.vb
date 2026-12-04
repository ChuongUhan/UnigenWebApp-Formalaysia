
Partial Class RptAssemblyWeek
    Inherits System.Web.UI.Page
    Dim myArray() As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Try

                Dim Myarry() As String
                Dim Input As String = Request.QueryString("ID")
                Myarry = Input.Split("^")
                Dim CustCode As String = Myarry(0)
                Dim AssyNo As String = Myarry(1)
                Dim ProcessID As Integer = Myarry(2)
                Dim SDate As String = Myarry(3)
                Dim EDate As String = Myarry(4)

                Dim dsRpt As New System.Data.DataSet
                dsRpt = RPT.GetWeekRangeAssemblyDefectCrossTable(CustCode, AssyNo, ProcessID, SDate, EDate)

                ReDim myArray(dsRpt.Tables(0).Columns.Count - 1)

                Dim dtCrossTab As System.Data.DataTable


                dtCrossTab = dsRpt.Tables(0)

                Dim dataView As System.Data.DataView = New System.Data.DataView(dtCrossTab)


                ViewState("CrossTable") = dtCrossTab
                gvCrossTable.DataSource = dataView
                gvCrossTable.DataBind()

            Catch ex As System.Data.SqlClient.SqlException
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx")
            End Try
        End If
    End Sub
    Protected Sub gvCrossTable_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvCrossTable.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            For I As Integer = 1 To e.Row.Cells.Count - 1
                If Not String.IsNullOrEmpty(e.Row.Cells(I).Text.ToString) And Integer.TryParse(e.Row.Cells(I).Text, 0) Then
                    '   If Decimal.Parse(e.Row.Cells(I).Text.ToString) > 0 Then
                    '  Response.Write(e.Row.Cells(I).Text.ToString & " " & I & "<br />")
                    Dim Cnt As Decimal = Decimal.Parse(e.Row.Cells(I).Text.ToString)
                    myArray(I) += Cnt

                End If
            Next

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
            e.Row.Cells(0).Text = "Total"
            For I As Integer = 1 To e.Row.Cells.Count - 1
                ' e.Row.Cells(0).Text = "Total"
                If myArray(I) > 0 Then
                    'Response.Write(PerCnt(I) & " " & I & "<br />")
                    e.Row.Cells(I).Text = myArray(I)
                End If
            Next
        End If
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
  ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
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

    Protected Sub gvCustomerList_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvCrossTable.PageIndexChanging
        gvCrossTable.DataSource = CType(ViewState("CrossTable"), System.Data.DataTable)
        gvCrossTable.PageIndex = e.NewPageIndex
        gvCrossTable.DataBind()
    End Sub





    Protected Sub gvCustomerList_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvCrossTable.Sorting
        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("CrossTable"), System.Data.DataTable)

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

            gvCrossTable.DataSource = dataView

            gvCrossTable.DataBind()

        End If


    End Sub



End Class
