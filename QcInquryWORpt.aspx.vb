
Partial Class QcInquryWORpt
    Inherits System.Web.UI.Page
    Dim myArray() As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Try

                Dim ProcessID As Integer = Request.QueryString("ProcessID")
                Dim WO As String = Request.QueryString("WO")
                ViewState("ProcessID") = ProcessID
                ViewState("WO") = WO
                Dim dsRpt As New System.Data.DataSet
                dsRpt = RPT.GetWOTopNDefectCrossTable(WO, ProcessID)
                ReDim myArray(dsRpt.Tables(1).Columns.Count - 1)
                If dsRpt.Tables(0).Rows.Count > 0 Then
                    lblRpt.Text = dsRpt.Tables(0).Rows(0)("ProcessName").ToString & " Defect Report"
                    lblCustomer.Text = dsRpt.Tables(0).Rows(0)("CustomerName").ToString
                    lblAssy.Text = dsRpt.Tables(0).Rows(0)("AssemblyNO").ToString
                    lblTotalPass.Text = dsRpt.Tables(0).Rows(0)("TPass").ToString
                    lblTotalFail.Text = dsRpt.Tables(0).Rows(0)("TFail").ToString
                    lblControlPoint.Text = dsRpt.Tables(0).Rows(0)("ProcessName").ToString
                    lnkWo.Text = WO
                    lblQty.Text = dsRpt.Tables(0).Rows(0)("KitQty").ToString
                    lblAllYield.Text = dsRpt.Tables(0).Rows(0)("Yield").ToString
                    lblDescription.Text = dsRpt.Tables(0).Rows(0)("AssyDescription").ToString
                End If

                DefectBarImage.ImageUrl = "DefectBarChartByWO.aspx?WO=" & WO & "&ProcessID=" & ProcessID
                LocBarImage.ImageUrl = "DefectLocBarChartByWO.aspx?WO=" & WO & "&ProcessID=" & ProcessID


                Dim dtCrossTab As System.Data.DataTable
                dtCrossTab = dsRpt.Tables(1)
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


    Protected Sub gvCrossTable_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvCrossTable.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then
            For I As Integer = 1 To e.Row.Cells.Count - 1
                If Not String.IsNullOrEmpty(e.Row.Cells(I).Text.ToString) And Integer.TryParse(e.Row.Cells(I).Text, 0) Then
                    Dim Cnt As Integer = Integer.Parse(e.Row.Cells(I).Text.ToString)
                    myArray(I) += Cnt
                End If
            Next

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
            e.Row.Cells(0).Text = "Total:"
            For I As Integer = 1 To e.Row.Cells.Count - 1
                If myArray(I) > 0 Then
                    e.Row.Cells(I).Text = myArray(I)
                End If
            Next
        End If
    End Sub

    Protected Sub lnkWo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkWo.Click
        Response.Redirect("QcInquryWORawData.aspx?WO=" & ViewState("WO") & "&ProcessID=" & ViewState("ProcessID"), False)
    End Sub
End Class
