
Partial Class SubRouteTransferlogin
    Inherits System.Web.UI.Page

    Dim dsUser As New System.Data.DataSet
    Dim dsUserProcess As System.Data.DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Try
                ' Dim Input As String = Request.QueryString("ID")
                ' ViewState("Input") = Input
                btnSubmit.Visible = False
                ddlFrom.Enabled = False
                ddlFrom.Visible = False
                ddlTo.Enabled = False
                ddlTo.Visible = False
                RequiredFieldValidator1.Enabled = False
                RequiredFieldValidator2.Enabled = False
                lblFromProcess.Enabled = False

                lblToProcess.Enabled = False


                Dim dsFrom As System.Data.DataSet
                dsFrom = FALabDB.dsFAReceivingFrom()

                ddlFrom.DataSource = dsFrom.Tables("FAReceivingFrom")

                ddlFrom.DataTextField = "ProcessName"
                ddlFrom.DataValueField = "ProcessID"
                ddlFrom.DataBind()
                ddlFrom.SelectedIndex = 0


                ddlTo.DataSource = dsFrom.Tables("FAReceivingFrom")

                ddlTo.DataTextField = "ProcessName"
                ddlTo.DataValueField = "ProcessID"
                ddlTo.DataBind()
                ddlTo.SelectedIndex = 0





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

        Response.Redirect("SubRouteTransfer.aspx?Sender=" & ViewState("sender") & "&Recipient=" & ViewState("recipient") & "&FromProcessID=" & ViewState("FromProcessID") & "&FromProcess=" & ViewState("FromProcess") & "&ToProcessID=" & ViewState("ToProcessID") & "&ToProcess=" & ViewState("ToProcess"), False)
        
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
                End If

                ''  dsUser = UserLogin.SelectUser(txtRecipient.Text.Trim)

                dsUser = UserLogin.SelectUser(Password2.Value)

                If dsUser.Tables(0).Rows.Count = 0 Then
                    msg = msg & "Invalide Recipient!"
                    MessageBox("Invalide Recipient!")
                    Exit Sub
                Else
                    ViewState("recipient") = dsUser.Tables(0).Rows(0).Item(1).ToString.Trim
                End If

                If msg = "" Then
                    btnSubmit.Visible = True
                    lblFromProcess.Enabled = True

                    lblToProcess.Enabled = True


                    btnSubmit.Visible = True
                    ddlFrom.Enabled = True
                    ddlFrom.Visible = True
                    ddlTo.Enabled = True
                    ddlTo.Visible = True
                    RequiredFieldValidator1.Enabled = True
                    RequiredFieldValidator2.Enabled = True




                Else

                    btnSubmit.Visible = False
                    ddlFrom.Enabled = False
                    ddlFrom.Visible = False
                    ddlTo.Enabled = False
                    ddlTo.Visible = False
                    RequiredFieldValidator1.Enabled = False
                    RequiredFieldValidator2.Enabled = False
                    lblFromProcess.Enabled = False

                    lblToProcess.Enabled = False


                End If
            End If



        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub

    Protected Sub ddlFrom_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlFrom.SelectedIndexChanged
        ViewState("FromProcess") = ddlFrom.SelectedItem.ToString
        ViewState("FromProcessID") = ddlFrom.SelectedValue

    End Sub

    Protected Sub ddlTo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTo.SelectedIndexChanged
        ViewState("ToProcess") = ddlTo.SelectedItem.ToString
        ViewState("ToProcessID") = ddlTo.SelectedValue

    End Sub

  
    
  
End Class
