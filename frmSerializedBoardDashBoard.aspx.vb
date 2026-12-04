Imports System.data
Partial Class frmSerializedBoardDashBoard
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
                lblErr.Text = ""
                ViewState("UserID") = txtUserID.Text.Trim
                ViewState("User") = dsUser.Tables(0).Rows(0).Item(1)
                '  Session("Level") = dsUser.Tables(0).Rows(0).Item(2)
                '  Session("Supervisor") = dsUser.Tables(0).Rows(0).Item(3)
                MultiView1.ActiveViewIndex += 1

            End If
        End If

    End Sub

    Protected Sub NextClick(ByVal sender As Object, ByVal e As System.EventArgs)
        MultiView1.ActiveViewIndex += 1
    End Sub
    Protected Sub PreviousClick(ByVal sender As Object, ByVal e As System.EventArgs)
        MultiView1.ActiveViewIndex -= 1
    End Sub


    Protected Sub Page_Error(ByVal sender As Object, _
   ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx", False)
    End Sub

    'Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
    '    Response.Redirect("DataHome.aspx", False)
    'End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            MultiView1.ActiveViewIndex = 0
        End If

    End Sub

    Protected Sub btnNext1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext1.Click
        Try

            Dim ds As DataSet
            ds = WOWIP.dsCheckPointWORoute(txtWO.Text)
            ddlProcess.DataSource = ds.Tables(0)
            ddlProcess.DataTextField = "ProcessName"
            ddlProcess.DataValueField = "ProcessID"
            ddlProcess.DataBind()
            MultiView1.ActiveViewIndex += 1

        Catch ex As Exception

        End Try
    End Sub

  
   
  
    Protected Sub btnGO_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGO.Click

        Dim ProcessClaseID As Integer = BoardSNBarcode.GetdsProcessClassID(ddlProcess.SelectedValue)

        If ProcessClaseID = 13 Then
            Response.Redirect("frmUpdateSnTestingStatus.aspx?user=" & ViewState("User") & "&ProcessID=" & ddlProcess.SelectedValue & "&ProcessName=" & ddlProcess.SelectedItem.ToString & "&ProcessClassID=" & ProcessClaseID & "&WO=" & txtWO.Text, False)
        ElseIf ProcessClaseID <> 13 Then
            Response.Redirect("frmUpdateSnStatusNoDetails.aspx?user=" & ViewState("User") & "&ProcessID=" & ddlProcess.SelectedValue & "&ProcessName=" & ddlProcess.SelectedItem.ToString & "&ProcessClassID=" & ProcessClaseID & "&WO=" & txtWO.Text, False)
        End If







        'Select Case ddlProcess.SelectedValue
        '    Case "QC"
        '        Response.Redirect("frmQCScanSn.aspx?user=" & ViewState("User"), False)
        '    Case "QA"
        '        Response.Redirect("frmQAScanSn.aspx?user=" & ViewState("User"), False)
        '    Case "Tests"
        '        Response.Redirect("frmFunctionTestScanSn.aspx?user=" & ViewState("User"), False)
        '    Case "2nd OP QC"
        '        Response.Redirect("frm2ndOpQcScanSN.aspx?user=" & ViewState("User"), False)
        '    Case Else

        '        lblErr.Text = "Please select a process!"
        '        lblErr.ForeColor = Drawing.Color.Red
        'End Select



    End Sub


    Protected Sub ImageButton1_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles ImageButton1.Click
        Response.Redirect("DataHome.aspx", False)
    End Sub
End Class
