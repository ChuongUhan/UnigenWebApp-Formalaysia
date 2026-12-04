
Partial Class MonthlyQuality1
    Inherits System.Web.UI.Page


    Protected Sub gvQualiySummary_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvQualiySummary.PageIndexChanging
        gvQualiySummary.DataSource = Session("QualitySummary")
        gvQualiySummary.PageIndex = e.NewPageIndex
        gvQualiySummary.DataBind()
    End Sub

    Protected Sub gvQualiySummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvQualiySummary.RowDataBound
        If Not IsPostBack Then
            If Not e.Row.RowType = DataControlRowType.Footer _
               And Not e.Row.RowType = DataControlRowType.Header _
               And Not e.Row.RowType = DataControlRowType.Pager Then
                e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
            End If
            If Not e.Row.RowType = DataControlRowType.Footer _
               And Not e.Row.RowType = DataControlRowType.Header _
               And Not e.Row.RowType = DataControlRowType.Pager Then
                If e.Row.RowState = DataControlRowState.Normal Then
                    e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
                ElseIf e.Row.RowState = DataControlRowState.Alternate Then
                    e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
                End If

                If e.Row.RowType = DataControlRowType.DataRow Then

                    Dim myLink As New System.Web.UI.WebControls.HyperLink
                    Dim myProcessID As String = e.Row.DataItem("ProcessID")
                    Dim myWo As String = e.Row.DataItem("WO")
                    Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
                    Dim myQty As Integer = e.Row.DataItem("KitQty")
                    Dim myControlStation As String = e.Row.DataItem("QcCheckPint")
                    Dim myPqty As Integer = e.Row.DataItem("PassQty")
                    Dim myFQty As Integer = e.Row.DataItem("FailQty")
                    Dim myCust As String = e.Row.DataItem("CustomerName")
                    Dim myMonth As String = e.Row.DataItem("Month")
                    Dim mySDate As String = e.Row.DataItem("SDate")
                    Dim myEDate As String = e.Row.DataItem("EDate")

                    Dim Mylabel As System.Web.UI.WebControls.Label
                    Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
                    Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))
                    myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
                    myLink.NavigateUrl = "QRpt1.aspx?ProcessID=" & myProcessID & "&WO=" & myWo & "&Assy=" & myAssyNo & "&Qty=" & myQty & "&Station=" & myControlStation & "&Pqty=" & myPqty & "&FQty=" & myFQty & "&Cust=" & myCust & "&SDate=" & mySDate & "&EDate=" & myEDate


                End If
            End If
        End If

    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub

    Protected Sub ImageButton1_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImageButton1.Click
        Response.Redirect("MonthQuality.aspx")
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        Dim SDate As String = Session("SDate")
        Dim EDate As String = Session("EDate")
        Dim ProcessID As Integer = Session("ProcessID")
        Dim Checlkpoint As String = Session("Process")
        lblCheckPoint.Text = Checlkpoint & " Monthly Defect In Assemblies"
        lblStart.Text = MonthName(Month(SDate)) + "-" + CType(SDate, Date).Year.ToString
        lblEnd.Text = MonthName(Month(EDate)) + "-" + CType(EDate, Date).Year.ToString








        '  If Not IsPostBack Then
        Dim dsQualitySummary As New System.Data.DataSet
        dsQualitySummary = RPT.GetMonthSummaryRpt(Session("Sdate"), Session("Edate"), Session("ProcessID"))



        Dim dt As System.Data.DataTable
        dt = dsQualitySummary.Tables(0)

        'If dt.Rows.Count = 0 Then
        '    ImageButton1.Visible = False
        '    ImageButton1.Enabled = False
        'Else

        Session("QualitySummary") = dt
        gvQualiySummary.DataSource = dsQualitySummary.Tables(0)
        gvQualiySummary.DataBind()
        ImageButton1.Visible = True
        ImageButton1.Enabled = True
        ImageButton1.ImageUrl = "~/DefectMonthSummaryChart.aspx"

        '   End If

        '  End If
    End Sub

End Class
