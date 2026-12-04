
Partial Class SNDebugDailySummaryHome
    Inherits System.Web.UI.Page

    Dim dsQualitySummary As New System.Data.DataSet

    Protected Sub BtnStart_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
        If IsPostBack Then



            LblStart.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Sdate") = LblStart.Text
        End If
    End Sub

    Protected Sub BtnEnd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnEnd.Click
        If IsPostBack Then


            lblEnd.Text = Calendar1.SelectedDate.ToShortDateString
            Session("Edate") = lblEnd.Text
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Calendar1.SelectedDate = Date.Now
            LblStart.Text = Date.Now.ToShortDateString
            lblEnd.Text = Date.Now.ToShortDateString

            Dim dsFrom As System.Data.DataSet
            dsFrom = FALabDB.dsFAReceivingFrom()

            ddlBoardFrom.DataSource = dsFrom.Tables("FAReceivingFrom")

            ddlBoardFrom.DataTextField = "ProcessName"
            ddlBoardFrom.DataValueField = "ProcessID"
            ddlBoardFrom.DataBind()
            ddlBoardFrom.SelectedIndex = 0
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            dsQualitySummary = RPT.DsSnDebugSummaryByRecevDate(LblStart.Text, lblEnd.Text, ddlBoardFrom.SelectedItem.ToString.Trim)
            Dim dt As System.Data.DataTable
            dt = dsQualitySummary.Tables(0)
            gvQualiySummary.DataSource = dsQualitySummary.Tables(0)
            gvQualiySummary.DataBind()
            ViewState("Process") = ddlBoardFrom.SelectedItem.ToString.Trim

        End If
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



        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim myLink As New System.Web.UI.WebControls.LinkButton

            Dim myWo As String = e.Row.DataItem("WO")
            'Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")

            Dim myTotalQty As String = e.Row.DataItem("TotalQty")


            Dim myPassQty As String
            If e.Row.DataItem("Pass").ToString = System.DBNull.Value.ToString Then
                myPassQty = "0"
            Else
                myPassQty = e.Row.DataItem("Pass").ToString
            End If




            Dim myFailQty As String
            If e.Row.DataItem("Fail").ToString = System.DBNull.Value.ToString Then
                myFailQty = "0"
            Else
                myFailQty = e.Row.DataItem("Fail").ToString
            End If




            Dim myNoChangeQty As String
            If e.Row.DataItem("No Change").ToString = System.DBNull.Value.ToString Then
                myNoChangeQty = "0"
            Else
                myNoChangeQty = e.Row.DataItem("No Change").ToString
            End If



            Dim myNoDebugQty As String
            If e.Row.DataItem("No Updated").ToString = System.DBNull.Value.ToString Then
                myNoDebugQty = "0"
            Else
                myNoDebugQty = e.Row.DataItem("No Updated").ToString

            End If




            Dim MyYield As String = e.Row.DataItem("Debug Yield").ToString
            Dim mySDate As String = LblStart.Text
            Dim myEDate As String = lblEnd.Text



            myLink = CType(e.Row.FindControl("LnkBWO"), System.Web.UI.WebControls.LinkButton)
            myLink.PostBackUrl = "SnBoardDebugRpt1.aspx?WO=" & myWo & "&SDate=" & mySDate & "&EDate=" & myEDate & "&Process=" & ViewState("Process") _
            & "&Total=" & myTotalQty & "&Pass=" & myPassQty & "&Fail=" & myFailQty & "&NoChange=" & myNoChangeQty _
            & "&NoDebug=" & myNoDebugQty & "&Yield=" & MyYield
      

        End If


    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub

    Protected Sub ddlBoardFrom_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBoardFrom.SelectedIndexChanged
        ViewState("Process") = ddlBoardFrom.SelectedItem.ToString.Trim

    End Sub
End Class
