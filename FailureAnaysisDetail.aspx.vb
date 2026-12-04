
Partial Class FailureAnaysisDetail
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Dim dsFailureAnalysis As System.Data.DataSet
            dsFailureAnalysis = FALabDB.dsFailureAnalysisTemplate()
            gvFailureDetail.DataSource = dsFailureAnalysis.Tables(0)
            gvFailureDetail.DataBind()
            lblUser.Text = Session("User")
            lblSupervisor.Text = Session("Supervisor")
            ViewState("UserID") = Session("UserID")
            lblDate.Text = Date.Today.ToShortDateString


            Dim dsShift As System.Data.DataSet
            dsShift = UserLogin.SelectShift
            ddlShift.DataSource = dsShift.Tables("Shift")
            ddlShift.DataValueField = "ID"
            ddlShift.DataTextField = "Shift"
            ddlShift.DataBind()



            Dim dsTester As System.Data.DataSet
            dsTester = TestingBD.GetTesters
            ddlTester.DataSource = dsTester.Tables(0)
            ddlTester.DataValueField = "TesterID"
            ddlTester.DataTextField = "TesterName"
            ddlTester.DataBind()



        End If


        If IsPostBack Then
            For Each row As GridViewRow In gvFailureDetail.Rows
                Dim Loc As String
                Loc = (CType(CType(row.FindControl("txtSn"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

                If Loc.Trim = "" Then

                    CType(CType(row.FindControl("txtSn"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Focus()
                    ViewState("Status") = 0

                    Exit Sub
                End If


            Next
            ViewState("Status") = 1
        End If

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then
            Dim Cnt As Integer
            Cnt = 0

            For Each row As GridViewRow In gvFailureDetail.Rows
                Dim SN, Defect, Location, Status, Comment, ActionTaken, Failure As String
                Dim DefectIndex As Integer
                SN = CType(CType(row.FindControl("txtSn"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                Location = CType(CType(row.FindControl("txtDefectLoc"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                '   Defect = CType(CType(row.FindControl("txtDefect"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim

                Defect = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text, String).Trim
                DefectIndex = CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
                Status = CType(CType(row.FindControl("ddlStatus"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text.ToString.Trim
                ActionTaken = CType(CType(row.FindControl("txtAction"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
                Comment = CType(CType(row.FindControl("txtComment"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                ' Failure = CType(CType(row.FindControl("txtFailure"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim

                Failure = CType(CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text, String).Trim


                Cnt += 1
                If SN <> "" And Status = "Select One" Then
                    lblErr.Text = "Please select either Pass Or Fail Status at row " & Cnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                    lblErr.ForeColor = Drawing.Color.Red
                End If

                If SN <> "" And DefectIndex = 0 Then
                    lblErr.Text = "Please select a defect description at row  " & Cnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                    lblErr.ForeColor = Drawing.Color.Red
                End If


                If SN <> "" And Location = "" And Status <> "Pass" Then
                    lblErr.Text = "Please enter defected location  at row  " & Cnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                    lblErr.ForeColor = Drawing.Color.Red
                End If

                If SN <> "" And ActionTaken = "" And Status <> "Pass" Then
                    lblErr.Text = "What have you did to fix the problem?  at row  " & Cnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                    lblErr.ForeColor = Drawing.Color.Red
                End If

                If SN <> "" And Failure = "Select One" Then
                    lblErr.Text = "Please select a failure description!  at row  " & Cnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                    lblErr.ForeColor = Drawing.Color.Red
                End If

            Next


            If FALabDB.CheckFailureBatchID(txtBatchID.Text.Trim, txtWo.Text.Trim).ToString.Trim = "Notmatch" Then
                lblErr.Text = "Combination of BatchID and Order# can't be found in system!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            ElseIf FALabDB.CheckFailureBatchID(txtBatchID.Text.Trim, txtWo.Text.Trim).ToString.Trim = "Match" Then
                Dim OrderStatus As Integer
                OrderStatus = RbtnStatus.SelectedIndex
                FALabDB.UpdateFailureBatchStatus(txtBatchID.Text.Trim, txtWo.Text.Trim, ViewState("UserID"), OrderStatus)
            End If




            Try
                For Each row As GridViewRow In gvFailureDetail.Rows
                    Dim SN, Defect, Location, Status, Comment, ActionTaken, Failure As String
                    SN = CType(CType(row.FindControl("txtSn"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    Location = CType(CType(row.FindControl("txtDefectLoc"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    '  Defect = CType(CType(row.FindControl("txtDefect"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    Defect = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text, String)

                    Status = CType(CType(row.FindControl("ddlStatus"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text.ToString.Trim
                    ActionTaken = CType(CType(row.FindControl("txtAction"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
                    Comment = CType(CType(row.FindControl("txtComment"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.Trim
                    '   Failure = CType(CType(row.FindControl("txtFailure"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text.ToString.Trim
               
                    Failure = CType(CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.Text, String)

                    If SN <> "" Then

                        FALabDB.InsertFailureDetailInfo(txtWo.Text.Trim, SN, txtBatchID.Text.Trim, Defect, Location, Comment, ViewState("UserID"), Status, ActionTaken, Failure, ddlTester.SelectedValue)




                    End If

                Next
                Response.Redirect("FALabLogin.aspx?ID=FaDebug", False)

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If

    End Sub

End Class
