
Partial Class Testinglogin
    Inherits System.Web.UI.Page

    Dim dsUser As New System.Data.DataSet
    Dim dsUserProcess As System.Data.DataSet
    Dim dsTestType As New System.Data.DataSet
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
                txtWo.Visible = True
                btnSubmit.Visible = True
                lblErr2.Visible = True



                txtUserID.Visible = False
                lblErr.Visible = False
                btnlogin.Visible = False
                lblUser.Visible = False



                If ViewState("Input") = "Testing User" Then
                    ddlBoardFrom.Enabled = False
                    ddlBoardFrom.Visible = False
                    lblReceivedFrom.Visible = False
                    RequiredFieldValidator1.Enabled = False

                End If

                If ViewState("Input") = "Testing User" Then
                    ddlBoardFrom.Enabled = True
                    ddlBoardFrom.Visible = True
                    lblReceivedFrom.Visible = True
                    RequiredFieldValidator1.Enabled = True

                End If



                lblTestType.Visible = True
                ddlTestType.Visible = True
                ddlTestType.Enabled = True




                dsTestType = TestingBD.GetTestingType1()
                ddlTestType.DataSource = dsTestType.Tables(0)
                ddlTestType.DataValueField = "ProcessID"
                ddlTestType.DataTextField = "TestType"
                ddlTestType.DataBind()







            End If
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("ID")


            lblUsetype.Text = Input & " login"
            ViewState("Input") = Input

            lblWo.Visible = False
            txtWo.Visible = False
            btnSubmit.Visible = False
            lblErr2.Visible = False


            ddlBoardFrom.Enabled = False
            ddlBoardFrom.Visible = False


            lblTestType.Visible = False
            ddlTestType.Visible = False
            ddlTestType.Enabled = False

            lblReceivedFrom.Visible = False
            RequiredFieldValidator1.Enabled = False


            txtSubBatchID.Enabled = False
            lblSubBatchID.Enabled = False
            lblSubBatchID.Visible = False
            txtSubBatchID.Visible = False
            RequiredFieldValidator2.Enabled = False

        


        End If

    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        If IsPostBack Then



            Try
                Dim dsAssyCust As System.Data.DataSet

                '  Response.Write(txtWo.Text)
                dsAssyCust = QCData.SelectAssyCustByWo(txtWo.Text.Trim)

                If dsAssyCust.Tables(0).Rows.Count = 0 Then

                    lblErr2.Visible = True
                    lblErr2.Text = "Order can not be found in system!"
                    lblErr2.ForeColor = Drawing.Color.Red
                Else
                    Session("WO") = txtWo.Text.Trim
                    Session("Customer") = dsAssyCust.Tables(0).Rows(0).Item("CustomerName")
                    Session("Assy") = dsAssyCust.Tables(0).Rows(0).Item("AssemblyNO")
                    Session("KitQty") = dsAssyCust.Tables(0).Rows(0).Item("KitQty")
                    Session("TestType") = ddlTestType.SelectedItem.Text
                    Session("TestTypeID") = ddlTestType.SelectedValue
                    Session("ProcessID") = ddlTestType.SelectedValue
                    ' Response.Write(Session("TestType"))

                    Dim strdir As String = ddlBoardFrom.SelectedItem.ToString
                    If txtSubBatchID.Enabled = True Then
                        '   Response.Write(txtSubBatchID.Enabled)
                        Session("SubBatchID") = txtSubBatchID.Text
                    Else
                        Session("SubBatchID") = ""
                    End If

                    If ViewState("Input") = "Testing User" Then
                        Response.Redirect("FirstTest.aspx?ID=" & strdir, False)
                    End If

                    End If

            Catch ex As Exception
                Throw ex
            End Try
        End If
    End Sub

    Protected Sub Page_Error(ByVal sender As Object, _
   ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
    End Sub

    Protected Sub ddlBoardFrom_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlBoardFrom.SelectedIndexChanged
        ' Response.Write(ddlBoardFrom.SelectedItem.ToString)
        ' Response.Write(ddlBoardFrom.SelectedValue)


        If ddlBoardFrom.SelectedValue > 1 Then

            txtSubBatchID.Enabled = True
            lblSubBatchID.Enabled = True
            lblSubBatchID.Visible = True
            txtSubBatchID.Visible = True
            RequiredFieldValidator2.Enabled = True
        Else
            txtSubBatchID.Text = ""
            txtSubBatchID.Enabled = False
            lblSubBatchID.Enabled = False
            lblSubBatchID.Visible = False
            txtSubBatchID.Visible = False
            RequiredFieldValidator2.Enabled = False
        End If



    End Sub

    Protected Sub ddlTestType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTestType.SelectedIndexChanged

    End Sub
End Class
