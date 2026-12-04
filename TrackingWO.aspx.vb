
Partial Class TrackingWO
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Calendar1.SelectedDate = Date.Now
            LblStart.Text = "01/01/2017"
            lblEnd.Text = Date.Now.ToShortDateString
            Session("Edate") = Date.Now.ToShortDateString
            Session("Sdate") = Date.Now.ToShortDateString
            Session("RptType") = "Weekly"

            Dim dsCheckPoint As System.Data.DataSet
            dsCheckPoint = QCData.UHAN_GetLine()
            ddlLine.DataSource = dsCheckPoint.Tables("CheckPoint")
            ddlLine.DataValueField = "StationID"
            ddlLine.DataTextField = "LName"
            ddlLine.DataBind()

            Dim dswo As Data.DataSet

            dswo = QCData.UHAN_GetWO()
            Me.ddlWO.DataSource = dswo.Tables("WO")
            ddlWO.DataValueField = "WO"
            ddlWO.DataTextField = "WO"
            ddlWO.DataBind()

            Dim dsass As Data.DataSet
            dsass = QCData.UHAN_GetAssembly()
            Me.ddlAssembly.DataSource = dsass.Tables("CheckPoint")
            ddlAssembly.DataValueField = "AssemblyNO"
            ddlAssembly.DataTextField = "AssemblyNO"
            ddlAssembly.DataBind()

        End If
    End Sub

    Protected Sub BtnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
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

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            'lblErr.Text = Me.ddlWO.SelectedValue.Trim & Me.ddlAssembly.SelectedValue.Trim & Me.ddlLine.SelectedValue.Trim
            ViewState("DateDiff") = DateDiff("D", LblStart.Text.Trim, lblEnd.Text.Trim)
            If ViewState("DateDiff") < 0 Then
                lblErr.Text = "End Date can't be earlier the Start Date"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub

            Else

                Dim dsAssemblyYielySumWeek As System.Data.DataSet
                dsAssemblyYielySumWeek = RPT.UHAN_PlanTracking(Format(CDate(LblStart.Text.Trim), "MM/dd/yyyy"), Format(CDate(Me.lblEnd.Text.Trim).AddDays(1), "MM/dd/yyyy"), Me.ddlWO.SelectedValue.Trim, Me.ddlAssembly.SelectedValue.Trim, Me.ddlLine.SelectedValue.Trim)
                Dim myDataTable As System.Data.DataTable
                myDataTable = dsAssemblyYielySumWeek.Tables(0)
                Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
                GridView1.DataSource = myDataTable
                GridView1.DataBind()
            End If
        End If
    End Sub
End Class
