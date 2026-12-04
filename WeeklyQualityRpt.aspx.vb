
Partial Class WeeklyQualityRpt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

     
            Dim SDate As String = Session("SDate")
            Dim EDate As String = Session("EDate")

            Dim ProcessID As Integer = Session("ProcessID")
            Dim Checlkpoint As String = Session("Process")
            lblCheckPoint.Text = Checlkpoint & " Weekly Defect Distribution"
            lblStart.Text = CType(SDate, Date).Year.ToString + " Week " + Pub.Weeknumber_Entire4DayWeekRule(SDate).ToString
            lblEnd.Text = CType(EDate, Date).Year.ToString + " Week " + Pub.Weeknumber_Entire4DayWeekRule(EDate).ToString




            Dim dsWeekCrosstab As System.Data.DataSet

            WeeklyDefectBarImage.Visible = True


            dsWeekCrosstab = RPT.GetWeeklySummaryDefectCrossTable(Session("Sdate"), Session("Edate"), Session("ProcessID"))
            GvWeekCrosstab.DataSource = dsWeekCrosstab.Tables(0)
            GvWeekCrosstab.DataBind()

            WeeklyDefectBarImage.ImageUrl = "DefectWeeklySummaryChart.aspx"
        Catch ex As Exception

            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
    ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
    End Sub




    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
