
Partial Class RptMonthSelection_nonUse
    Inherits System.Web.UI.Page
    Dim dsQualitySummary As New System.Data.DataSet

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnStart.Click
        If IsPostBack Then

            If Not Calendar1.SelectedDate = Nothing Then
                LblStart.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Sdate") = LblStart.Text
            Else
                LblStart.Text = Date.Now.ToShortDateString
                Session("Sdate") = LblStart.Text
            End If

        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then
            If Not Calendar1.SelectedDate = Nothing Then
                lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
                Session("Edate") = lblEnd.Text
            Else
                lblEnd.Text = Date.Now.ToShortDateString
                Session("Edate") = lblEnd.Text
            End If


        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString
            Session("RptType") = "Monthly Quality Detail Report"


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
            dsQualitySummary = QCData.GetMonthlyYieldAssemblyWOCustomerSummary(LblStart.Text, lblEnd.Text, ddlProcess.SelectedValue)
            Dim dt As System.Data.DataTable
            dt = dsQualitySummary.Tables(0)

            gvQualiySummary.DataSource = dsQualitySummary.Tables(0)
            gvQualiySummary.DataBind()
        End If
    End Sub

    Protected Sub gvQualiySummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvQualiySummary.RowDataBound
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



        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myProcessID As String = ddlProcess.SelectedValue
            Dim myWo As String = e.Row.DataItem("WO")
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim myQty As Integer = e.Row.DataItem("KitQty")
            Dim myControlStation As String = ddlProcess.SelectedItem.Text
            Dim myPqty As Integer = e.Row.DataItem("TotalPass")
            Dim myFQty As Integer = e.Row.DataItem("TotalFail")
            Dim myCust As String = e.Row.DataItem("CustomerName")
            Dim myMonth As String = e.Row.DataItem("MONTH")
            Dim Sdate As String = e.Row.DataItem("Sdate")
            Dim Edate As String = e.Row.DataItem("Edate")
            '  Dim Mylabel As System.Web.UI.WebControls.Label
            '  Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
            '  Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & Sdate & "^" & Edate & "^"
        End If



    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub
End Class
