
Partial Class HistoryDebugRework
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Me.Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            Session("Edate") = Date.Now.ToShortDateString
            Session("Sdate") = Date.Now.ToShortDateString
            Session("RptType") = "Weekly"

            Dim dsCustomer As System.Data.DataSet
            dsCustomer = CustomerDB.UHAN_GetConclustion()
            Me.dllConclusion.DataSource = dsCustomer.Tables("ActiveCustomer")
            dllConclusion.DataValueField = "DebugStatusID"
            dllConclusion.DataTextField = "Status"
            dllConclusion.DataBind()
            dllConclusion.SelectedIndex = 0

            Dim dsProcess As System.Data.DataSet
            dsProcess = CustomerDB.UHAN_GetMainProcess()
            Me.ddlProcess.DataSource = dsProcess.Tables("ActiveCustomer")
            ddlProcess.DataValueField = "ProcessID"
            ddlProcess.DataTextField = "ProcessName"
            ddlProcess.DataBind()
            ddlProcess.SelectedIndex = 0

            Dim dsWO As System.Data.DataSet
            dsWO = CustomerDB.UHAN_GetMainWO()
            Me.dllWO.DataSource = dsWO.Tables("WO")
            dllWO.DataValueField = "wo"
            dllWO.DataTextField = "wo"
            dllWO.DataBind()
            dllWO.SelectedIndex = 0

            Dim dsass As Data.DataSet
            dsass = QCData.UHAN_GetAssembly()
            Me.ddlAssembly.DataSource = dsass.Tables("CheckPoint")
            ddlAssembly.DataValueField = "AssemblyNO"
            ddlAssembly.DataTextField = "AssemblyNO"
            ddlAssembly.DataBind()
            ddlAssembly.SelectedIndex = 0
        End If
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            ViewState("DateDiff") = DateDiff("D", LblStart.Text.Trim, lblEnd.Text.Trim)
            If ViewState("DateDiff") < 0 Then
                lblErr.Text = "End Date can't be earlier the Start Date"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
               
            Else

                Dim dsAssemblyYielySumWeek As System.Data.DataSet
                If Me.RbtIsSN.Checked = True Then
                    dsAssemblyYielySumWeek = RPT.UHAN_ReportDebugReworkDetail(Format(CDate(LblStart.Text.Trim), "MM/dd/yyyy"), Format(CDate(Me.lblEnd.Text.Trim).AddDays(1), "MM/dd/yyyy"), Me.dllWO.SelectedValue.Trim, Me.ddlAssembly.SelectedValue.Trim, Me.ddlProcess.SelectedValue.Trim, Me.dllConclusion.SelectedValue.Trim, True)
                    Dim myDataTable As System.Data.DataTable
                    myDataTable = dsAssemblyYielySumWeek.Tables(0)
                    Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
                    GridView1.DataSource = myDataTable
                    GridView1.DataBind()
                ElseIf Me.RbtNonSN.Checked = True Then
                    dsAssemblyYielySumWeek = RPT.UHAN_ReportDebugReworkDetail(Format(CDate(LblStart.Text.Trim), "MM/dd/yyyy"), Format(CDate(Me.lblEnd.Text.Trim).AddDays(1), "MM/dd/yyyy"), Me.dllWO.SelectedValue.Trim, Me.ddlAssembly.SelectedValue.Trim, Me.ddlProcess.SelectedValue.Trim, Me.dllConclusion.SelectedValue.Trim, False)
                    Dim myDataTable As System.Data.DataTable
                    myDataTable = dsAssemblyYielySumWeek.Tables(0)
                    Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
                    GridView1.DataSource = myDataTable
                    GridView1.DataBind()
                End If
            End If
        End If
    End Sub

    Protected Sub BtnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                LblStart.Text = Calendar1.SelectedDate.ToShortDateString
            Else
                LblStart.Text = Date.Now.ToShortDateString
            End If
        End If
    End Sub
    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
            Else
                lblEnd.Text = Date.Now.ToShortDateString
            End If
        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
