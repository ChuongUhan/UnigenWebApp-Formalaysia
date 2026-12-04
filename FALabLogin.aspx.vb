Imports System.Data
Partial Class FALabLogin
    Inherits System.Web.UI.Page
    Dim dsUser As New System.Data.DataSet
    Dim dsUserProcess As System.Data.DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

            Try

        
                Dim Input As String = Request.QueryString("ID")

                ViewState("Input") = Input


                btnSubmit.Visible = False

                ddlBoardFrom.Enabled = False
                ddlBoardFrom.Visible = False

                lblReceivedFrom.Visible = False
                RequiredFieldValidator1.Enabled = False

                Dim dsFrom As System.Data.DataSet
                dsFrom = FALabDB.dsFAReceivingFrom()

                ddlBoardFrom.DataSource = dsFrom.Tables("FAReceivingFrom")

                ddlBoardFrom.DataTextField = "ProcessName"
                ddlBoardFrom.DataValueField = "ProcessID"
                ddlBoardFrom.DataBind()
                ddlBoardFrom.SelectedIndex = 0
            Catch ex As Exception

            End Try
        End If
    End Sub

   
    Protected Sub btnlogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnlogin.Click
        If IsPostBack Then


            dsUser = UserLogin.SelectUser(txtUserID.Text.Trim)
            If dsUser.Tables(0).Rows.Count = 0 Then
                lblErr.Text = "Failed to login!"
                lblErr.ForeColor = Drawing.Color.Red
            Else
                lblErr.Text = "You got it!"
                lblErr.ForeColor = Drawing.Color.Green
                Session("UserID") = txtUserID.Text.Trim
                Session("User") = dsUser.Tables(0).Rows(0).Item(1).ToString.Trim
                Session("Level") = dsUser.Tables(0).Rows(0).Item(2)
                Session("Supervisor") = dsUser.Tables(0).Rows(0).Item(3)
                btnSubmit.Visible = True


                If ViewState("Input") = "FaDebug" Then
                    Response.Redirect("FailureAnaysisDetail.aspx", False)



                ElseIf ViewState("Input") = "DebugSBaord" Then
                    Response.Redirect("SerialBoardDebug.aspx?UserID=" & Session("UserID") & "&User=" & Session("User") & "&BatchID=" & "", False)


                ElseIf ViewState("Input") = "ReturnDebugSBaord" Then
                    Response.Redirect("CloseSerialBoardDebug.aspx?UserID=" & Session("UserID") & "&User=" & Session("User"), False)



                ElseIf ViewState("Input") = "Done" Then
                    Response.Redirect("DoneFA.aspx", False)
                Else
                    ddlBoardFrom.Enabled = True
                    ddlBoardFrom.Visible = True
                    lblReceivedFrom.Visible = True
                    RequiredFieldValidator1.Enabled = True
                End If



            End If
        End If

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
     
        If ViewState("Input") = "FaReceiving" Then
            Session("ReceiveFrom") = ddlBoardFrom.SelectedItem.Text
            Response.Redirect("FailureReceiving.aspx", False)
        ElseIf ViewState("Input") = "SFaReceiving" Then
            Session("ReceiveFrom") = ddlBoardFrom.SelectedItem.Text
            Response.Redirect("SerialBoardDebugReceived.aspx?UserID=" & Session("UserID") & "&User=" & Session("User"), False)


        End If
    End Sub

   
    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
