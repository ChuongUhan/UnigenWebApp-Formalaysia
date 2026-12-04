Imports System.data
Partial Class ElephantBySO
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Today

            lblSDate.Text = Date.Now.ToShortDateString
            lblEDate.Text = Date.Now.ToShortDateString
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try


            Dim dsElephant As DataSet
            dsElephant = RPT.GetdsElephantBySO(txtSO.Text.Trim, lblSDate.Text, lblEDate.Text)

            GDVSummary.DataSource = dsElephant.Tables(1)
            GDVSummary.DataBind()

            If dsElephant.Tables(0).Rows.Count > 0 Then
                GDVSummary = AddTotalRowToGridView(GDVSummary, False, "gridView")
            End If



            ViewState("ElephantBOXRecord") = dsElephant.Tables(0)

            GDV.DataSource = dsElephant.Tables(0)
            GDV.DataBind()
            If dsElephant.Tables(0).Rows.Count > 0 Then
                GDV = AddTotalRowToGridView(GDV, False, "gridView")
            End If


            GridView1.DataSource = Nothing
            GridView1.DataBind()
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub GDV_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GDV.RowCommand

        Dim drwCurrentRow As System.Data.DataRow
        Dim TableReceivingRecordSession As System.Data.DataTable

        If e.CommandName = "Select" Then
            If IsPostBack Then
                Dim id As Integer

                TableReceivingRecordSession = CType(ViewState("ElephantBOXRecord"), System.Data.DataTable)

                id = Convert.ToInt32(e.CommandArgument)
                drwCurrentRow = TableReceivingRecordSession.Rows(id) ''.Item("FQAdataID")
                Dim dsReceivingDetail As System.Data.DataSet
                dsReceivingDetail = RPT.GetdsElephantByBOX(drwCurrentRow.Item("PackBox"))

                GridView1.DataSource = dsReceivingDetail.Tables(0)
                GridView1.DataBind()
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
        Grid.FooterRow.Cells(0).Text = "Total :"

        ' Add the CSS class   
        If Not String.IsNullOrEmpty(FooterCSSClass) Then
            Grid.FooterRow.CssClass = FooterCSSClass
        End If

        'Return the Grid   
        Return Grid

    End Function


    'Protected Sub GDV_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GDV.RowDataBound
    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Try


    '            Dim myBTN As New System.Web.UI.WebControls.LinkButton
    '            Dim BOXID As String = e.Row.DataItem("PackBox")
    '            myBTN = CType(e.Row.FindControl("LinkButton1"), System.Web.UI.WebControls.LinkButton)
    '            myBTN.PostBackUrl = "DataHome.aspx"

    '        Catch ex As Exception
    '            Session("Exception") = ex
    '            Response.Redirect("ErrorPage.aspx", False)
    '        End Try

    '    End If
    'End Sub


    Protected Sub btnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnStart.Click


        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblSDate.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Sdate") = Calendar1.SelectedDate.ToShortDateString
            Else
                lblSDate.Text = Date.Now.ToShortDateString
                Session("Sdate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEDate.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Edate") = Calendar1.SelectedDate.ToShortDateString
            Else
                lblEDate.Text = Date.Now.ToShortDateString
                Session("Edate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub


 
    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        '' Response.Redirect("Elephant.aspx", False)
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
