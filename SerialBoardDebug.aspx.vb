Imports System.Data
Partial Class SerialBoardDebug
    Inherits System.Web.UI.Page
    Protected Sub Page_Error(ByVal sender As Object, _
        ByVal e As System.EventArgs) Handles Me.Error
        Dim ex As Exception
        ex = Server.GetLastError
        Session("Exception") = ex
        Response.Redirect("ErrorPage.aspx")
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ViewState("UserID") = Request.QueryString("UserID").Trim
        ViewState("User") = Request.QueryString("User").Trim
        ViewState("BatchID") = Request.QueryString("BatchID").Trim
        lblUser.Text = ViewState("User")


        If Not IsPostBack Then




       

            Try
                Dim dsTemplate As DataSet
                dsTemplate = FALabDB.dsSerializedBoardDebugDetailTemplate
                GVDefect.DataSource = dsTemplate.Tables(0)
                GVDefect.DataBind()


                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()

                txtBatchID.Text = ViewState("BatchID")



                Dim dsTester As System.Data.DataSet
                dsTester = TestingBD.GetTesters
                ddlTester.DataSource = dsTester.Tables(0)
                ddlTester.DataValueField = "TesterID"
                ddlTester.DataTextField = "TesterName"
                ddlTester.DataBind()


            Catch ex As Exception
                MessageBox(ex.Message)
            End Try

        End If

        If IsPostBack Then
            Try

                If txtBatchID.Text.Trim <> "" Then
                    ViewState("BatchID") = txtBatchID.Text
                End If


                If txtSN.Text.Trim <> "" Then
                    ViewState("SN") = txtSN.Text
                End If

                lnkBatchID.Text = ViewState("BatchID")
                lblSN.Text = ViewState("SN")





                If lnkBatchID.Text.Trim <> "" And lblSN.Text.Trim <> "" Then


                    Dim mdsFailureModuleInfo As DataSet = FALabDB.dsFailureModuleInfo(lblSN.Text.Trim, lnkBatchID.Text.Trim)

                    If mdsFailureModuleInfo.Tables(0).Rows.Count = 0 Then
                        MessageBox("Can not find SN info with given BatchID!")
                        ViewState("BatchID") = ""
                        ViewState("SN") = ""
                        lnkBatchID.Text = ""
                        lblSN.Text = ""
                    Else
                        lblWO.Text = mdsFailureModuleInfo.Tables(0).Rows(0)("WO")
                        lblAssyNO.Text = mdsFailureModuleInfo.Tables(0).Rows(0)("ASSYNO")
                        lblFailure.Text = mdsFailureModuleInfo.Tables(0).Rows(0)("FailureDescription")
                        lblReceivedFrom.Text = mdsFailureModuleInfo.Tables(0).Rows(0)("ReceivedFrom")
                        '  btnSubmit.Visible = True
                    End If
                End If

                txtSN.Text = ""


            Catch ex As Exception
                MessageBox(ex.Message)
            End Try


        End If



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

    Protected Sub lnkBatch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkBatchID.Click
        If lnkBatchID.Text <> "" Then
         
            Response.Redirect("SerialBoardDebugBatchInfos.aspx?BatchID=" & txtBatchID.Text.Trim, False)

        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click


        If lnkBatchID.Text.Trim = "" Then
            txtBatchID.Focus()
            MessageBox("Missing BatchID!")
            Exit Sub
        End If


        If lblSN.Text.Trim = "" Then
            txtSN.Focus()
            MessageBox("Missing Serial Number!")
            Exit Sub
        End If

     

        For Each row As GridViewRow In GVDefect.Rows
            Dim Loc As String
            Dim Defect As String
            Dim SelectIndex As Integer
            Loc = (CType(CType(row.FindControl("txtLoc"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            Defect = CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
            SelectIndex = CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
            '  Action = (CType(CType(row.FindControl("txtAction"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            '  DateCode = (CType(CType(row.FindControl("txtDateCode"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            '   ComponentID = (CType(CType(row.FindControl("txtComponentID"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            '  Comments = (CType(CType(row.FindControl("txtComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            If Loc.Trim <> "" And SelectIndex = 0 Then
                MessageBox("Missig Defect Description!")
                CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).Focus()
                Exit Sub
            End If

        Next



        For Each row As GridViewRow In GVDefect.Rows
            Dim Loc As String
            Dim Defect As String
            Dim Action As String
            Dim SelectIndex As Integer
            Dim DateCode As String
            Dim ComponentID As String
            Dim Comments As String
            Loc = (CType(CType(row.FindControl("txtLoc"), Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            Defect = CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedItem.ToString
            SelectIndex = CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedIndex
            Action = (CType(CType(row.FindControl("txtAction"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            DateCode = (CType(CType(row.FindControl("txtDateCode"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            ComponentID = (CType(CType(row.FindControl("txtComponentID"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            Comments = (CType(CType(row.FindControl("txtComments"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
            If Loc.Trim <> "" Then
                FALabDB.InsertFailureModuleDebugDetail(lblWO.Text.Trim, lblSN.Text, lnkBatchID.Text.Trim, Defect, Loc.Trim.ToUpper, Comments, ViewState("UserID"), RBLstTB.SelectedValue, Action, DateCode, ComponentID, ddlShift.SelectedItem.ToString, ddlTester.SelectedValue)
            End If
        Next
        Response.Redirect("SerialBoardDebug.aspx?UserID=" & Session("UserID") & "&User=" & Session("User") & "&BatchID=" & txtBatchID.Text, False)

    End Sub

   

    Protected Sub LnkB_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LnkB.Click

        Response.Redirect("SerialBoardDebugHistory.aspx?SN=" & lblSN.Text.Trim, False)
    End Sub

    'Protected Sub btnHome_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnHome.Click
    '    Response.Redirect("DataHome.aspx", False)
    'End Sub
End Class
