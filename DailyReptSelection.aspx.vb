
Partial Class DailyReptSelection
    Inherits System.Web.UI.Page
    Dim dsQualitySummary As New System.Data.DataSet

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
            lblGiven.Visible = False
            txtGiven.Visible = False

            Session("Edate") = Date.Now.ToShortDateString
            Session("Sdate") = Date.Now.ToShortDateString
            Session("RptType") = " Daily "
            lblErr.Text = ""

            Dim dsCheckPoint As System.Data.DataSet
            dsCheckPoint = QCData.GetCheckpoint()
            ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
            ddlProcess.DataValueField = "CheckPointID"
            ddlProcess.DataTextField = "QcCheckPint"
            ddlProcess.DataBind()
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click



        ''    If Not IsPostBack Then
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
            If ddlType.SelectedValue = 2 Then
                ' Response.Write(Session("ReptType"))
                Response.Redirect("QCAssemblySummary.aspx", False)
            ElseIf ddlType.SelectedValue = 1 Then
                ' Response.Write(Session("ReptType"))
                Response.Redirect("QCWoRptSummary.aspx", False)
            ElseIf ddlType.SelectedValue = 3 Then
                Session("WO") = txtGiven.Text.Trim
                Response.Redirect("QCGivenWoRpt.aspx", False)
            ElseIf ddlType.SelectedValue = 4 Then
                Session("Assy") = txtGiven.Text.Trim
                Response.Redirect("QCGivenAssySummary.aspx", False)
            End If

        End If


        'End If



        'If IsPostBack Then
        '    dsQualitySummary = RPT.GetSummaryDataByTimeRange(LblStart.Text, lblEnd.Text)
        '    '  Dim dt As System.Data.DataTable
        '    '    dt = dsQualitySummary.Tables(0)

        '    '     dt.Columns.Add(New System.Data.DataColumn("Title", GetType(String)))

        '    gvQualiySummary.DataSource = dsQualitySummary.Tables(0)
        '    gvQualiySummary.DataBind()
        'End If





    End Sub

    Protected Sub gvQualiySummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvQualiySummary.RowDataBound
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
        End If


        'WO PassQty FailQty Month QcCheckPint ProcessID AssemblyNO CustomerName KitQty 
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.HyperLink
            Dim myProcessID As String = e.Row.DataItem("ProcessID")



            Dim myWo As String = e.Row.DataItem("WO")
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim myQty As Integer = e.Row.DataItem("KitQty")
            Dim myControlStation As String = e.Row.DataItem("Control Point")
            Dim myPqty As Integer = e.Row.DataItem("Pass Qty")
            Dim myFQty As Integer = e.Row.DataItem("Failed Qty")
            Dim myCust As String = e.Row.DataItem("CustomerName")
            Dim mySDate As String = LblStart.Text
            Dim myEDate As String = lblEnd.Text



            Dim Mylabel As System.Web.UI.WebControls.Label
            Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
            Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


            myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
            ' If myFQty > 0 Then
            myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"
            ' End If

        End If

    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub ddlType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlType.SelectedIndexChanged
        If IsPostBack Then

            If ddlType.SelectedValue = 3 Then
                lblGiven.Visible = True
                lblGiven.Text = "Given WO#"
                txtGiven.Visible = True
                txtGiven.Text = ""

            ElseIf ddlType.SelectedValue = 4 Then
                lblGiven.Visible = True
                lblGiven.Text = "Given Assembly#"
                txtGiven.Visible = True
                txtGiven.Text = ""
            Else
                lblGiven.Text = ""
                lblGiven.Visible = False
                txtGiven.Visible = False
                txtGiven.Text = ""
            End If
        End If
    End Sub
End Class
