
Partial Class FATransferLogin
    Inherits System.Web.UI.Page

    Dim dsUser As New System.Data.DataSet
    Dim dsUserProcess As System.Data.DataSet



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ViewState("Type") = RadioButtonListTransactionType.SelectedValue
        If Not IsPostBack Then

            Try
                ' Dim Input As String = Request.QueryString("ID")
                ' MultiViewRepaire.ActiveViewIndex = 0


                '  ViewState("Type") = RadioButtonList1.SelectedValue

                ' ViewState("Input") = Input
                btnSubmit.Visible = False
                ddlFrom.Enabled = False
                ddlFrom.Visible = False
                ddlTo.Enabled = False
                ddlTo.Visible = False
                RequiredFieldValidator1.Enabled = True
                RequiredFieldValidator2.Enabled = False

                lblFromProcess.Visible = True
                lblToProcess.Visible = False



                ddlFrom.Enabled = True
                ddlFrom.Visible = True
                ddlTo.Enabled = False
                ddlTo.Visible = False



                Dim dsFrom As System.Data.DataSet
                dsFrom = FALabDB.dsFAReceivingFrom()

                ddlFrom.DataSource = dsFrom.Tables("FAReceivingFrom")

                ddlFrom.DataTextField = "ProcessName"
                ddlFrom.DataValueField = "ProcessID"
                ddlFrom.DataBind()
                ddlFrom.SelectedIndex = 0

                lblFromProcess.Visible = True
                lblToProcess.Visible = False


                RadioButtonList2.SelectedIndex = 1







                If ViewState("f") = 1 Then
                    Password2.Focus()
                Else

                    Password1.Focus()
                    ViewState("f") = 1
                End If

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try
        End If



    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        '   Response.Write(RadioButtonList1.SelectedValue)


        If ViewState("Type") = 1 Then 'receive
            ViewState("Process") = ddlFrom.SelectedItem.ToString
            ViewState("ProcessID") = ddlFrom.SelectedValue
        ElseIf ViewState("Type") = 2 Then 'return
            ViewState("Process") = ddlTo.SelectedItem.ToString
            ViewState("ProcessID") = ddlTo.SelectedValue
        End If




        If RadioButtonListTransactionType.SelectedValue = 1 Then

            If RadioButtonList2.SelectedValue = 0 Then ' no sn
                Response.Redirect("FailureReceiving.aspx?Sender=" & ViewState("sender") & "&Recipient=" & ViewState("recipient") & "&ProcessID=" & ViewState("ProcessID") & "&Process=" & ViewState("Process") & "&Type=" & ViewState("Type") & "&SN=" & RadioButtonList2.SelectedValue & "&RecipientID=" & ViewState("recipientID"), False)

                ' Response.Write(RadioButtonList2.SelectedValue)

            ElseIf RadioButtonList2.SelectedValue = 1 Then  ' with sn
                'Response.Write(RadioButtonList2.SelectedValue)
                Response.Redirect("SerialBoardDebugReceived.aspx?Sender=" & ViewState("sender") & "&Recipient=" & ViewState("recipient") & "&ProcessID=" & ViewState("ProcessID") & "&Process=" & ViewState("Process") & "&Type=" & ViewState("Type") & "&SN=" & RadioButtonList2.SelectedValue & "&RecipientID=" & ViewState("recipientID"), False)
            Else
                Response.Write(RadioButtonList2.SelectedValue)
            End If
        ElseIf RadioButtonListTransactionType.SelectedValue = 2 Then
            Response.Redirect("FATransactionReturn.aspx?Sender=" & ViewState("sender") & "&Recipient=" & ViewState("recipient") & "&ProcessID=" & ViewState("ProcessID") & "&Process=" & ViewState("Process") & "&Type=" & ViewState("Type") & "&SN=" & RadioButtonList2.SelectedValue & "&RecipientID=" & ViewState("recipientID"), False)

        End If

        ' Response.Write(ViewState("Type"))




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


    Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnlogin.Click

        Try

            If IsPostBack Then

                Dim msg As String = ""

                ' dsUser = UserLogin.SelectUser(txtSender.Text.Trim)

                dsUser = UserLogin.SelectUser(Password1.Value)
                If dsUser.Tables(0).Rows.Count = 0 Then
                    msg = "Invalide Sender!"
                    MessageBox("Invalide Sender!")
                    Exit Sub
                Else
                    ViewState("sender") = dsUser.Tables(0).Rows(0).Item(1).ToString.Trim
                    ViewState("senderID") = Password1.Value
                End If


                dsUser = UserLogin.SelectUser(Password2.Value)

                If dsUser.Tables(0).Rows.Count = 0 Then
                    msg = msg & "Invalide Recipient!"
                    MessageBox("Invalide Recipient!")
                    Exit Sub
                Else
                    ViewState("recipient") = dsUser.Tables(0).Rows(0).Item(1).ToString.Trim
                    ViewState("recipientID") = Password2.Value
                End If


                If msg = "" Then
                    btnSubmit.Visible = True
                    lblFromProcess.Enabled = True
                    lblToProcess.Enabled = True
                    btnSubmit.Visible = True

                End If
            End If



        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub


    Protected Sub RadioButtonList1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RadioButtonListTransactionType.SelectedIndexChanged

        If IsPostBack Then
            ViewState("Type") = RadioButtonListTransactionType.SelectedValue



            Dim dsFrom As System.Data.DataSet
            dsFrom = FALabDB.dsFAReceivingFrom()

            If RadioButtonListTransactionType.SelectedValue = 1 Then


                ddlFrom.Enabled = True
                ddlFrom.Visible = True
                ddlTo.Enabled = False
                ddlTo.Visible = False

                ddlFrom.DataSource = dsFrom.Tables("FAReceivingFrom")

                ddlFrom.DataTextField = "ProcessName"
                ddlFrom.DataValueField = "ProcessID"
                ddlFrom.DataBind()
                ddlFrom.SelectedIndex = 0

                lblFromProcess.Visible = True
                lblToProcess.Visible = False
                RequiredFieldValidator1.Enabled = True
                RequiredFieldValidator2.Enabled = False
            Else

                ddlTo.Enabled = True
                ddlTo.Visible = True


                ddlFrom.Enabled = False
                ddlFrom.Visible = False

                ddlTo.DataSource = dsFrom.Tables("FAReceivingFrom")

                ddlTo.DataTextField = "ProcessName"
                ddlTo.DataValueField = "ProcessID"
                ddlTo.DataBind()
                ddlTo.SelectedIndex = 0
                lblFromProcess.Visible = False
                lblToProcess.Visible = True
                RequiredFieldValidator1.Enabled = False
                RequiredFieldValidator2.Enabled = True
            End If
        End If

    End Sub

   
    Protected Sub ddlFrom_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFrom.SelectedIndexChanged

    End Sub
End Class
