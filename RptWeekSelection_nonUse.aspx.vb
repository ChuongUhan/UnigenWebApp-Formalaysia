
Partial Class RptWeekSelection_nonUse
    Inherits System.Web.UI.Page

    Dim dsQualitySummary As New System.Data.DataSet

    Protected Sub Button2_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnStart.Click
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
            Session("RptType") = "Weekly Quality Detail Report"
            WeeklyDefectBarImage.Visible = False


            Dim dsCheckPoint As System.Data.DataSet
            dsCheckPoint = QCData.GetCheckpoint()

            ddlProcess.DataSource = dsCheckPoint.Tables("CheckPoint")
            ddlProcess.DataValueField = "CheckPointID"
            ddlProcess.DataTextField = "QcCheckPint"
            ddlProcess.DataBind()

            Label6.Visible = False
            Label9.Visible = False

        End If

    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Try



            If IsPostBack Then


                WeeklyDefectBarImage.Visible = True
                WeeklyDefectBarImage.ImageUrl = "DefectBarChart1.aspx?BarID=" & LblStart.Text & "^" & lblEnd.Text & "^" & ddlProcess.SelectedValue & "^"





                Dim dsWeelyYield As System.Data.DataSet
                dsWeelyYield = QCData.GetWeeklyYieldSummary(LblStart.Text, lblEnd.Text, ddlProcess.SelectedValue)
                If dsWeelyYield.Tables(0).Rows.Count > 0 Then
                    Label6.Visible = True
                    GVWeeklyYield.DataSource = dsWeelyYield.Tables(0)
                    GVWeeklyYield.DataBind()
                End If



                Dim dsWeelyYieldCustomerAssy As System.Data.DataSet
                dsWeelyYieldCustomerAssy = QCData.GetWeeklyYieldAssemblyWOCustomerSummary(LblStart.Text, lblEnd.Text, ddlProcess.SelectedValue)
                If dsWeelyYieldCustomerAssy.Tables(0).Rows.Count > 0 Then
                    Label9.Visible = True

                    GvWeeklyCustomerAssyWo.DataSource = dsWeelyYieldCustomerAssy.Tables("WeeklyYieldAssemblyWOCustomerSummary")
                    GvWeeklyCustomerAssyWo.DataBind()

                End If
            End If
        Catch ex As Exception
            Throw

        End Try
    End Sub

    'Protected Sub gvQualiySummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvQualiySummary.RowDataBound
    '    '    If Not e.Row.RowType = DataControlRowType.Footer _
    '    '       And Not e.Row.RowType = DataControlRowType.Header _
    '    '       And Not e.Row.RowType = DataControlRowType.Pager Then
    '    '        e.Row.Attributes.Add("onmouseover", "this.style.backgroundColor='#E48484';this.style.color='#FFFFFF';")
    '    '    End If

    '    '    If Not e.Row.RowType = DataControlRowType.Footer _
    '    '       And Not e.Row.RowType = DataControlRowType.Header _
    '    '       And Not e.Row.RowType = DataControlRowType.Pager Then
    '    '        If e.Row.RowState = DataControlRowState.Normal Then
    '    '            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#FFFFFF';this.style.color='';")
    '    '        ElseIf e.Row.RowState = DataControlRowState.Alternate Then
    '    '            e.Row.Attributes.Add("onmouseout", "this.style.backgroundColor='#F5F5F5';this.style.color='';")
    '    '        End If
    '    '    End If



    '    If e.Row.RowType = DataControlRowType.DataRow Then

    '        Dim myLink As New System.Web.UI.WebControls.HyperLink
    '        Dim myProcessID As String = e.Row.DataItem("ProcessID")
    '        Dim myWo As String = e.Row.DataItem("WO")
    '        Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
    '        Dim myQty As Integer = e.Row.DataItem("KitQty")
    '        Dim myControlStation As String = e.Row.DataItem("QcCheckPint")
    '        Dim myPqty As Integer = e.Row.DataItem("PassQty")
    '        Dim myFQty As Integer = e.Row.DataItem("FailQty")
    '        Dim myCust As String = e.Row.DataItem("CustomerName")
    '        Dim myWeek As String = e.Row.DataItem("Week")
    '        Dim mySDate As String = e.Row.DataItem("SDate")
    '        Dim myEDate As String = e.Row.DataItem("EDate")

    '        Dim Mylabel As System.Web.UI.WebControls.Label
    '        Mylabel = CType(e.Row.FindControl("Label2"), System.Web.UI.WebControls.Label)
    '        Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))


    '        myLink = CType(e.Row.FindControl("HyperLink1"), System.Web.UI.WebControls.HyperLink)
    '        myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"
    '    End If








    '  End Sub


    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub


    Protected Sub GvWeeklyCustomerAssyWo_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvWeeklyCustomerAssyWo.RowDataBound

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
            Dim myProcessID As Integer = ddlProcess.SelectedValue
            Dim myWo As String = e.Row.DataItem("WO")
            Dim myAssyNo As String = e.Row.DataItem("AssemblyNO")
            Dim myQty As Integer = e.Row.DataItem("KitQty")
            Dim myCust As String = e.Row.DataItem("CustomerName")
            Dim mySDate As String = LblStart.Text
            Dim myEDate As String = lblEnd.Text
            Dim myControlStation As String = ddlProcess.SelectedItem.Text
            Dim myPqty As Integer = e.Row.DataItem("TotalPass")
            Dim myFQty As Integer = e.Row.DataItem("TotalFail")
            Dim myWeek As String = e.Row.DataItem("Week")

            myLink = CType(e.Row.FindControl("HyperLink2"), System.Web.UI.WebControls.HyperLink)
            myLink.NavigateUrl = "QRpt1.aspx?ID=" & myProcessID & "^" & myWo & "^" & myAssyNo & "^" & myQty & "^" & myControlStation & "^" & myPqty & "^" & myFQty & "^" & myCust & "^" & mySDate & "^" & myEDate & "^"




            Dim Mylabel As System.Web.UI.WebControls.Label
            Mylabel = CType(e.Row.FindControl("Label8"), System.Web.UI.WebControls.Label)
            Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))
        End If
    End Sub

    Protected Sub GVWeeklyYield_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVWeeklyYield.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim myPqty As Integer = e.Row.DataItem("TotalPass")
            Dim myFQty As Integer = e.Row.DataItem("TotalFail")
            Dim Mylabel As System.Web.UI.WebControls.Label
            Mylabel = CType(e.Row.FindControl("lblYield"), System.Web.UI.WebControls.Label)
            Mylabel.Text = FormatPercent(myPqty / (myPqty + myFQty))
        End If
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
        ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

End Class
