
Partial Class FirstPassYieldReport
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            Session("Edate") = Date.Now.ToShortDateString
            Session("Sdate") = Date.Now.ToShortDateString
            Session("RptType") = "Weekly"

            Dim dsCheckPoint As System.Data.DataSet
            dsCheckPoint = QCData.UHAN_GetProcess()
            ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
            ddlProcess.DataValueField = "CheckPointID"
            ddlProcess.DataTextField = "QcCheckPint"
            ddlProcess.DataBind()

            'dsCheckPoint = QCData.UHAN_GetProcess()
            'ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
            'ddlProcess.DataValueField = "CheckPointID"
            'ddlProcess.DataTextField = "QcCheckPint"
            'ddlProcess.DataBind()
            Dim dswo As Data.DataSet

            dswo = QCData.UHAN_GetWO()
            Me.ddlWO.DataSource = dswo.Tables("WO")
            ddlWO.DataValueField = "WO"
            ddlWO.DataTextField = "WO"
            ddlWO.DataBind()

            'dsCheckPoint = QCData.UHAN_GetAssembly()
            'Me.ddlAssembly.DataSource = dsCheckPoint.Tables("CheckPoint")
            'ddlAssembly.DataValueField = "AssemblyNO"
            'ddlAssembly.DataTextField = "AssemblyNO"
            'ddlAssembly.DataBind()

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

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click

        If IsPostBack Then
            ViewState("DateDiff") = DateDiff("D", LblStart.Text.Trim, lblEnd.Text.Trim)
            If ViewState("DateDiff") < 0 Then
                lblErr.Text = "End Date can't be earlier the Start Date"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            Else
                Dim dsAssemblyYielySumWeek As System.Data.DataSet
                dsAssemblyYielySumWeek = RPT.UHAN_FPYRpt(Format(CDate(LblStart.Text.Trim), "MM/dd/yyyy"), Format(CDate(Me.lblEnd.Text.Trim).AddDays(1), "MM/dd/yyyy"), Me.ddlProcess.SelectedValue.Trim, Me.ddlAssembly.SelectedValue.Trim, Me.ddlWO.SelectedValue.Trim)
                Dim myDataTable As System.Data.DataTable
                ViewState("dsAssemblyYielySumWeek") = dsAssemblyYielySumWeek.Tables(0)
                myDataTable = dsAssemblyYielySumWeek.Tables(0)
                myDataTable.Columns.Add("Yield%")
                For Each dr As System.Data.DataRow In myDataTable.Rows

                    dr(4) = CDbl(dr(3)) / (CDbl(dr(2) + CDbl(dr(3))))

                Next
                Dim mydataView As System.Data.DataView = New System.Data.DataView(myDataTable)
                GridView2.DataSource = myDataTable
                GridView2.DataBind()
            End If
        End If



    End Sub


    Protected Sub GridView2_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView2.RowDataBound
        Dim J As Integer = 0
        For J = 0 To GridView2.Rows.Count - 1
            Dim Percent As Integer
            Percent = CDbl(GridView2.Rows(J).Cells(4).Text.ToString.Trim * 100)
            If Percent <= 99.8 Then
                GridView2.Rows(J).ForeColor = System.Drawing.Color.Red
            End If
        Next
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
