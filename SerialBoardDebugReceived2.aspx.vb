
Imports System.Data

Partial Class SerialBoardDebugReceived2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Response.Cache.SetExpires(DateTime.Now)
        Try
            If Not IsPostBack Then


                lblDate.Text = Date.Now.ToShortDateString
                lblFrom.Text = Session("ReceiveFrom")
                ViewState("UserID") = Request.QueryString("UserID").Trim
                ViewState("User") = Request.QueryString("User").Trim
                lblUser.Text = ViewState("User")
                lblSupervisor.Text = Session("Supervisor")


                Dim dsRevdSNBoardDebugTemplate As DataSet
                dsRevdSNBoardDebugTemplate = FALabDB.dsRevdSNBoardDebugTemplate
                GVReceived.DataSource = dsRevdSNBoardDebugTemplate.Tables(0)
                GVReceived.DataBind()
                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()


            End If

            If IsPostBack Then
                For Each row As GridViewRow In GVReceived.Rows
                    Dim txtSN As String
                    txtSN = (CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    If txtSN.Trim = "" Then
                        CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Focus()
                        Exit Sub
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox(ex.ToString)
        End Try




    End Sub
    Protected Sub Page_Error(ByVal sender As Object, _
        ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub


    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click




        Try
            Dim RowCnt As Integer = 0
            For Each row As GridViewRow In GVReceived.Rows
                Dim SN As String
                '    ''  Dim Failure As String
                '    Dim Comments As String
                '    ''  Dim SelectIndex As Integer

                SN = (CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                '    ''Failure = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
                '    '' SelectIndex = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
                '    Comments = (CType(CType(row.FindControl("txtComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If SN.Trim <> "" Then
                    '        '  Response.Write(SN & Space(1) & Failure & Comments & "</br>")
                    '        MessageBox("Missig Failure Description!")
                    '        CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).Focus()
                    RowCnt += 1
                End If

            Next

            FALabDB.InsertRMAreceivingInfo1(txtWo.Text.Trim, txtAssy.Text.Trim, txtBatchID.Text.Trim, lblDate.Text.Trim, RowCnt, txtComments.Text.Trim, ViewState("UserID"), lblFrom.Text.Trim, ddlShift.SelectedItem.ToString)

            For Each row As GridViewRow In GVReceived.Rows
                Dim SN As String
                '' Dim Failure As String
                Dim Comments As String
                '  Dim SelectIndex As Integer

                SN = (CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                '' Failure = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
                ' SelectIndex = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
                Comments = (CType(CType(row.FindControl("txtComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If SN.Trim <> "" Then
                    FALabDB.InsertFailureAnalysisReceivedDetails(txtBatchID.Text.Trim, SN, "Fail Test", Comments)
                End If

            Next

            Response.Redirect("DataHome.aspx", False)
        Catch ex As Exception
            MessageBox(ex.ToString)
        End Try


    End Sub
    Private Sub MessageBox(ByVal strMsg As String)

        ' generate a popup message using javascript alert function
        ' dumped into a label with the string argument passed in
        ' to supply the alert box text
        Dim lbl As New Label
        lbl.Text = "<script language='javascript'>" & Environment.NewLine _
        & "window.alert(" & "'" & strMsg & "'" & ")</script>"

        ' add the label to the page to display the alert
        Page.Controls.Add(lbl)

    End Sub




    Protected Sub btnGetSubBatchID_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGetSubBatchID.Click
        If IsPostBack Then


            If ViewState("ReworkID") Is Nothing Then
                Dim ReworkID As String
                ReworkID = ControlNumber.GetControlNum()
                ViewState("ReworkID") = ReworkID
                txtBatchID.Text = ReworkID
                txtBatchID.ForeColor = Drawing.Color.Red

            End If
        End If

    End Sub




    'Protected Sub btn_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles_Click
    '    If Not IsPostBack Then
    '        Response.Redirect("DataHome.aspx", False)
    '    End If
    'End Sub
End Class

