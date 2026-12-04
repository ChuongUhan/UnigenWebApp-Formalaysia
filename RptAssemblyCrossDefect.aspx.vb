
Partial Class RptAssemblyCrossDefect
    Inherits System.Web.UI.Page
    ''Dim interimTotal(10) As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Input As String = Request.QueryString("ID")
     
        Dim Myarry() As String
        Myarry = Input.Split("^")

        Dim SDate As String = Myarry(0)
        Dim EDate As String = Myarry(1)
        Dim ProcessID As Integer = Myarry(2)

        Dim dsAssyDefectCross As System.Data.DataSet
        dsAssyDefectCross = RPT.GetAssemblyDefectCrossTableTimeRange(SDate, EDate, ProcessID)
        gvAssyCrossTable.DataSource = dsAssyDefectCross.Tables(0)

        gvAssyCrossTable.DataBind()
        gvAssyCrossTable = AddTotalRowToGridView(gvAssyCrossTable, False, "gridView")
        'Dim I As Integer
        'For I = 0 To 10
        '    interimTotal(I) = 0
        'Next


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
        Grid.FooterRow.Cells(0).Text = "Total :"

        ' Add the CSS class   
        If Not String.IsNullOrEmpty(FooterCSSClass) Then
            Grid.FooterRow.CssClass = FooterCSSClass
        End If

        'Return the Grid   
        Return Grid

    End Function

    
End Class
