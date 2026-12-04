
Imports System.Data

Partial Class SerialBoardDebugReceived
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Response.Cache.SetCacheability(HttpCacheability.NoCache)
        'Response.Cache.SetExpires(DateTime.Now)
        Try
            If Not IsPostBack Then
                lblDate.Text = Date.Now.ToShortDateString
                ' lblFrom.Text = Session("ReceiveFrom")
                '   ViewState("UserID") = Request.QueryString("UserID").Trim
                ViewState("User") = Request.QueryString("recipient").Trim

                ViewState("sender") = Request.QueryString("Sender").Trim
                ViewState("recipient") = Request.QueryString("recipient").Trim


                lblUser.Text = ViewState("User")

                lblSender.Text = ViewState("sender")


                ViewState("SNenable") = CType(Request.QueryString("SN"), Boolean)



                ViewState("FromProcessID") = Request.QueryString("ProcessID")

                ViewState("FromProcess") = Request.QueryString("Process")



                ViewState("RecipientID") = Request.QueryString("RecipientID").Trim



                'ViewState("ToProcessID") = Request.QueryString("ProcessID")
                'ViewState("ToProcess") = Request.QueryString("Process")

                ' lblTransferLog.Text = " TRANSACTION FROM " & ViewState("FromProcess")
                '   lblRecipient.Text = ViewState("recipient")
                '  ViewState("BatchID") = Request.QueryString("BatchID").Trim
                ' lblUser.Text = ViewState("User")



                lblFrom.Text = ViewState("FromProcess")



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
                Dim lastSn As String = ""
                Dim CurrentSN As String = ""
                For Each row As GridViewRow In GVReceived.Rows
                    Dim txtSN As String
                    txtSN = (CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    If txtSN.Trim = "" Then
                        CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Focus()
                        Dim RecvHis As System.Data.DataSet
                        RecvHis = FALabDB.dsRMAModuleRecvOrder(lstLastSN.Items(0).ToString)
                        GVSNReceive.DataSource = RecvHis.Tables(0)
                        GVSNReceive.DataBind()
                        Dim SNQAHistory As System.Data.DataSet
                        SNQAHistory = FALabDB.dsSnModuleWoHistory(lstLastSN.Items(0).ToString)
                        GVSNPassQA.DataSource = SNQAHistory.Tables(0)
                        GVSNPassQA.DataBind()
                        Exit Sub
                    Else
                        lstLastSN.Items.Clear()
                        lstLastSN.Items.Add(txtSN)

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
            Dim Checked As Boolean

            Checked = CType(CType(GVReceived.HeaderRow.FindControl("CheckBox1"), Web.UI.WebControls.CheckBox).Checked, Boolean)

            Dim FirststFailure As String = ""

            Dim RowCnt As Integer = 0
            '  Dim SNCnt As Integer = 0
            For I As Integer = 0 To GVReceived.Rows.Count - 1

                Dim row As GridViewRow = GVReceived.Rows(I)

                ''  For Each row As GridViewRow In GVReceived.Rows
                Dim SN As String
                Dim Failure As String
                Dim Comments As String
                Dim SelectIndex As Integer

                SN = (CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                Failure = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
                SelectIndex = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
                Comments = (CType(CType(row.FindControl("txtComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If I = 0 Then
                    FirststFailure = Failure
                End If

                If SN.Trim <> "" And SelectIndex = 0 Then
                    '  Response.Write(SN & Space(1) & Failure & Comments & "</br>")
                    If I = 0 Then
                        MessageBox("Missig Failure Description!")
                        CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).Focus()
                        Exit Sub
                    ElseIf I > 0 Then
                        If Checked = False Then
                            MessageBox("Missig Failure Description!")
                            CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).Focus()
                            Exit Sub
                        End If
                    End If
                End If
                If SN.Trim <> "" Then
                    RowCnt += 1
                End If
            Next

            '   FALabDB.InsertRMAreceivingInfo1(txtWo.Text.Trim, txtAssy.Text.Trim, txtBatchID.Text.Trim, lblDate.Text.Trim, RowCnt, txtComments.Text.Trim, ViewState("UserID"), lblFrom.Text.Trim, ddlShift.SelectedItem.ToString)


            FALabDB.InsertRMAreceivingInfo3(txtWo.Text.Trim, txtAssy.Text.Trim, txtBatchID.Text.Trim, RowCnt, txtComments.Text.Trim, ViewState("recipient"), ViewState("sender"), lblFrom.Text.Trim, "Repair Center", ddlShift.SelectedItem.ToString, "Received", ViewState("SNenable"), ViewState("FromProcessID"), 91, ViewState("RecipientID"))



            For Each row As GridViewRow In GVReceived.Rows
                Dim SN As String
                Dim Failure As String
                Dim Comments As String
                '  Dim SelectIndex As Integer

                SN = (CType(CType(row.FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

                Failure = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString.Trim.ToUpper
                ' SelectIndex = CType(CType(row.FindControl("ddlFailure"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex


                Comments = (CType(CType(row.FindControl("txtComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim

                If Failure = "SELECT ONE" Then
                    Failure = FirststFailure
                End If

                If SN.Trim <> "" Then
                    FALabDB.InsertFailureAnalysisReceivedDetails(txtBatchID.Text.Trim, SN, Failure, Comments)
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




    Protected Sub btn_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn.Click
        If Not IsPostBack Then
            Response.Redirect("DataHome.aspx", False)
        End If
    End Sub

    Protected Sub GVReceived_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles GVReceived.RowCommand


        If e.CommandName = "Select" Then
            If IsPostBack Then
                Try
                    Dim id As Integer
                    id = Convert.ToInt32(e.CommandArgument)
                    Dim Sn As String
                    Sn = (CType(CType(GVReceived.Rows(id).FindControl("txtSN"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                    Dim RecvHis As System.Data.DataSet
                    RecvHis = FALabDB.dsRMAModuleRecvOrder(Sn)
                    GVSNReceive.DataSource = RecvHis.Tables(0)
                    GVSNReceive.DataBind()
                    Dim SNQAHistory As System.Data.DataSet

                    SNQAHistory = FALabDB.dsSnModuleWoHistory(Sn)
                    GVSNPassQA.DataSource = SNQAHistory.Tables(0)

                    GVSNPassQA.DataBind()
                Catch ex As Exception
                    Session("Exception") = ex
                    Response.Redirect("ErrorPage.aspx", False)
                End Try
            End If
        End If
    End Sub

   

 
  
End Class
