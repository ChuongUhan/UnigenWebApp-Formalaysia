Imports System.Data
Partial Class frmUpdateSnTestingStatus
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not IsPostBack Then
            Try


                Dim user As String = Request.QueryString("user")
                Dim ProcessID As String = Request.QueryString("ProcessID")
                Dim ProcessClassID As String = Request.QueryString("ProcessClassID")
                Dim ProcessName As String = Request.QueryString("ProcessName")
                Dim WO As String = Request.QueryString("WO").Trim.ToUpper
                ViewState("user") = user
                ViewState("ProcessClassID") = ProcessClassID
                ViewState("WO") = WO
                ViewState("ProcessName") = ProcessName
                ViewState("ProcessID") = ProcessID

                lblUser.Text = user
                Literal1.Text = "UPDATE SN STATUS"
                LblProcessName.Text = ViewState("ProcessName")
                lblWO.Text = ViewState("WO")

                If Not IsNothing(Cache("Station")) Then

                    txtStation.Text = Cache("Station").ToString
                End If



                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()



                If ViewState("ProcessClassID") <> 0 Then
                    Dim Mydata As DataSet
                    Mydata = QCData.GetQCDetail
                    GvDefecDetail.DataSource = Mydata.Tables("EmptQCDetail")
                    GvDefecDetail.DataBind()
                    Session("QcDataSet") = Mydata
                End If


                'Dim dsLine As System.Data.DataSet
                'dsLine = TestingBD.GetTestingType1()
                'ddlLine.DataSource = dsLine.Tables("TestingType")
                'ddlLine.DataValueField = "ProcessID"
                'ddlLine.DataTextField = "TestType"
                'ddlLine.DataBind()

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try


        End If



        If IsPostBack Then
            lblQty.Text = ""

            lblAssy.Text = ""
            lblDescription.Text = ""
            lblErr.Text = ""
            lblSN.Text = txtSN.Text
            txtSN.Focus()
            Dim dsSNAssyInfo As DataSet
            dsSNAssyInfo = BoardSNBarcode.GetdsAssyWoBySN(lblSN.Text)

            If dsSNAssyInfo.Tables(0).Rows.Count > 0 Then
                If dsSNAssyInfo.Tables(0).Rows(0)("WO").ToString.Trim.ToUpper <> ViewState("WO").ToString.Trim.ToUpper Then
                    lblErr.Text = "Invalide Serial Number For Current WO!"
                Else

                    '  lblWO.Text = dsSNAssyInfo.Tables(0).Rows(0)("WO")
                    lblAssy.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssemblyNO")
                    lblDescription.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssyDescription")
                    lblQty.Text = dsSNAssyInfo.Tables(0).Rows(0)("KitQty")
                End If

            Else
                lblErr.Text = "Invalide Serial Number!"
                txtSN.Text = ""
                txtSN.Focus()
                lblErr.ForeColor = Drawing.Color.Red
            End If



            Dim dsboardStatus As DataSet
            dsboardStatus = BoardSNBarcode.GetdsSNBoardStatusInAllProcess(txtSN.Text.Trim)
            If dsboardStatus.Tables(0).Rows.Count > 0 Then
                GV.Visible = True
                GV.DataSource = dsboardStatus.Tables(0)
                GV.DataBind()
            Else
                GV.Visible = False
            End If
            txtSN.Focus()
        End If


    End Sub

    Protected Sub GvDefecDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GvDefecDetail.RowDataBound



        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim dsDefect As DataSet = TestingBD.GetdsFailureMode

            Dim ddlDefect As New System.Web.UI.WebControls.DropDownList
            ddlDefect = CType(e.Row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList)

            ddlDefect.DataSource = dsDefect.Tables(0)
            ddlDefect.DataTextField = "FailureMode"
            ddlDefect.DataValueField = "FailureID"
            ddlDefect.DataBind()


        End If
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("frmSerializedBoardDashBoard.aspx", False)
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Try

            Dim rowcnt As Integer = 1
            Dim TBrowcnt As Integer = 0

            If txtSN.Text.Trim = "" Then
                lblErr.Text = "Missing Board SN!"
                txtSN.Focus()
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            For Each row As GridViewRow In GvDefecDetail.Rows
                ' Dim Side As String
                Dim Location As String

                Dim FailuerID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                FailuerID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                ' Side = CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim

                If Location.Trim <> "" Then
                    TBrowcnt += 1
                End If

                If Location <> "" And FailuerID = 0 Then
                    lblErr.Text = "Please Select Failure Mode for Item: " & Location
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If

                'If Location <> "" And FailuerID <> 0 And Side = "" Then
                '    lblErr.Text = "Please select PCB side at row of " & rowcnt
                '    lblErr.ForeColor = Drawing.Color.Red
                '    Exit Sub
                'End If

                If Not InStr(Location, " ") = 0 Then
                    lblErr.Text = "No space between characters at row of " & rowcnt
                    lblErr.ForeColor = Drawing.Color.Red
                    Exit Sub
                End If
                rowcnt += 1
            Next
            ViewState("Status") = RBStatus.SelectedValue


            If ViewState("Status") = "F" And TBrowcnt = 0 Then
                lblErr.Text = "Insufficient Failure Mode Info !"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("Status") = "P" And TBrowcnt > 1 Then
                lblErr.Text = "Failure info do not required for pass board!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            'If ViewState("Status") = "N/A" And TBrowcnt > 1 Then
            '    lblErr.Text = "Inconsistent Failure Info"
            '    lblErr.ForeColor = Drawing.Color.Red
            '    Exit Sub
            'End If



            Dim message As String = ""


            message = BoardSNBarcode.InsertBoardPassFailStatus2(txtSN.Text.Trim, ViewState("ProcessID"), ViewState("Status"), "N/A", 0, 0, ViewState("user"), "", 0, "", txtStation.Text.Trim.ToUpper, ddlShift.SelectedItem.Text)
            If message.Trim.ToUpper <> "OK" Then
                lblErr.Text = message
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If
            For Each row As GridViewRow In GvDefecDetail.Rows
                ' Dim Side As String
                Dim Location As String
                Dim Comments As String
                Dim FailuerID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                FailuerID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                ' Side = "TB" ' CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If Location.Trim <> "" Then
                    BoardSNBarcode.InsertBoardPassFailStatus(txtSN.Text.Trim, ViewState("ProcessID"), "F", "N/A", 0, 0, ViewState("user"), Location.ToUpper, FailuerID, Comments, txtStation.Text.Trim.ToUpper, ddlShift.SelectedItem.Text)
                End If
            Next

            Response.Redirect("frmUpdateSnTestingStatus.aspx?user=" & ViewState("user") & "&ProcessID=" & ViewState("ProcessID") & "&ProcessName=" & ViewState("ProcessName") & "&ProcessClassID=" & ViewState("ProcessClassID") & "&WO=" & ViewState("WO"), False)



        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try
    End Sub
End Class
