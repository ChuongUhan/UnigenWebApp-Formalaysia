
Partial Class FATransactionReturn
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then


            lblErr.Text = ""
            ViewState("SNenable") = CType(Request.QueryString("SN"), Boolean)


            ViewState("ProcessID") = Request.QueryString("ProcessID")

            ViewState("Process") = Request.QueryString("Process")

            'ViewState("ToProcessID") = Request.QueryString("ProcessID")
            'ViewState("ToProcess") = Request.QueryString("Process")

            lblTransferLog.Text = " TRANSFER TO " & ViewState("Process")

            ViewState("sender") = Request.QueryString("Sender").Trim
            ViewState("recipient") = Request.QueryString("recipient").Trim

            ViewState("RecipientID") = Request.QueryString("RecipientID").Trim

            lblSender.Text = ViewState("sender")
            lblRecipient.Text = ViewState("recipient")
            '  ViewState("BatchID") = Request.QueryString("BatchID").Trim
            ' lblUser.Text = ViewState("User")



            lblTo.Text = ViewState("Process")


            '' txtDate.Text = Date.Today.ToShortDateString
            lblDate.Text = Date.Today.ToShortDateString
            txtWo.Text = ""
            'lblFrom.Text = ViewState("FromProcess")
            'lblUser.Text = Session("User")
            '  lblSupervisor.Text = Session("Supervisor")
            txtBatchID.Text = ""
            '  ViewState("UserID") = Session("UserID")

            Dim dsShift As System.Data.DataSet
            dsShift = UserLogin.SelectShift
            ddlShift.DataSource = dsShift.Tables("Shift")
            ddlShift.DataValueField = "ID"
            ddlShift.DataTextField = "Shift"
            ddlShift.DataBind()



        End If


    End Sub


    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then

            Try
                
                lblErr.Text = ""





                '' validate check  batchID and wo matched , check baleance matched
                Dim msg As String
                msg = FALabDB.ValidationRepairReturn(txtWo.Text.Trim, txtBatchID.Text.Trim, ViewState("ProcessID"))
                lblErr.Text = ""
                If IsNumeric(msg) Then

                    If Integer.Parse(txtReturnQty.Text.Trim) - Integer.Parse(msg.Trim) > 0 Then
                        lblErr.Text = "Return Qty can't be greater than balance Qty of " & msg & "."
                        Exit Sub
                    Else
                        '  FALabDB.InsertRepairReturnInfo(txtWo.Text.Trim, txtAssy.Text.Trim, txtBatchID.Text.Trim, txtReturnQty.Text.Trim, txtComments.Text.Trim, ViewState("recipient"), ViewState("sender"), "Repair Center", lblTo.Text.Trim, ddlShift.SelectedItem.ToString, "Return", ViewState("SNenable"))
                        FALabDB.InsertRepairReturnInfo(txtWo.Text.Trim, txtAssy.Text.Trim, txtBatchID.Text.Trim, txtReturnQty.Text.Trim, txtComments.Text.Trim, ViewState("recipient"), ViewState("sender"), "Repair Center", lblTo.Text.Trim, ddlShift.SelectedItem.ToString, "Return", ViewState("SNenable"), 91, ViewState("ProcessID"))

                    End If
                Else
                    lblErr.Text = msg
                    Exit Sub
                End If

                Response.Redirect("FATransferLogin.aspx", False)


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If

    End Sub

End Class
