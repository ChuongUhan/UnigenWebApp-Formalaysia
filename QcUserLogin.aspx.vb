
Partial Class WoDataEnter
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
                txtWo.Visible = True
                btnSubmit.Visible = True
                lblErr2.Visible = True


                If ViewState("Input") = "1st Article" Then
                    ddlSide.Enabled = False
                    ddlSide.Visible = False
                    lblPCBSide.Visible = False
                    RequiredFieldValidator1.Enabled = False

                End If


                If ViewState("Input") = "QC" Then
                    Dim Myarray As New SortedList
                    Myarray.Add(0, "Select One")
                    Myarray.Add(1, "T")
                    Myarray.Add(2, "B")
                    ddlSide.DataSource = Myarray
                    ddlSide.DataValueField = "Key"
                    ddlSide.DataTextField = "Value"
                    ddlSide.DataBind()



                    ddlSide.Enabled = True
                    ddlSide.Visible = True
                    lblPCBSide.Visible = True
                    RequiredFieldValidator1.Enabled = True





                ElseIf ViewState("Input") = "5DX" Then
                    Dim Myarray As New SortedList
                    Myarray.Add(0, "Select One")
                    Myarray.Add(1, "T&B")
                    ddlSide.DataSource = Myarray
                    ddlSide.DataValueField = "Key"
                    ddlSide.DataTextField = "Value"
                    ddlSide.DataBind()

                    ddlSide.Enabled = True
                    ddlSide.Visible = True
                    lblPCBSide.Visible = True
                    RequiredFieldValidator1.Enabled = True

                ElseIf ViewState("Input") = "PTH QC" Then
                    Dim Myarray As New SortedList
                    Myarray.Add(0, "Select One")
                    Myarray.Add(1, "T&B")
                    ddlSide.DataSource = Myarray
                    ddlSide.DataValueField = "Key"
                    ddlSide.DataTextField = "Value"
                    ddlSide.DataBind()

                    ddlSide.Enabled = True
                    ddlSide.Visible = True
                    lblPCBSide.Visible = True
                    RequiredFieldValidator1.Enabled = True


                ElseIf ViewState("Input") = "Re Inspection" Then
                    Dim Myarray As New SortedList

                    Myarray.Add(0, "Select One")
                    Myarray.Add(1, "T")
                    Myarray.Add(2, "B")
                    ddlSide.DataSource = Myarray
                    ddlSide.DataValueField = "Key"
                    ddlSide.DataTextField = "Value"
                    ddlSide.DataBind()



                    ddlSide.Enabled = True
                    ddlSide.Visible = True
                    lblPCBSide.Visible = True
                    RequiredFieldValidator1.Enabled = True


                ElseIf ViewState("Input") = "BoxBuild QC" Then

                    Dim Myarray As New SortedList
                    Myarray.Add(0, "Select One")
                    Myarray.Add(1, "T&B")
                    ddlSide.DataSource = Myarray
                    ddlSide.DataValueField = "Key"
                    ddlSide.DataTextField = "Value"
                    ddlSide.DataBind()

                    ddlSide.Enabled = True
                    ddlSide.Visible = True
                    lblPCBSide.Visible = True
                    RequiredFieldValidator1.Enabled = True


                End If








                End If
        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("ID")


            lblUsetype.Text = Input & " User Login"
            ViewState("Input") = Input


            lblWo.Visible = False
            txtWo.Visible = False
            btnSubmit.Visible = False
            lblErr2.Visible = False
            ddlSide.Enabled = False
            ddlSide.Visible = False
            lblPCBSide.Visible = False
            RequiredFieldValidator1.Enabled = False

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

                    If ViewState("Input") = "QC" Then
                        Session("PCBSide") = ddlSide.SelectedItem.Text
                        Response.Redirect("QC.aspx", False)
                    ElseIf ViewState("Input") = "QA" Then
                        Response.Redirect("FQALog.aspx", False)


                    ElseIf ViewState("Input") = "FQC" Then
                        Response.Redirect("FQClog.aspx", False)

                    ElseIf ViewState("Input") = "1st Article" Then
                        Response.Redirect("FirstArticle1.aspx", False)
                    ElseIf ViewState("Input") = "5DX" Then
                        Session("PCBSide") = ddlSide.SelectedItem.Text
                        Response.Redirect("5DX.aspx", False)
                    ElseIf ViewState("Input") = "Re Inspection" Then
                        Session("PCBSide") = ddlSide.SelectedItem.Text
                        Response.Redirect("ReInspection.aspx", False)

                    ElseIf ViewState("Input") = "PTH QC" Then
                        Session("PCBSide") = ddlSide.SelectedItem.Text
                        Response.Redirect("PTHQC.aspx", False)

                    ElseIf ViewState("Input") = "BoxBuild QC" Then
                        Session("PCBSide") = ddlSide.SelectedItem.Text
                        Response.Redirect("BoxBuildQC.aspx", False)

                    End If



                    '  Response.Write(ViewState("Input"))

                End If
            Catch ex As Exception
                Session("Exception") = ex.Message
                Response.Redirect("ErrorPage.aspx")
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

  
End Class
