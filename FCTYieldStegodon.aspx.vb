
Partial Class FCTYieldStegodon
    Inherits System.Web.UI.Page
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

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Dim dsAssemblyYielySumWeek As System.Data.DataSet
        dsAssemblyYielySumWeek = RPT.UHAN_FCTYieldForStegodon(Format(CDate(LblStart.Text.Trim), "MM/dd/yyyy"), Format(CDate(Me.lblEnd.Text.Trim).AddDays(1), "MM/dd/yyyy"))
        Dim myDataTable As System.Data.DataTable
        myDataTable = dsAssemblyYielySumWeek.Tables(0)
        myDataTable.Columns.Add("Total")
        myDataTable.Columns.Add("Yield%")

        For Each dr As System.Data.DataRow In myDataTable.Rows

            dr(3) = CInt(dr(1)) + CInt(dr(2))

            dr(4) = FormatNumber(Math.Round(dr(2) / dr(3), 4) * 100, 2) & "%"

        Next
        GridView2.DataSource = myDataTable
        GridView2.DataBind()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
        End If
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
