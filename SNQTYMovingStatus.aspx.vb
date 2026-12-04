Imports System.data
Partial Class SNQTYMovingStatus
    Inherits System.Web.UI.Page

    Protected Sub Page_DataBinding(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.DataBinding

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then


            Dim WO As String = UCase(Request.QueryString("WO"))
            Dim dsSnPFQtyAtEachProcess As System.Data.DataSet
            dsSnPFQtyAtEachProcess = BoardSNBarcode.GetdsSnPFQtyAtEachProcessWo(WO)
            ViewState("Wo") = dsSnPFQtyAtEachProcess.Tables(0)
            GDVSNPFSummary.DataSource = dsSnPFQtyAtEachProcess.Tables(0)
            GDVSNPFSummary.DataBind()
            GDVSNPFSummary = AddTotalRowToGridView(GDVSNPFSummary, False, "gridView")
        End If
    End Sub

    Protected Sub GDVSNPFSummary_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GDVSNPFSummary.RowCommand

        Dim drwCurrentRow As System.Data.DataRow
        Dim TableCrossTable As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    TableCrossTable = CType(ViewState("Wo"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = TableCrossTable.Rows(id)

                    Dim dsSn As DataSet

                    dsSn = BoardSNBarcode.GetdsSnSnListwithWOProcrssStatus(drwCurrentRow.Item("WO"), CType(drwCurrentRow.Item("CurrentProcessID"), Integer), drwCurrentRow.Item("CurrentStatus"))
                    ViewState("SN") = dsSn.Tables(0)
                 

                    GDVSNList.DataSource = dsSn.Tables(0)
                    GDVSNList.DataBind()
                    gdvsnlOG.DataSource = Nothing
                    gdvsnlOG.DataBind()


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
        Grid.FooterRow.Cells(1).Text = "Total Qty:"

        ' Add the CSS class   
        If Not String.IsNullOrEmpty(FooterCSSClass) Then
            Grid.FooterRow.CssClass = FooterCSSClass
        End If

        'Return the Grid   
        Return Grid

    End Function

    Protected Sub GDVSNList_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GDVSNList.RowCommand
        Dim drwCurrentRow As System.Data.DataRow
        Dim Table As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    Table = CType(ViewState("SN"), System.Data.DataTable)
                    id = Convert.ToInt32(e.CommandArgument)
                    drwCurrentRow = Table.Rows(id) ''.Item("FQAdataID")
                    Dim dsSnlog As DataSet
                    dsSnlog = BoardSNBarcode.GetdsSnlOG(drwCurrentRow.Item("SN"))
                    gdvsnlOG.DataSource = dsSnlog.Tables(0)
                    gdvsnlOG.DataBind()

                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            End If
        End If


    End Sub

 

End Class
