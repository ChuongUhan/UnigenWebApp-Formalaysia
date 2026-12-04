
Partial Class RptSelection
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
            Session("RptType") = "Real Time Quality Detail Report"
        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        If IsPostBack Then
            dsQualitySummary = RPT.GetSummaryDataByTimeRange(LblStart.Text, lblEnd.Text)
            Dim dt As System.Data.DataTable
            dt = dsQualitySummary.Tables(0)
            gvQualiySummary.DataSource = dsQualitySummary.Tables(0)
            gvQualiySummary.DataBind()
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
            '  myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"

            myLink.NavigateUrl = "QRpt1.aspx?ProcessID=" & myProcessID & "&WO=" & myWo & "&Assy=" & myAssyNo & "&Qty=" & myQty & "&Station=" & myControlStation & "&Pqty=" & myPqty & "&FQty=" & myFQty & "&Cust=" & myCust & "&SDate=" & mySDate & "&EDate=" & myEDate


        End If


    End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub
End Class
