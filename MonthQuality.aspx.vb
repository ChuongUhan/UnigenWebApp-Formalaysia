
Partial Class MonthQuality
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ' Dim Input As String = Request.QueryString("ID")

        ' Dim Myarry() As String
        'Myarry = Input.Split("^")

        Dim SDate As String = Session("SDate")
        Dim EDate As String = Session("EDate")
        'Dim ProcessID As Integer = Myarry(1)
        '  Dim Checlkpoint As String = Myarry(0)


        Dim ProcessID As Integer = Session("ProcessID")
        Dim Checlkpoint As String = Session("Process")


        lblCheckPoint.Text = Checlkpoint & " Monthly Defect Distribution"

        lblStart.Text = MonthName(Month(SDate)) + "-" + CType(SDate, Date).Year.ToString
        lblEnd.Text = MonthName(Month(EDate)) + "-" + CType(EDate, Date).Year.ToString

        If Not IsPostBack Then
            Dim dsQualitySummary As System.Data.DataSet
            dsQualitySummary = RPT.GetMonthSummaryRpt(SDate, EDate, ProcessID)

            'Dim dt As System.Data.DataTable
            'dt = dsQualitySummary.Tables(0)
            'Session("QualitySummary") = dt
            'gvQualiySummary.DataSource = dsQualitySummary.Tables(0)
            'gvQualiySummary.DataBind()
            MonthlyDefectBarImage.Visible = True
            MonthlyDefectBarImage.ImageUrl = "DefectMonthSummaryChart.aspx" ''?BarID=" & SDate & "^" & EDate & "^" & ProcessID & "^"

            Dim dsMonthlySummaryCrosstab As System.Data.DataSet
            dsMonthlySummaryCrosstab = RPT.GetSummaryDefectCrossTable(SDate, EDate, ProcessID)
            Dim dtQualitySummary As System.Data.DataTable
            dtQualitySummary = dsMonthlySummaryCrosstab.Tables(0)
            Session("QualitySummary") = dtQualitySummary
            gvMonthlySummaryCrosstab.DataSource = dtQualitySummary
            gvMonthlySummaryCrosstab.DataBind()
        End If
    End Sub

    Protected Sub gvMonthlySummaryCrosstab_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvMonthlySummaryCrosstab.PageIndexChanging
        gvMonthlySummaryCrosstab.DataSource = Session("QualitySummary")
        gvMonthlySummaryCrosstab.PageIndex = e.NewPageIndex
        gvMonthlySummaryCrosstab.DataBind()
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
     ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
    End Sub
    'Protected Sub gvQualiySummary_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvQualiySummary.PageIndexChanging

    '    gvQualiySummary.DataSource = Session("QualitySummary")
    '    gvQualiySummary.PageIndex = e.NewPageIndex
    '    gvQualiySummary.DataBind()

    'End Sub

    'Protected Sub gvQualiySummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvQualiySummary.RowDataBound
    '    If Not e.Row.RowType = DataControlRowType.Footer _
    '       And Not e.Row.RowType = DataControlRowType.Header _
    '       And Not e.Row.RowType = DataControlRowType.Pager Then
    '        e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
    '    End If

    '    If Not e.Row.RowType = DataControlRowType.Footer _
    '       And Not e.Row.RowType = DataControlRowType.Header _
    '       And Not e.Row.RowType = DataControlRowType.Pager Then
    '        If e.Row.RowState = DataControlRowState.Normal Then
    '            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
    '        ElseIf e.Row.RowState = DataControlRowState.Alternate Then
    '            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
    '        End If
    '    End If



    '    If e.Row.RowType = DataControlRowType.DataRow Then

    '        Dim myLink As New System.Web.UI.WebControls.HyperLink
    '        Dim myProcessID As String = e.Row.DataItem("ProcessID")
    '        Dim myWo As String = e.Row.DataItem("WO")
    '        Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
    '        Dim myQty As Integer = e.Row.DataItem("KitQty")
    '        Dim myControlStation As String = e.Row.DataItem("QcCheckPint")
    '        Dim myPqty As Integer = e.Row.DataItem("PassQty")
    '        Dim myFQty As Integer = e.Row.DataItem("FailQty")
    '        Dim myCust As String = e.Row.DataItem("CustomerName")
    '        Dim myMonth As String = e.Row.DataItem("Month")
    '        Dim mySDate As String = e.Row.DataItem("SDate")
    '        Dim myEDate As String = e.Row.DataItem("EDate")

    '        Dim Mylabel As System.Web.UI.WebControls.Label
    '        Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
    '        Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


    '        myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
    '        myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"
    '    End If
    'End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", True)
    End Sub
End Class
