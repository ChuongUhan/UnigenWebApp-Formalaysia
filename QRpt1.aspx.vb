
Partial Class QRpt1
    Inherits System.Web.UI.Page

    Protected Sub Page_InitComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.InitComplete
      
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then


            Try

                Dim ProcessID As Integer = Request.QueryString("ProcessID")
                Dim WO As String = Request.QueryString("WO")
                Dim AssyNo As String = Request.QueryString("Assy")
                Dim Qty As Integer = Request.QueryString("Qty")
                Dim ControlStation As String = Request.QueryString("Station")
                Dim Pqty As Integer = Request.QueryString("Pqty")
                Dim FQty As Integer = Request.QueryString("FQty")
                Dim Cust As String = Request.QueryString("Cust")
                Dim SDate As String = Request.QueryString("SDate")
                Dim EDate As String = Request.QueryString("EDate")


                ViewState("ProcessID") = ProcessID
                ViewState("SDate") = SDate
                ViewState("EDate") = EDate
                ViewState("WO") = WO

                lblRpt.Text = ControlStation & Session("RptType") & " Defect Report"


                lblCustomer.Text = Cust
                lblAssy.Text = AssyNo
                lblTotalPass.Text = Pqty
                lblTotalFail.Text = FQty
                lblControlPoint.Text = ControlStation
                lnkWo.Text = WO
                lblQty.Text = Qty
                lblTimeRange.Text = "From " + SDate + " To " + EDate
                lblAllYield.Text = FormatPercent(Pqty / (Pqty + FQty))


                DefectBarImage.ImageUrl = "DefectBarChart.aspx?BarID=" & SDate & "^" & EDate & "^" & WO & "^" & ProcessID & "^"
                LocBarImage.ImageUrl = "DefectLocBarChart.aspx?BarID=" & SDate & "^" & EDate & "^" & WO & "^" & ProcessID & "^"




                Dim dsRpt As New System.Data.DataSet
                dsRpt = RPT.GetTopNDefectCrossTable(WO, ProcessID, SDate, EDate)
                Dim dtCrossTab As System.Data.DataTable
                dtCrossTab = dsRpt.Tables(0)
                Session("CrossTable") = dtCrossTab
                gvCrossTable.DataSource = dtCrossTab
                gvCrossTable.DataBind()


            Catch ex As System.Data.SqlClient.SqlException
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx")
            End Try
        End If
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
  ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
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

        ' Add the CSS class   
        If Not String.IsNullOrEmpty(FooterCSSClass) Then
            Grid.FooterRow.CssClass = FooterCSSClass
        End If

        'Return the Grid   
        Return Grid

    End Function

    Protected Sub gvCrossTable_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvCrossTable.PageIndexChanging
        gvCrossTable.DataSource = Session("CrossTable")
        gvCrossTable.PageIndex = e.NewPageIndex
        gvCrossTable.DataBind()
        ' gvCrossTable = AddTotalRowToGridView(gvCrossTable, False, "gridView")
    End Sub

   

    Protected Sub lnkWo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkWo.Click
        Response.Redirect("QCWORawData.aspx?ID=" & ViewState("ProcessID") & "^" & ViewState("WO") & "^" & ViewState("SDate") & "^" & ViewState("EDate") & "^", False)
    End Sub
End Class
