
Partial Class RptMonthSelection
    Inherits System.Web.UI.Page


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
            Session("RptType") = "Monthly"
            Dim dsCheckPoint As System.Data.DataSet
            dsCheckPoint = QCData.GetCheckpoint()
            ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
            ddlProcess.DataValueField = "CheckPointID"
            ddlProcess.DataTextField = "QcCheckPint"
            ddlProcess.DataBind()
        End If
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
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
            '' Session("ReptType") = ddlRepType.SelectedValue
            If ddlRepType.SelectedValue = 1 Then
                ' Response.Write(Session("ReptType"))
                Response.Redirect("MonthlyYield2.aspx", False)

            Else
                ' Response.Write(Session("ReptType"))
                Response.Redirect("MonthlyQuality1.aspx", False)
            End If

        End If

    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
