Imports System.Data
Partial Class frmFunctionTestScanSn
    Inherits System.Web.UI.Page

 


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim Input As String = Request.QueryString("user")
        ViewState("user") = Input
        lblUser.Text = ViewState("user")
        txtSN.Focus()
        If IsPostBack Then
            lblQty.Text = ""
            lblWO.Text = ""
            lblAssy.Text = ""
            lblDescription.Text = ""
            lblErr.Text = ""
            lblSN.Text = txtSN.Text
            txtSN.Focus()
            Dim dsSNAssyInfo As DataSet
            dsSNAssyInfo = BoardSNBarcode.GetdsAssyWoBySN(lblSN.Text)
            If dsSNAssyInfo.Tables(0).Rows.Count > 0 Then
                lblWO.Text = dsSNAssyInfo.Tables(0).Rows(0)("WO")
                lblAssy.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssemblyNO")
                lblDescription.Text = dsSNAssyInfo.Tables(0).Rows(0)("AssyDescription")
                lblQty.Text = dsSNAssyInfo.Tables(0).Rows(0)("KitQty")
            Else
                lblErr.Text = "Invalide Serial number!"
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



        If Not IsPostBack Then
            Try


                Select Case RBLstTB.SelectedValue
                    Case "P"
                        ViewState("TB") = "P"
                    Case "F"
                        ViewState("TB") = "F"

                    Case "N/A"
                        ViewState("TB") = "N/A"
                    Case Else
                        ViewState("TB") = "N/A"
                End Select

                Dim dsShift As System.Data.DataSet
                dsShift = UserLogin.SelectShift
                ddlShift.DataSource = dsShift.Tables("Shift")
                ddlShift.DataValueField = "ID"
                ddlShift.DataTextField = "Shift"
                ddlShift.DataBind()


                Dim Mydata As DataSet
                Mydata = QCData.GetQCDetail
                GvDefecDetail.DataSource = mydata.Tables("EmptQCDetail")
                GvDefecDetail.DataBind()
                Session("QcDataSet") = mydata

                Dim dsLine As System.Data.DataSet
                dsLine = TestingBD.GetTestingType1()
                ddlLine.DataSource = dsLine.Tables("TestingType")
                DDlLine.DataValueField = "ProcessID"
                ddlLine.DataTextField = "TestType"
                ddlLine.DataBind()

            Catch ex As Exception
                Session("Exception") = ex
                Response.Redirect("ErrorPage.aspx", False)
            End Try

        End If
    End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click


        Try

            Dim rowcnt As Integer = 1
            Dim TBrowcnt As Integer = 1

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


            If ViewState("TB") = "F" And TBrowcnt = 1 Then
                lblErr.Text = "Insufficient Failure Mode Info !"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If

            If ViewState("TB") = "P" And TBrowcnt > 1 Then
                lblErr.Text = "Inconsistant Failure info!"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If


            If ViewState("TB") = "N/A" And TBrowcnt > 1 Then
                lblErr.Text = "Inconsistent Failure Info"
                lblErr.ForeColor = Drawing.Color.Red
                Exit Sub
            End If



            Dim message As String = ""


            message = BoardSNBarcode.InsertBoardPassFailStatus1(txtSN.Text.Trim, DDlLine.SelectedValue, ViewState("TB"), "TB", 0, 0, ViewState("user"), "", 0, "", DDlLine.SelectedItem.ToString, ddlShift.SelectedItem.Text)
            If message.Trim.ToUpper <> "OK" Then
                lblErr.Text = message

                Exit Sub
            End If
            For Each row As GridViewRow In GvDefecDetail.Rows
                Dim Side As String
                Dim Location As String
                Dim Comments As String
                Dim FailuerID As Integer
                Location = (CType(CType(row.FindControl("TextBox9"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                FailuerID = CType(CType(CType(row.FindControl("ddlDefect"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString, Integer)
                Side = "TB" ' CType(CType(row.FindControl("DropDownList1"), System.Web.UI.WebControls.DropDownList), System.Web.UI.WebControls.DropDownList).SelectedValue.ToString.Trim
                Comments = (CType(CType(row.FindControl("TextBox11"), System.Web.UI.WebControls.TextBox), System.Web.UI.WebControls.TextBox).Text).ToString.Trim
                If Location.Trim <> "" Then
                    BoardSNBarcode.InsertBoardPassFailStatus(txtSN.Text.Trim, DDlLine.SelectedValue, "F", Side, 0, 0, ViewState("user"), Location.ToUpper, FailuerID, Comments, DDlLine.SelectedItem.ToString, ddlShift.SelectedItem.Text)
                End If
            Next
            Response.Redirect("Success.aspx?ID=" & ViewState("user") & "^" & "frmFunctionTestScanSn.aspx", False)
        Catch ex As Exception
            Session("Exception") = ex
            Response.Redirect("ErrorPage.aspx", False)
        End Try

    End Sub

    Protected Sub LnkB_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles LnkB.Click
        Response.Redirect("ShowSNBoardDefect.aspx?ID=" & txtSN.Text.Trim, False)
    End Sub

    Protected Sub RBLstTB_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles RBLstTB.SelectedIndexChanged
        If IsPostBack Then


            Select Case RBLstTB.SelectedValue
                Case "P"
                    ViewState("TB") = "P"
                Case "F"
                    ViewState("TB") = "F"

                Case "N/A"
                    ViewState("TB") = "N/A"
                Case Else
                    ViewState("TB") = "N/A"
            End Select

        End If
    End Sub

    Protected Sub DDlLine_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles DDlLine.SelectedIndexChanged
        ' ViewState("ProcessID") = DDlLine.SelectedValue
    End Sub

    Protected Sub Btnback_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Btnback.Click
        Response.Redirect("frmSerializedBoardDashBoard.aspx", False)
    End Sub

    Protected Sub ddlShift_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlShift.SelectedIndexChanged

    End Sub
End Class
