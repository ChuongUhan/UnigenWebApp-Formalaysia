
Partial Class FailureReceiving
    Inherits System.Web.UI.Page

  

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

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then



            ViewState("SNenable") = CType(Request.QueryString("SN"), Boolean)


            ViewState("FromProcessID") = Request.QueryString("ProcessID")

            ViewState("FromProcess") = Request.QueryString("Process")

            'ViewState("ToProcessID") = Request.QueryString("ProcessID")
            'ViewState("ToProcess") = Request.QueryString("Process")

            lblTransferLog.Text = "RECEIVED FROM " & ViewState("FromProcess")

            ViewState("sender") = Request.QueryString("Sender").Trim
            ViewState("recipient") = Request.QueryString("recipient").Trim

            ViewState("RecipientID") = Request.QueryString("RecipientID").Trim




            lblSender.Text = ViewState("sender")
            lblRecipient.Text = ViewState("recipient")
            '  ViewState("BatchID") = Request.QueryString("BatchID").Trim
            ' lblUser.Text = ViewState("User")



            lblFrom.Text = ViewState("FromProcess")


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
                If txtReceivingQty.Text = "" Then
                    lblErr.Text = "Please provide Qty info before submit!"
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    lblErr.Text = ""
                End If
                If txtBatchID.Text = "" Then
                    lblErr.Text = "Please get a BatchID before submit!"
                    txtBatchID.ForeColor = Drawing.Color.Red
                    Exit Sub
                Else
                    FALabDB.InsertRMAreceivingInfo3(txtWo.Text.Trim, txtAssy.Text.Trim, txtBatchID.Text.Trim, txtReceivingQty.Text.Trim, txtComments.Text.Trim, ViewState("recipient"), ViewState("sender"), lblFrom.Text.Trim, "Repair Center", ddlShift.SelectedItem.ToString, "Received", ViewState("SNenable"), ViewState("FromProcessID"), 91, ViewState("RecipientID"))
                End If
                Response.Redirect("FATransferLogin.aspx", False)


            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If
    End Sub
End Class
