Imports System.Data
Partial Class ReceivigInspectionRptSelection
    Inherits System.Web.UI.Page

    Protected Sub btnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                LblStart.Text = Calendar1.SelectedDate.ToShortDateString
                ViewState("Sdate") = Calendar1.SelectedDate.ToShortDateString
            Else
                LblStart.Text = Date.Now.ToShortDateString
                ViewState("Sdate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
                ViewState("Edate") = Calendar1.SelectedDate.ToShortDateString
            Else
                lblEnd.Text = Date.Now.ToShortDateString
                ViewState("Edate") = Date.Now.ToShortDateString
            End If
        End If
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            ViewState("Edate") = Date.Now.ToShortDateString
            ViewState("Sdate") = Date.Now.ToShortDateString
        End If







    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then

            ViewState("DateDiff") = DateDiff("D", ViewState("Sdate"), ViewState("Edate"))
            If ViewState("DateDiff") < 0 Then
                lblErr.Text = "End Date can't be earlier the Start Date"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub

            Else

                lblErr.Text = ""
                lblErr.ForeColor = Drawing.Color.Aqua
                
                If ddlRepType.SelectedValue = 1 Then

                    Dim dsFLDays As DataSet
                    dsFLDays = RPT.Get1stAndLstDayOfQWeek(ViewState("Sdate"), ViewState("Edate"))
                    Dim FstDayOfQWeek As String
                    Dim LstDayOfQWeek As String

                    FstDayOfQWeek = dsFLDays.Tables(0).Rows(0).Item(0)
                    LstDayOfQWeek = dsFLDays.Tables(0).Rows(0).Item(1)
                    Response.Redirect("WeeklyReceivingRpt.aspx?ID=" & FstDayOfQWeek & "^" & LstDayOfQWeek & "^", False)
                ElseIf ddlRepType.SelectedValue = 2 Then
                    ' Response.Write(Session("ReptType"))



                    Response.Redirect("RptReceivinglog.aspx?ID=" & ViewState("Sdate") & "^" & ViewState("Edate") & "^", False)
                End If
            End If


        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
