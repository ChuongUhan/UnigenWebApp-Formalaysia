
Partial Class RptWeeklySelection1
    Inherits System.Web.UI.Page

    Dim dsQualitySummary As New System.Data.DataSet


    Protected Sub btnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                LblStart.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Sdate") = Calendar1.SelectedDate.ToShortDateString
            Else
                LblStart.Text = Date.Now.ToShortDateString
                Session("Sdate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Edate") = Calendar1.SelectedDate.ToShortDateString
            Else
                lblEnd.Text = Date.Now.ToShortDateString
                Session("Edate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            Session("Edate") = Date.Now.ToShortDateString
            Session("Sdate") = Date.Now.ToShortDateString
            Session("RptType") = "Weekly"
            Dim dsCheckPoint As System.Data.DataSet
            dsCheckPoint = QCData.GetCheckpoint()
            ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
            ddlProcess.DataValueField = "CheckPointID"
            ddlProcess.DataTextField = "QcCheckPint"
            ddlProcess.DataBind()
        End If
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then

            ViewState("DateDiff") = DateDiff("D", Session("Sdate"), Session("Edate"))
            If ViewState("DateDiff") < 0 Then
                lblErr.Text = "End Date can't be earlier the Start Date"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub

            Else

                lblErr.Text = ""
                lblErr.ForeColor = Drawing.Color.Aqua
                Session("ProcessID") = ddlProcess.SelectedValue
                Session("Process") = ddlProcess.SelectedItem.Text

                Dim dsWeeKSummary As System.Data.DataSet

               


                dsWeeKSummary = RPT.GetWeeklySummaryTotalRpt(Session("Sdate"), Session("Edate"), Session("ProcessID"))
                ViewState("dsWeeKSummary") = dsWeeKSummary.Tables(0)

                Dim MydataTable As System.Data.DataTable = CType(ViewState("dsWeeKSummary"), System.Data.DataTable)



                gvWeeklySummaryTotal.DataSource = MydataTable
                gvWeeklySummaryTotal.DataBind()

            End If


        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub gvWeeklySummaryTotal_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvWeeklySummaryTotal.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myProcessID As String = e.Row.DataItem("ProcessID")
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim myPqty As Integer = e.Row.DataItem("TotalPass")
            Dim myFQty As Integer = e.Row.DataItem("TotalFail")
            Dim myCust As String = e.Row.DataItem("CustomerName")
            Dim myCustCode As String = e.Row.DataItem("CustomerCode")
            Dim mySDate As String = Session("Sdate")
            Dim myEDate As String = Session("Edate")

            'Dim Mylabel As System.Web.UI.WebControls.Label
            'Mylabel = CType(e.Row.FindControl("Label1"), System.Web.UI.WebControls.Label)
            'Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))

            ' If myFQty = 0 Then

            ''Else
            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "RptAssemblyWeek.aspx?ID=" & myCustCode & "^" & myAssyNo & "^" & myProcessID & "^" & mySDate & "^" & myEDate & "^"

            ''  End If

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

    Protected Sub gvWeeklySummaryTotal_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvWeeklySummaryTotal.PageIndexChanging
        gvWeeklySummaryTotal.DataSource = CType(ViewState("dsWeeKSummary"), System.Data.DataTable)
        gvWeeklySummaryTotal.PageIndex = e.NewPageIndex
        gvWeeklySummaryTotal.DataBind()
    End Sub





    Protected Sub gvWeeklySummaryTotal_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvWeeklySummaryTotal.Sorting


        If IsPostBack Then

            Dim MydataTable As System.Data.DataTable = CType(ViewState("dsWeeKSummary"), System.Data.DataTable)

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
            gvWeeklySummaryTotal.DataSource = dataView
            gvWeeklySummaryTotal.DataBind()

        End If


    End Sub
End Class


