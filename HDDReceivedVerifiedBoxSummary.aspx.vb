Imports System.data
Partial Class HDDReceivedVerifiedBoxSummary
    Inherits System.Web.UI.Page

    Protected Sub btnSHow_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSHow.Click
        If IsPostBack Then


            Try
                Dim dsHDDSO As DataSet
                dsHDDSO = HDDSN.dsVerifiedMORBoxSummary(txtSO.Text.Trim)
                Dim dt As System.Data.DataTable
                dt = dsHDDSO.Tables(0)
                ViewState("SO") = dt


                Dim dataView As System.Data.DataView = New System.Data.DataView(dt)



                GVSo.DataSource = dataView
                GVSo.DataBind()

                If dt.Rows.Count > 0 Then
                    GVSo = AddTotalRowToGridView(GVSo, False, "gridView")
                End If


                GridView1.DataSource = Nothing
                GridView1.DataBind()





                Dim dsDiscrepancySummary As DataSet
                dsDiscrepancySummary = HDDSN.dsHDDDiscrepancySummary(txtSO.Text.Trim)
                Dim dt2 As System.Data.DataTable
                dt2 = dsDiscrepancySummary.Tables(0)
                ViewState("SO2") = dt2


                Dim dataView2 As System.Data.DataView = New System.Data.DataView(dt2)



                GVSo2.DataSource = dataView2
                GVSo2.DataBind()

                If dt2.Rows.Count > 0 Then
                    GVSo2 = AddTotalRowToGridView(GVSo2, False, "gridView")
                End If




            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

    Protected Sub GVSo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GVSo.RowCommand
        Dim drwCurrentRow As System.Data.DataRow
        Dim TableReceivingRecordSession As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    TableReceivingRecordSession = CType(ViewState("SO"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
                    Dim dsReceivedDetail As System.Data.DataSet
                    dsReceivedDetail = HDDSN.dsHDDReceivedConfirmedHDDBoxByMORPallet(drwCurrentRow.Item("SO#"), drwCurrentRow.Item("UPalletID"))
                    GridView1.DataSource = dsReceivedDetail.Tables(0)
                    GridView1.DataBind()
                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            End If
        End If
    End Sub


    Protected Sub GVSo2_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GVSo2.RowCommand
        Dim drwCurrentRow As System.Data.DataRow
        Dim TableReceivingRecordSession As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    TableReceivingRecordSession = CType(ViewState("SO2"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
                    Dim dsReceivedDetail2 As System.Data.DataSet
                    dsReceivedDetail2 = HDDSN.dsHDDReceivedConfirmedHDDBoxByMORPallet(drwCurrentRow.Item("SO"), drwCurrentRow.Item("UPalletID"))
                    GridView1.DataSource = dsReceivedDetail2.Tables(0)
                    GridView1.DataBind()
                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            End If
        End If
    End Sub


    Private Function AddTotalRowToGridView(ByVal Grid As GridView, ByVal ShowTotalTextInFirstColumn As Boolean, _
                                                Optional ByVal FooterCSSClass As String = "") As GridView

        ' Declarations   
        Dim dtTotals As New System.Data.DataTable
        Dim dr As System.Data.DataRow = dtTotals.NewRow
        Dim intTemp As Integer = 0

        ' Create a column for each of the GridView's Cells   
        For iColumn As Integer = 0 To (Grid.Rows(0).Cells.Count - 1)
            dtTotals.Columns.Add("Column" & iColumn)
        Next

        ' Loop through each of the GridView's Rows   
        For iRow As Integer = 0 To (Grid.Rows.Count - 1)
            If iRow = 0 AndAlso ShowTotalTextInFirstColumn = True Then
                dr("Column0") = "Totals:"
            Else
                ' Make sure the row type is a DataRow   
                If Grid.Rows(iRow).RowType = DataControlRowType.DataRow Then
                    ' Loop through each Cell   
                    For iCurrentColumn As Integer = 0 To (Grid.Rows(0).Cells.Count - 1)
                        ' Add the value to the total if it is an Integer   
                        If Integer.TryParse(Grid.Rows(iRow).Cells(iCurrentColumn).Text, 0) _
                            AndAlso Not (iCurrentColumn = 0 And ShowTotalTextInFirstColumn = True) Then
                            ' If the current value is null, add the value to the total   
                            If IsDBNull(dr("Column" & iCurrentColumn)) Then
                                dr("Column" & iCurrentColumn) = CInt(Grid.Rows(iRow).Cells(iCurrentColumn).Text)
                            Else
                                ' If we already have a total, add this value to that total   
                                intTemp = CInt(dr("Column" & iCurrentColumn))
                                intTemp += CInt(Grid.Rows(iRow).Cells(iCurrentColumn).Text)
                                dr("Column" & iCurrentColumn) = intTemp
                                ' Reset the temp variable   
                                intTemp = 0
                            End If
                        End If
                    Next
                End If
            End If
        Next

        ' Add the totals row to our totals DataTable   
        dtTotals.Rows.Add(dr)

        ' Turn on the footer in the GridView   
        Grid.ShowFooter = True
        Grid.FooterRow.Visible = True

        ' Add the totals to the footer row   
        For iFooterColumn As Integer = 0 To (Grid.FooterRow.Cells.Count - 1)
            Grid.FooterRow.Cells(iFooterColumn).Text = dtTotals.Rows(0).Item(iFooterColumn).ToString
        Next
        Grid.FooterRow.Cells(0).Text = "Total Qty:"

        ' Add the CSS class   
        If Not String.IsNullOrEmpty(FooterCSSClass) Then
            Grid.FooterRow.CssClass = FooterCSSClass
        End If

        'Return the Grid   
        Return Grid

    End Function

    
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("HDDHome.aspx")
    End Sub

    Protected Sub GVSo2_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GVSo2.SelectedIndexChanged

    End Sub
End Class
