
Partial Class Login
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

                If ViewState("Input") = "Receiving" Then
                    Response.Redirect("InComingInspection.aspx", False)

                ElseIf ViewState("Input") = "EditUser" Then
                    If Session("Level") = 5 Then
                        Response.Redirect("ADDNewUser.aspx", False)
                    Else
                        MessageBox("You are not an authorized user, ask admin for help!")
                    End If
                End If
            End If
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Dim Input As String = Request.QueryString("ID")

            If Input = "Receiving" Then
                lblUsertype.Text = "Receiving Inspection Login"
            Else
                lblUsertype.Text = "Edit user login"
            End If

            ViewState("Input") = Input

        End If

    End Sub


    Protected Sub Page_Error(ByVal sender As Object,
   ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub

    Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
        Response.Redirect("DataHome.aspx")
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


End Class
