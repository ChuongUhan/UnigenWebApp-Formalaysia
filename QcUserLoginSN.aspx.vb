
Partial Class QcUserLoginSN
    Inherits System.Web.UI.Page
    Dim dsUser As New System.Data.DataSet
    Dim dsUserProcess As System.Data.DataSet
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
                Session("User") = dsUser.Tables(0).Rows(0).Item(1)
                Session("Level") = dsUser.Tables(0).Rows(0).Item(2)
                Session("Supervisor") = dsUser.Tables(0).Rows(0).Item(3)

                lblWo.Visible = True
                txtSN.Visible = True
                btnSubmit.Visible = True
                lblErr2.Visible = True
            End If
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("ID")


            lblUsetype.Text = Input & " user login"
            ViewState("Input") = Input
            ViewState("KeyBoard") = 1
            lblWo.Visible = False
            txtSN.Visible = False
            btnSubmit.Visible = False
            lblErr2.Visible = False

        End If

    End Sub


    'Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
    '    Try
    '        Dim dsSN As System.Data.DataSet

    '        ' Response.Write(txtWo.Text)
    '        dsSN = QCData.GetPreSelectSN(txtSN.Text)

    '        If dsSN.Tables(0).Rows.Count = 0 Then

    '            lblErr2.Visible = True
    '            lblErr2.Text = "SN can not be found in system!"
    '            lblErr2.ForeColor = Drawing.Color.Red
    '        Else
    '            Session("WO") = txtSN.Text
    '            Session("Customer") = dsSN.Tables(0).Rows(0).Item("CustomerName")
    '            Session("Assy") = dsSN.Tables(0).Rows(0).Item("AssemblyNO")
    '            Session("KitQty") = dsSN.Tables(0).Rows(0).Item("KitQty")
    '            Session("SN") = txtSN.Text.trim
    '            If ViewState("Input") = "QC" Then

    '                Response.Redirect("QCSN.aspx", False)

    '            ElseIf ViewState("Input") = "QA" Then
    '                Response.Redirect("FQALog.aspx", False)

    '            End If

    '        End If

    '    Catch ex As Exception
    '        Throw ex
    '    End Try

    'End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
   ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        If Not IsPostBack Then
            Response.Redirect("DataHome.aspx", False)
        End If


    End Sub

    Protected Sub txtSN_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSN.TextChanged
        Try

            If ViewState("KeyBoard") = 1 Then


                Dim dsSN As System.Data.DataSet

                ' Response.Write(txtWo.Text)
                dsSN = QCData.GetPreSelectSN(txtSN.Text)

                If dsSN.Tables(0).Rows.Count = 0 Then

                    lblErr2.Visible = True
                    lblErr2.Text = "SN can not be found in system!"
                    lblErr2.ForeColor = Drawing.Color.Red
                    txtSN.Text = ""
                    txtSN.Focus()
                Else
                    Session("WO") = txtSN.Text
                    Session("Customer") = dsSN.Tables(0).Rows(0).Item("CustomerName")
                    Session("Assy") = dsSN.Tables(0).Rows(0).Item("AssemblyNO")
                    Session("KitQty") = dsSN.Tables(0).Rows(0).Item("KitQty")
                    Session("SN") = txtSN.Text.Trim
                    If ViewState("Input") = "QC" Then

                        Response.Redirect("QCSN.aspx", False)

                    ElseIf ViewState("Input") = "QA" Then
                        Response.Redirect("FQALog.aspx", False)

                    End If

                End If
            End If
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class
